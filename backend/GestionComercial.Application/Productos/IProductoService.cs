using GestionComercial.Application.Productos.Dtos;

namespace GestionComercial.Application.Productos;

/// <summary>
/// Contrato de casos de uso para administrar los productos del negocio actual.
/// </summary>
public interface IProductoService
{
    Task<IReadOnlyList<ProductoDto>> ListarAsync(
        bool incluirInactivos = false,
        int? categoriaId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ProductoDto>> ListarStockBajoAsync(
        CancellationToken cancellationToken = default);

    Task<ProductoDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ProductoDto> CrearAsync(
        CrearProductoDto dto,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        int id,
        ActualizarProductoDto dto,
        CancellationToken cancellationToken = default);

    Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
