using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Application.Proveedores.Dtos;
using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Proveedores;

/// <summary>
/// Implementación de las reglas de negocio para la gestión de proveedores.
/// Todas las operaciones filtran por el negocio actual.
/// </summary>
public class ProveedorService : IProveedorService
{
    private const int LongitudMaximaNombre = 150;
    private const int LongitudMaximaTelefono = 30;
    private const int LongitudCuit = 11;

    private readonly IAppDbContext _context;
    private readonly INegocioActual _negocioActual;

    public ProveedorService(IAppDbContext context, INegocioActual negocioActual)
    {
        _context = context;
        _negocioActual = negocioActual;
    }

    public async Task<IReadOnlyList<ProveedorDto>> ListarAsync(
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default)
    {
        var consulta = _context.Proveedores
            .AsNoTracking()
            .Where(p => p.NegocioId == _negocioActual.NegocioId);

        if (!incluirInactivos)
        {
            consulta = consulta.Where(p => p.Activo);
        }

        return await consulta
            .OrderBy(p => p.Nombre)
            .Select(p => new ProveedorDto(p.Id, p.Nombre, p.Telefono, p.Cuit, p.Activo))
            .ToListAsync(cancellationToken);
    }

    public async Task<ProveedorDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var proveedor = await _context.Proveedores
            .AsNoTracking()
            .Where(p => p.Id == id && p.NegocioId == _negocioActual.NegocioId)
            .Select(p => new ProveedorDto(p.Id, p.Nombre, p.Telefono, p.Cuit, p.Activo))
            .FirstOrDefaultAsync(cancellationToken);

        if (proveedor is null)
        {
            throw new NoEncontradoException($"No se encontró el proveedor con id {id}.");
        }

        return proveedor;
    }

    public async Task<ProveedorDto> CrearAsync(
        CrearProveedorDto dto,
        CancellationToken cancellationToken = default)
    {
        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        var telefono = ValidarYNormalizarTelefono(dto.Telefono);
        var cuit = ValidarYNormalizarCuit(dto.Cuit);

        var nombreEnMinusculas = nombre.ToLower();

        // Usamos ToLower() en ambos lados para que EF Core pueda traducirlo a LOWER(...) en SQL.
        var existeNombreDuplicado = await _context.Proveedores
            .AnyAsync(
                p => p.NegocioId == _negocioActual.NegocioId
                     && p.Activo
                     && p.Nombre.ToLower() == nombreEnMinusculas,
                cancellationToken);

        if (existeNombreDuplicado)
        {
            throw new ValidacionException($"Ya existe un proveedor activo con el nombre '{nombre}'.");
        }

        if (cuit is not null)
        {
            var existeCuitDuplicado = await _context.Proveedores
                .AnyAsync(
                    p => p.NegocioId == _negocioActual.NegocioId
                         && p.Activo
                         && p.Cuit == cuit,
                    cancellationToken);

            if (existeCuitDuplicado)
            {
                throw new ValidacionException($"Ya existe un proveedor activo con el CUIT '{cuit}'.");
            }
        }

        var proveedor = new Proveedor
        {
            NegocioId = _negocioActual.NegocioId,
            Nombre = nombre,
            Telefono = telefono,
            Cuit = cuit,
            Activo = true
        };

        _context.Proveedores.Add(proveedor);
        await _context.SaveChangesAsync(cancellationToken);

        return new ProveedorDto(
            proveedor.Id,
            proveedor.Nombre,
            proveedor.Telefono,
            proveedor.Cuit,
            proveedor.Activo);
    }

    public async Task ActualizarAsync(
        int id,
        ActualizarProveedorDto dto,
        CancellationToken cancellationToken = default)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(
                p => p.Id == id && p.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (proveedor is null)
        {
            throw new NoEncontradoException($"No se encontró el proveedor con id {id}.");
        }

        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        var telefono = ValidarYNormalizarTelefono(dto.Telefono);
        var cuit = ValidarYNormalizarCuit(dto.Cuit);

        // Solo se impide duplicar nombre o CUIT contra otros proveedores activos del mismo negocio.
        if (proveedor.Activo)
        {
            var nombreEnMinusculas = nombre.ToLower();

            var existeNombreDuplicado = await _context.Proveedores
                .AnyAsync(
                    p => p.NegocioId == _negocioActual.NegocioId
                         && p.Activo
                         && p.Id != id
                         && p.Nombre.ToLower() == nombreEnMinusculas,
                    cancellationToken);

            if (existeNombreDuplicado)
            {
                throw new ValidacionException($"Ya existe otro proveedor activo con el nombre '{nombre}'.");
            }

            if (cuit is not null)
            {
                var existeCuitDuplicado = await _context.Proveedores
                    .AnyAsync(
                        p => p.NegocioId == _negocioActual.NegocioId
                             && p.Activo
                             && p.Id != id
                             && p.Cuit == cuit,
                        cancellationToken);

                if (existeCuitDuplicado)
                {
                    throw new ValidacionException($"Ya existe otro proveedor activo con el CUIT '{cuit}'.");
                }
            }
        }

        proveedor.Nombre = nombre;
        proveedor.Telefono = telefono;
        proveedor.Cuit = cuit;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var proveedor = await _context.Proveedores
            .FirstOrDefaultAsync(
                p => p.Id == id && p.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (proveedor is null)
        {
            throw new NoEncontradoException($"No se encontró el proveedor con id {id}.");
        }

        if (!proveedor.Activo)
        {
            return;
        }

        // Baja lógica: nunca se elimina físicamente para conservar referencias históricas de ingresos.
        proveedor.Activo = false;
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string ValidarYNormalizarNombre(string? nombre)
    {
        var nombreLimpio = nombre?.Trim();

        if (string.IsNullOrWhiteSpace(nombreLimpio))
        {
            throw new ValidacionException("El nombre del proveedor es obligatorio.");
        }

        if (nombreLimpio.Length > LongitudMaximaNombre)
        {
            throw new ValidacionException(
                $"El nombre del proveedor no puede superar los {LongitudMaximaNombre} caracteres.");
        }

        return nombreLimpio;
    }

    private static string? ValidarYNormalizarTelefono(string? telefono)
    {
        var telefonoLimpio = telefono?.Trim();

        if (string.IsNullOrWhiteSpace(telefonoLimpio))
        {
            return null;
        }

        if (telefonoLimpio.Length > LongitudMaximaTelefono)
        {
            throw new ValidacionException(
                $"El teléfono del proveedor no puede superar los {LongitudMaximaTelefono} caracteres.");
        }

        return telefonoLimpio;
    }

    private static string? ValidarYNormalizarCuit(string? cuit)
    {
        if (string.IsNullOrWhiteSpace(cuit))
        {
            return null;
        }

        // Se quitan guiones y espacios para almacenar y comparar siempre solo los 11 dígitos.
        var cuitSinSeparadores = new string(
            cuit.Where(c => c != '-' && !char.IsWhiteSpace(c)).ToArray());

        if (cuitSinSeparadores.Length != LongitudCuit || !cuitSinSeparadores.All(char.IsAsciiDigit))
        {
            throw new ValidacionException(
                $"El CUIT del proveedor debe contener exactamente {LongitudCuit} dígitos.");
        }

        return cuitSinSeparadores;
    }
}
