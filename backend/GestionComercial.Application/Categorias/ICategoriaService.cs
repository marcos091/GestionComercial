using GestionComercial.Application.Categorias.Dtos;

namespace GestionComercial.Application.Categorias;

/// <summary>
/// Contrato de casos de uso para administrar las categorías de productos del negocio actual.
/// </summary>
public interface ICategoriaService
{
    Task<IReadOnlyList<CategoriaDto>> ListarAsync(
        bool incluirInactivas = false,
        CancellationToken cancellationToken = default);

    Task<CategoriaDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<CategoriaDto> CrearAsync(
        CrearCategoriaDto dto,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        int id,
        ActualizarCategoriaDto dto,
        CancellationToken cancellationToken = default);

    Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
