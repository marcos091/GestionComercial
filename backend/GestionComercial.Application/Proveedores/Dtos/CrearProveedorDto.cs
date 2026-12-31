namespace GestionComercial.Application.Proveedores.Dtos;

/// <summary>
/// Datos requeridos para dar de alta un nuevo proveedor.
/// </summary>
public record CrearProveedorDto(
    string Nombre,
    string? Telefono = null,
    string? Cuit = null);
