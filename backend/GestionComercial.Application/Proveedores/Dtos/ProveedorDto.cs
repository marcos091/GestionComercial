namespace GestionComercial.Application.Proveedores.Dtos;

/// <summary>
/// Representación pública de un proveedor devuelta por los casos de uso.
/// </summary>
public record ProveedorDto(
    int Id,
    string Nombre,
    string? Telefono,
    string? Cuit,
    bool Activo);
