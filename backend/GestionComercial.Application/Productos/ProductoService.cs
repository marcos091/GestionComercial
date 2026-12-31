using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Application.Productos.Dtos;
using GestionComercial.Domain.Entities;
using GestionComercial.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Productos;

/// <summary>
/// Implementación de las reglas de negocio para la gestión de productos.
/// Todas las operaciones filtran por el negocio actual.
/// </summary>
public class ProductoService : IProductoService
{
    private const int LongitudMaximaNombre = 150;
    private const int LongitudMaximaUnidadMedida = 30;
    private const string UnidadMedidaPorDefecto = "unidad";
    private const string MotivoStockInicial = "Stock inicial";

    private readonly IAppDbContext _context;
    private readonly INegocioActual _negocioActual;

    public ProductoService(IAppDbContext context, INegocioActual negocioActual)
    {
        _context = context;
        _negocioActual = negocioActual;
    }

    public async Task<IReadOnlyList<ProductoDto>> ListarAsync(
        bool incluirInactivos = false,
        int? categoriaId = null,
        CancellationToken cancellationToken = default)
    {
        var consulta = _context.Productos
            .AsNoTracking()
            .Where(p => p.NegocioId == _negocioActual.NegocioId);

        if (!incluirInactivos)
        {
            consulta = consulta.Where(p => p.Activo);
        }

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(p => p.CategoriaId == categoriaId.Value);
        }

