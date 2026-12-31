namespace GestionComercial.Application.IngresosMercaderia.Dtos;

/// <summary>
/// Versión resumida de un ingreso para el listado (sin el detalle de cada línea).
/// </summary>
public record IngresoResumenDto(
    int Id,
    DateTime Fecha,
    string ProveedorNombre,
    string? NumeroComprobante,
    decimal Total,
    int CantidadItems);
