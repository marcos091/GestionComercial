using GestionComercial.Application.Categorias.Dtos;
using GestionComercial.Application.Common.Exceptions;
using GestionComercial.Application.Common.Interfaces;
using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionComercial.Application.Categorias;

/// <summary>
/// Implementación de las reglas de negocio para la gestión de categorías.
/// Todas las operaciones filtran por el negocio actual.
/// </summary>
public class CategoriaService : ICategoriaService
{
    private const int LongitudMaximaNombre = 100;

    private readonly IAppDbContext _context;
    private readonly INegocioActual _negocioActual;

    public CategoriaService(IAppDbContext context, INegocioActual negocioActual)
    {
        _context = context;
        _negocioActual = negocioActual;
    }

    public async Task<IReadOnlyList<CategoriaDto>> ListarAsync(
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default)
    {
        var consulta = _context.Categorias
            .AsNoTracking()
            .Where(c => c.NegocioId == _negocioActual.NegocioId);

        if (!incluirInactivas)
        {
            consulta = consulta.Where(c => c.Activo);
        }

        return await consulta
            .OrderBy(c => c.Nombre)
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Activo))
            .ToListAsync(cancellationToken);
    }

    public async Task<CategoriaDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _context.Categorias
            .AsNoTracking()
            .Where(c => c.Id == id && c.NegocioId == _negocioActual.NegocioId)
            .Select(c => new CategoriaDto(c.Id, c.Nombre, c.Activo))
            .FirstOrDefaultAsync(cancellationToken);

        if (categoria is null)
        {
            throw new NoEncontradoException($"No se encontró la categoría con id {id}.");
        }

        return categoria;
    }

    public async Task<CategoriaDto> CrearAsync(
        CrearCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        var nombreEnMinusculas = nombre.ToLower();

        // Usamos ToLower() en ambos lados para que EF Core pueda traducirlo a LOWER(...) en SQL.
        var existeDuplicada = await _context.Categorias
            .AnyAsync(
                c => c.NegocioId == _negocioActual.NegocioId
                     && c.Activo
                     && c.Nombre.ToLower() == nombreEnMinusculas,
                cancellationToken);

        if (existeDuplicada)
        {
            throw new ValidacionException($"Ya existe una categoría activa con el nombre '{nombre}'.");
        }

        var categoria = new Categoria
        {
            NegocioId = _negocioActual.NegocioId,
            Nombre = nombre,
            Activo = true
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync(cancellationToken);

        return new CategoriaDto(categoria.Id, categoria.Nombre, categoria.Activo);
    }

    public async Task ActualizarAsync(
        int id,
        ActualizarCategoriaDto dto,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(
                c => c.Id == id && c.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (categoria is null)
        {
            throw new NoEncontradoException($"No se encontró la categoría con id {id}.");
        }

        var nombre = ValidarYNormalizarNombre(dto.Nombre);
        var nombreEnMinusculas = nombre.ToLower();

        // Solo se impide duplicar el nombre contra otras categorías activas del mismo negocio.
        if (categoria.Activo)
        {
            var existeDuplicada = await _context.Categorias
                .AnyAsync(
                    c => c.NegocioId == _negocioActual.NegocioId
                         && c.Activo
                         && c.Id != id
                         && c.Nombre.ToLower() == nombreEnMinusculas,
                    cancellationToken);

            if (existeDuplicada)
            {
                throw new ValidacionException($"Ya existe otra categoría activa con el nombre '{nombre}'.");
            }
        }

        categoria.Nombre = nombre;
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var categoria = await _context.Categorias
            .FirstOrDefaultAsync(
                c => c.Id == id && c.NegocioId == _negocioActual.NegocioId,
                cancellationToken);

        if (categoria is null)
        {
            throw new NoEncontradoException($"No se encontró la categoría con id {id}.");
        }

        if (!categoria.Activo)
        {
            return;
        }

        // Baja lógica: nunca se elimina físicamente para no romper referencias históricas.
        categoria.Activo = false;
        await _context.SaveChangesAsync(cancellationToken);
    }

    private static string ValidarYNormalizarNombre(string? nombre)
    {
        var nombreLimpio = nombre?.Trim();

        if (string.IsNullOrWhiteSpace(nombreLimpio))
        {
            throw new ValidacionException("El nombre de la categoría es obligatorio.");
        }

        if (nombreLimpio.Length > LongitudMaximaNombre)
        {
            throw new ValidacionException(
                $"El nombre de la categoría no puede superar los {LongitudMaximaNombre} caracteres.");
        }

        return nombreLimpio;
    }
}