        return await consulta
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoDto(
                p.Id,
                p.Nombre,
                p.CategoriaId,
                p.Categoria != null ? p.Categoria.Nombre : null,
                p.Precio,
                p.StockActual,
                p.StockMinimo,
                p.UnidadMedida,
                p.Activo,
                p.StockActual <= p.StockMinimo))
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ProductoDto>> ListarStockBajoAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Productos
            .AsNoTracking()
            .Where(p => p.NegocioId == _negocioActual.NegocioId
                        && p.Activo
                        && p.StockActual <= p.StockMinimo)
            .OrderBy(p => p.Nombre)
            .Select(p => new ProductoDto(
                p.Id,
                p.Nombre,
                p.CategoriaId,
                p.Categoria != null ? p.Categoria.Nombre : null,
                p.Precio,
                p.StockActual,
                p.StockMinimo,
                p.UnidadMedida,
                p.Activo,
                true))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProductoDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await _context.Productos
            .AsNoTracking()
            .Where(p => p.Id == id && p.NegocioId == _negocioActual.NegocioId)
            .Select(p => new ProductoDto(
                p.Id,
                p.Nombre,
                p.CategoriaId,
                p.Categoria != null ? p.Categoria.Nombre : null,
                p.Precio,
                p.StockActual,
                p.StockMinimo,
                p.UnidadMedida,
                p.Activo,
                p.StockActual <= p.StockMinimo))
            .FirstOrDefaultAsync(cancellationToken);

        if (producto is null)
        {
            throw new NoEncontradoException($"No se encontró el producto con id {id}.");
        }

        return producto;
    }

    public async Task<ProductoDto> CrearAsync(
        CrearProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        ValidarPrecio(dto.Precio);
        ValidarStockNoNegativo(dto.StockInicial, "El stock inicial no puede ser negativo.");
        ValidarStockNoNegativo(dto.StockMinimo, "El stock mínimo no puede ser negativo.");
        var unidadMedida = ValidarYNormalizarUnidadMedida(dto.UnidadMedida);

        var nombreEnMinusculas = nombre.ToLower();

        // Usamos ToLower() en ambos lados para que EF Core pueda traducirlo a LOWER(...) en SQL.
        var existeDuplicado = await _context.Productos
            .AnyAsync(
                p => p.NegocioId == _negocioActual.NegocioId
                     && p.Activo
                     && p.Nombre.ToLower() == nombreEnMinusculas,
                cancellationToken);

        if (existeDuplicado)
        {
            throw new ValidacionException($"Ya existe un producto activo con el nombre '{nombre}'.");
        }

        string? categoriaNombre = null;
        if (dto.CategoriaId.HasValue)
        {
            categoriaNombre = await ValidarYObtenerNombreCategoriaAsync(
                dto.CategoriaId.Value,
                cancellationToken);
        }

        var producto = new Producto
        {
            NegocioId = _negocioActual.NegocioId,
            Nombre = nombre,
            CategoriaId = dto.CategoriaId,
            Precio = dto.Precio,
            StockActual = dto.StockInicial,
            StockMinimo = dto.StockMinimo,
            UnidadMedida = unidadMedida,
            Activo = true
        };

        _context.Productos.Add(producto);

        if (dto.StockInicial > 0)
        {
            // Se enlaza mediante la propiedad de navegación para guardar producto y movimiento en un solo SaveChangesAsync.
            var movimientoInicial = new MovimientoStock
            {
                NegocioId = _negocioActual.NegocioId,
                Producto = producto,
                Fecha = DateTime.UtcNow,
                Tipo = TipoMovimientoStock.Ajuste,
                Cantidad = dto.StockInicial,
                Motivo = MotivoStockInicial
            };

            _context.MovimientosStock.Add(movimientoInicial);
        }

        await _context.SaveChangesAsync(cancellationToken);

        return new ProductoDto(
            producto.Id,
            producto.Nombre,
            producto.CategoriaId,
            categoriaNombre,
            producto.Precio,
            producto.StockActual,
            producto.StockMinimo,
            producto.UnidadMedida,
            producto.Activo,
            producto.StockActual <= producto.StockMinimo);
    }

    public async Task ActualizarAsync(
        int id,
        ActualizarProductoDto dto,
        CancellationToken cancellationToken = default)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(
                p => p.Id == id && p.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (producto is null)
        {
            throw new NoEncontradoException($"No se encontró el producto con id {id}.");
        }

        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        ValidarPrecio(dto.Precio);
        ValidarStockNoNegativo(dto.StockMinimo, "El stock mínimo no puede ser negativo.");
        var unidadMedida = ValidarYNormalizarUnidadMedida(dto.UnidadMedida);

        // Solo se impide duplicar el nombre contra otros productos activos del mismo negocio.
        if (producto.Activo)
        {
            var nombreEnMinusculas = nombre.ToLower();

            var existeDuplicado = await _context.Productos
                .AnyAsync(
                    p => p.NegocioId == _negocioActual.NegocioId
                         && p.Activo
                         && p.Id != id
                         && p.Nombre.ToLower() == nombreEnMinusculas,
                    cancellationToken);

            if (existeDuplicado)
            {
                throw new ValidacionException($"Ya existe otro producto activo con el nombre '{nombre}'.");
            }
        }

        if (dto.CategoriaId.HasValue)
        {
            await ValidarYObtenerNombreCategoriaAsync(dto.CategoriaId.Value, cancellationToken);
        }

        // StockActual nunca se modifica en una actualización común del producto.
        producto.Nombre = nombre;
        producto.CategoriaId = dto.CategoriaId;
        producto.Precio = dto.Precio;
        producto.StockMinimo = dto.StockMinimo;
        producto.UnidadMedida = unidadMedida;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var producto = await _context.Productos
            .FirstOrDefaultAsync(
                p => p.Id == id && p.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (producto is null)
        {
            throw new NoEncontradoException($"No se encontró el producto con id {id}.");
        }

        if (!producto.Activo)
        {
            return;
        }

        // Baja lógica: nunca se elimina físicamente para conservar historial de pedidos y stock.
        producto.Activo = false;
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<string> ValidarYObtenerNombreCategoriaAsync(
        int categoriaId,
        CancellationToken cancellationToken)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .Where(c => c.Id == categoriaId
                        && c.NegocioId == _negocioActual.NegocioId
                        && c.Activo)
            .Select(c => new { c.Nombre })
            .FirstOrDefaultAsync(cancellationToken);

        if (categoria is null)
        {
            throw new ValidacionException(
                $"La categoría con id {categoriaId} no existe, no está activa o no pertenece al negocio actual.");
        }

        return categoria.Nombre;
    }

    private static string ValidarYNormalizarNombre(string? nombre)
    {
        var nombreLimpio = nombre?.Trim();

        if (string.IsNullOrWhiteSpace(nombreLimpio))
        {
            throw new ValidacionException("El nombre del producto es obligatorio.");
        }

        if (nombreLimpio.Length > LongitudMaximaNombre)
        {
            throw new ValidacionException(
                $"El nombre del producto no puede superar los {LongitudMaximaNombre} caracteres.");
        }

        return nombreLimpio;
    }

    private static void ValidarPrecio(decimal precio)
    {
        if (precio <= 0)
        {
            throw new ValidacionException("El precio del producto debe ser mayor a cero.");
        }
    }

    private static void ValidarStockNoNegativo(decimal stock, string mensajeError)
    {
        if (stock < 0)
        {
            throw new ValidacionException(mensajeError);
        }
    }

    private static string ValidarYNormalizarUnidadMedida(string? unidadMedida)
    {
        var unidadLimpia = unidadMedida?.Trim();

        if (string.IsNullOrWhiteSpace(unidadLimpia))
        {
            return UnidadMedidaPorDefecto;
        }

        if (unidadLimpia.Length > LongitudMaximaUnidadMedida)
        {
            throw new ValidacionException(
                $"La unidad de medida no puede superar los {LongitudMaximaUnidadMedida} caracteres.");
        }

        return unidadLimpia;
    }
}
