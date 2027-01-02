using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Application.IngresosMercaderia.Dtos;
using GestionComercial.Domain.Entities;
using GestionComercial.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.IngresosMercaderia;

/// <summary>
/// Implementación de las reglas de negocio para los ingresos de mercadería.
/// Registrar un ingreso suma stock a cada producto y deja un movimiento de entrada por línea.
/// Todas las operaciones filtran por el negocio actual.
/// </summary>
public class IngresoMercaderiaService : IIngresoMercaderiaService
{
    private const int LongitudMaximaComprobante = 50;
    private const int DecimalesMoneda = 2;

    // Deben coincidir con la precisión de las columnas en la base (numeric(18,3) y numeric(18,2)):
    // si se aceptaran más decimales, PostgreSQL los redondearía en silencio al guardar.
    private const int DecimalesMaximosCantidad = 3;
    private const int DecimalesMaximosCostoUnitario = 2;
    private const string MotivoIngreso = "Ingreso de mercadería";

    private readonly IAppDbContext _context;
    private readonly INegocioActual _negocioActual;

    public IngresoMercaderiaService(IAppDbContext context, INegocioActual negocioActual)
    {
        _context = context;
        _negocioActual = negocioActual;
    }

    public async Task<IReadOnlyList<IngresoResumenDto>> ListarAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        int? proveedorId = null,
        CancellationToken cancellationToken = default)
    {
        // La columna Fecha es "timestamp with time zone" y Npgsql exige DateTime en UTC,
        // pero lo que llega desde el query string suele tener Kind=Unspecified.
        var desdeUtc = desde.HasValue ? NormalizarAUtc(desde.Value) : (DateTime?)null;

        // Primero se calcula el límite superior real y recién después se compara con 'desde'.
        // Si 'hasta' viene sin hora (solo la fecha), se incluye el día completo: el límite pasa a ser
        // exclusivo en el inicio del día siguiente. Por ahora los días se interpretan en UTC.
        DateTime? hastaInclusivo = null;
        DateTime? hastaExclusivo = null;

        if (hasta.HasValue)
        {
            var hastaVieneSinHora = hasta.Value.TimeOfDay == TimeSpan.Zero;
            var hastaUtc = NormalizarAUtc(hasta.Value);

            if (hastaVieneSinHora && hastaUtc.TimeOfDay == TimeSpan.Zero && hastaUtc.Date < DateTime.MaxValue.Date)
            {
                hastaExclusivo = hastaUtc.Date.AddDays(1);
            }
            else
            {
                hastaInclusivo = hastaUtc;
            }
        }

        if (desdeUtc.HasValue
            && ((hastaExclusivo.HasValue && desdeUtc.Value >= hastaExclusivo.Value)
                || (hastaInclusivo.HasValue && desdeUtc.Value > hastaInclusivo.Value)))
        {
            throw new ValidacionException("La fecha 'desde' no puede ser posterior a la fecha 'hasta'.");
        }

        var consulta = _context.IngresosMercaderia
            .AsNoTracking()
            .Where(i => i.NegocioId == _negocioActual.NegocioId);

        if (desdeUtc.HasValue)
        {
            consulta = consulta.Where(i => i.Fecha >= desdeUtc.Value);
        }

        if (hastaExclusivo.HasValue)
        {
            consulta = consulta.Where(i => i.Fecha < hastaExclusivo.Value);
        }

        if (hastaInclusivo.HasValue)
        {
            consulta = consulta.Where(i => i.Fecha <= hastaInclusivo.Value);
        }

        if (proveedorId.HasValue)
        {
            consulta = consulta.Where(i => i.ProveedorId == proveedorId.Value);
        }

        // Se ordena también por Id para que dos ingresos con la misma fecha salgan siempre en el mismo orden.
        return await consulta
            .OrderByDescending(i => i.Fecha)
            .ThenByDescending(i => i.Id)
            .Select(i => new IngresoResumenDto(
                i.Id,
                i.Fecha,
                i.Proveedor.Nombre,
                i.NumeroComprobante,
                i.Total,
                i.Detalles.Count))
            .ToListAsync(cancellationToken);
    }

    public async Task<IngresoDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var ingreso = await _context.IngresosMercaderia
            .AsNoTracking()
            .Include(i => i.Proveedor)
            .Include(i => i.Detalles)
                .ThenInclude(d => d.Producto)
            .FirstOrDefaultAsync(
                i => i.Id == id && i.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (ingreso is null)
        {
            throw new NoEncontradoException($"No se encontró el ingreso de mercadería con id {id}.");
        }

        return MapearADto(ingreso, ingreso.Proveedor.Nombre);
    }

    public async Task<IngresoDto> RegistrarAsync(
        CrearIngresoDto dto,
        CancellationToken cancellationToken = default)
    {
        // 1) Validaciones que no necesitan la base de datos. Se hacen todas antes de modificar
        //    cualquier entidad, para que un ingreso inválido no deje cambios a medias.
        if (dto is null)
        {
            throw new ValidacionException("Los datos del ingreso son obligatorios.");
        }

        ValidarDetalles(dto.Detalles);
        var numeroComprobante = ValidarYNormalizarComprobante(dto.NumeroComprobante);

        var negocioId = _negocioActual.NegocioId;

        // 2) El proveedor tiene que existir dentro del negocio y estar activo.
        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .Where(p => p.Id == dto.ProveedorId && p.NegocioId == negocioId)
            .Select(p => new { p.Nombre, p.Activo })
            .FirstOrDefaultAsync(cancellationToken);

        if (proveedor is null)
        {
            throw new ValidacionException($"No existe el proveedor con id {dto.ProveedorId}.");
        }

        if (!proveedor.Activo)
        {
            throw new ValidacionException(
                $"El proveedor '{proveedor.Nombre}' está inactivo y no puede registrar ingresos.");
        }

        // 3) Todos los productos en una sola consulta (no una por línea).
        //    Se traen con seguimiento porque más abajo se les suma el stock.
        var idsProductos = dto.Detalles.Select(d => d.ProductoId).ToList();

        var productos = await _context.Productos
            .Where(p => p.NegocioId == negocioId && idsProductos.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, cancellationToken);

        var idsInexistentes = idsProductos.Where(id => !productos.ContainsKey(id)).ToList();
        if (idsInexistentes.Count > 0)
        {
            throw new ValidacionException(
                $"No existen los productos con id: {string.Join(", ", idsInexistentes)}.");
        }

        var nombresInactivos = productos.Values
            .Where(p => !p.Activo)
            .Select(p => $"'{p.Nombre}'")
            .ToList();
        if (nombresInactivos.Count > 0)
        {
            throw new ValidacionException(
                $"Los siguientes productos están inactivos: {string.Join(", ", nombresInactivos)}.");
        }

        // 4) El comprobante no puede repetirse para el mismo proveedor dentro del negocio.
        //    Como siempre se normaliza a mayúsculas antes de guardar, la comparación directa
        //    permite aprovechar el índice único de la base sin aplicar LOWER(...) en SQL.
        if (numeroComprobante is not null)
        {
            var existeComprobante = await _context.IngresosMercaderia
                .AnyAsync(
                    i => i.NegocioId == negocioId
                         && i.ProveedorId == dto.ProveedorId
                         && i.NumeroComprobante == numeroComprobante,
                    cancellationToken);

            if (existeComprobante)
            {
                throw new ValidacionException(
                    $"Ya existe un ingreso con el comprobante '{numeroComprobante}' para el proveedor '{proveedor.Nombre}'.");
            }
        }

        // 5) Recién acá se arma el ingreso y se modifican los productos.
        var ahora = DateTime.UtcNow;

        var ingreso = new IngresoMercaderia
        {
            NegocioId = negocioId,
            ProveedorId = dto.ProveedorId,
            Fecha = ahora,
            NumeroComprobante = numeroComprobante
        };

        foreach (var linea in dto.Detalles)
        {
            var producto = productos[linea.ProductoId];

            ingreso.Detalles.Add(new DetalleIngreso
            {
                Producto = producto,
                Cantidad = linea.Cantidad,
                CostoUnitario = linea.CostoUnitario
            });

            producto.StockActual += linea.Cantidad;

            // Se enlaza por navegación porque el Id del ingreso todavía no existe:
            // EF Core lo completa al guardar todo junto en un solo SaveChangesAsync.
            _context.MovimientosStock.Add(new MovimientoStock
            {
                NegocioId = negocioId,
                Producto = producto,
                IngresoMercaderia = ingreso,
                Fecha = ahora,
                Tipo = TipoMovimientoStock.Entrada,
                Cantidad = linea.Cantidad,
                Motivo = MotivoIngreso
            });
        }

        // El total lo calcula siempre el servidor; nunca se acepta desde el cliente.
        ingreso.Total = ingreso.Detalles.Sum(d => CalcularSubtotal(d.Cantidad, d.CostoUnitario));

        _context.IngresosMercaderia.Add(ingreso);
        await _context.SaveChangesAsync(cancellationToken);

        return MapearADto(ingreso, proveedor.Nombre);
    }

    private static void ValidarDetalles(List<CrearDetalleIngresoDto>? detalles)
    {
        if (detalles is null || detalles.Count == 0)
        {
            throw new ValidacionException("El ingreso debe tener al menos un detalle.");
        }

        if (detalles.Any(d => d is null))
        {
            throw new ValidacionException("El ingreso contiene detalles vacíos.");
        }

        var idsRepetidos = detalles
            .GroupBy(d => d.ProductoId)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (idsRepetidos.Count > 0)
        {
            throw new ValidacionException(
                $"Un producto no puede aparecer en más de una línea. Repetidos: {string.Join(", ", idsRepetidos)}.");
        }

        foreach (var detalle in detalles)
        {
            if (detalle.Cantidad <= 0)
            {
                throw new ValidacionException(
                    $"La cantidad del producto con id {detalle.ProductoId} debe ser mayor a cero.");
            }

            if (detalle.CostoUnitario < 0)
            {
                throw new ValidacionException(
                    $"El costo unitario del producto con id {detalle.ProductoId} no puede ser negativo.");
            }

            if (TieneMasDecimalesQue(detalle.Cantidad, DecimalesMaximosCantidad))
            {
                throw new ValidacionException(
                    $"La cantidad del producto con id {detalle.ProductoId} no puede tener más de {DecimalesMaximosCantidad} decimales.");
            }

            if (TieneMasDecimalesQue(detalle.CostoUnitario, DecimalesMaximosCostoUnitario))
            {
                throw new ValidacionException(
                    $"El costo unitario del producto con id {detalle.ProductoId} no puede tener más de {DecimalesMaximosCostoUnitario} decimales.");
            }
        }
    }

    /// <summary>
    /// Indica si el valor tiene decimales significativos más allá de los permitidos.
    /// Se compara contra el valor redondeado para que ceros a la derecha (por ejemplo 1.500) no cuenten.
    /// </summary>
    private static bool TieneMasDecimalesQue(decimal valor, int decimalesPermitidos)
    {
        return decimal.Round(valor, decimalesPermitidos) != valor;
    }

    private static string? ValidarYNormalizarComprobante(string? numeroComprobante)
    {
        // Se normaliza a mayúsculas con cultura invariante antes de validar longitud y guardar,
        // para que el valor validado coincida exactamente con el persistido y con el índice único.
        var comprobanteNormalizado = numeroComprobante?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(comprobanteNormalizado))
        {
            return null;
        }

        if (comprobanteNormalizado.Length > LongitudMaximaComprobante)
        {
            throw new ValidacionException(
                $"El número de comprobante no puede superar los {LongitudMaximaComprobante} caracteres.");
        }

        return comprobanteNormalizado;
    }

    /// <summary>
    /// Subtotal de una línea redondeado a centavos. Se usa AwayFromZero porque es el mismo
    /// criterio de redondeo que aplica PostgreSQL al guardar en una columna numeric(18,2).
    /// </summary>
    private static decimal CalcularSubtotal(decimal cantidad, decimal costoUnitario)
    {
        return Math.Round(cantidad * costoUnitario, DecimalesMoneda, MidpointRounding.AwayFromZero);
    }

    private static DateTime NormalizarAUtc(DateTime fecha)
    {
        return fecha.Kind switch
        {
            DateTimeKind.Utc => fecha,
            DateTimeKind.Local => fecha.ToUniversalTime(),
            _ => DateTime.SpecifyKind(fecha, DateTimeKind.Utc)
        };
    }

    private static IngresoDto MapearADto(IngresoMercaderia ingreso, string proveedorNombre)
    {
        var detalles = ingreso.Detalles
            .OrderBy(d => d.Id)
            .Select(d => new DetalleIngresoDto(
                d.ProductoId,
                d.Producto.Nombre,
                d.Cantidad,
                d.CostoUnitario,
                CalcularSubtotal(d.Cantidad, d.CostoUnitario)))
            .ToList();

        return new IngresoDto(
            ingreso.Id,
            ingreso.Fecha,
            ingreso.ProveedorId,
            proveedorNombre,
            ingreso.NumeroComprobante,
            ingreso.Total,
            detalles);
    }
}
