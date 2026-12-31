namespace GestionComercial.Application.Proveedores.Dtos;

/// <summary>
/// Datos permitidos para actualizar un proveedor existente.
/// </summary>
public record ActualizarProveedorDto(
    string Nombre,
    string? Telefono = null,
    string? Cuit = null);
