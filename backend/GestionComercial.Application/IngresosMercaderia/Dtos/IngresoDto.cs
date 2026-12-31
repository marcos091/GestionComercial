namespace GestionComercial.Application.IngresosMercaderia.Dtos;

/// <summary>
/// Representación completa de un ingreso de mercadería, con sus detalles.
/// </summary>
public record IngresoDto(
    int Id,
    DateTime Fecha,
    int ProveedorId,
    string ProveedorNombre,
    string? NumeroComprobante,
    decimal Total,
    List<DetalleIngresoDto> Detalles);
