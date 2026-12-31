using GestionComercial.Application.Proveedores.Dtos;

namespace GestionComercial.Application.Proveedores;

/// <summary>
/// Contrato de casos de uso para administrar los proveedores del negocio actual.
/// </summary>
public interface IProveedorService
{
    Task<IReadOnlyList<ProveedorDto>> ListarAsync(
        bool incluirInactivos = false,
        CancellationToken cancellationToken = default);

    Task<ProveedorDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<ProveedorDto> CrearAsync(
        CrearProveedorDto dto,
        CancellationToken cancellationToken = default);

    Task ActualizarAsync(
        int id,
        ActualizarProveedorDto dto,
        CancellationToken cancellationToken = default);

    Task DesactivarAsync(
        int id,
        CancellationToken cancellationToken = default);
}
