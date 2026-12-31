namespace GestionComercial.Domain.Entities;

public abstract class EntidadDeNegocio : EntidadBase
{
    public int NegocioId { get; set; }
    public Negocio Negocio { get; set; } = null!;
}