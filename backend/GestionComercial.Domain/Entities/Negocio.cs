namespace GestionComercial.Domain.Entities;

public class Negocio : EntidadBase
{
    public string Nombre { get; set; } = string.Empty;
    public string Rubro { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
    public DateTime FechaAlta { get; set; } = DateTime.UtcNow;
}