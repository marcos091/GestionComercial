namespace GestionComercial.Domain.Entities;

public class Categoria : EntidadDeNegocio
{
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; } = true;
}