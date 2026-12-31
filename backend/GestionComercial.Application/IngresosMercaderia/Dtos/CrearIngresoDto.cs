namespace GestionComercial.Application.IngresosMercaderia.Dtos;

/// <summary>
/// Datos requeridos para registrar un ingreso de mercadería de un proveedor.
/// El total no se recibe: lo calcula el servidor a partir de los detalles.
/// </summary>
public record CrearIngresoDto(
    int ProveedorId,
    string? NumeroComprobante,
    List<CrearDetalleIngresoDto> Detalles);
