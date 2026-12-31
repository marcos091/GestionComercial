using GestionComercial.Domain.Enums;

namespace GestionComercial.Domain.Entities;

public class Usuario : EntidadDeNegocio
{
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; } = RolUsuario.Empleado;
    public bool Activo { get; set; } = true;
}
