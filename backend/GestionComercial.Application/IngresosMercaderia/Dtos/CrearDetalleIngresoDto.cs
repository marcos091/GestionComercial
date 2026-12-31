namespace GestionComercial.Application.IngresosMercaderia.Dtos;

/// <summary>
/// Una línea del ingreso: qué producto entra, cuánto y a qué costo unitario.
/// </summary>
public record CrearDetalleIngresoDto(
    int ProductoId,
    decimal Cantidad,
    decimal CostoUnitario);
