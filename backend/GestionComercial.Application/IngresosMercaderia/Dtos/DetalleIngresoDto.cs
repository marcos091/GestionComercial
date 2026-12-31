namespace GestionComercial.Application.IngresosMercaderia.Dtos;

/// <summary>
/// Línea de un ingreso de mercadería devuelta por los casos de uso.
/// </summary>
public record DetalleIngresoDto(
    int ProductoId,
    string ProductoNombre,
    decimal Cantidad,
    decimal CostoUnitario,
    decimal Subtotal);
