namespace GestionComercial.Domain.Entities;

public class Proveedor : EntidadDeNegocio
{
    public string Nombre { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Cuit { get; set; }
    public bool Activo { get; set; } = true;
}
