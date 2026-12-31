using GestionComercial.Application.IngresosMercaderia.Dtos;

namespace GestionComercial.Application.IngresosMercaderia;

/// <summary>
/// Contrato de casos de uso para los ingresos de mercadería del negocio actual.
/// Los ingresos no se editan ni se borran: son un registro histórico que ya impactó en el stock.
/// </summary>
public interface IIngresoMercaderiaService
{
    Task<IReadOnlyList<IngresoResumenDto>> ListarAsync(
        DateTime? desde = null,
        DateTime? hasta = null,
        int? proveedorId = null,
        CancellationToken cancellationToken = default);

    Task<IngresoDto> ObtenerPorIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IngresoDto> RegistrarAsync(
        CrearIngresoDto dto,
        CancellationToken cancellationToken = default);
}
