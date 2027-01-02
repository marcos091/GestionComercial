namespace GestionComercial.Domain.Entities;

public class Producto : EntidadDeNegocio
{
    public string Nombre { get; set; } = string.Empty;
    public int? CategoriaId { get; set; }
    public Categoria? Categoria { get; set; }
    public decimal Precio { get; set; }
    public decimal StockActual { get; set; }
    public decimal StockMinimo { get; set; }
    public string UnidadMedida { get; set; } = "unidad";
    public bool Activo { get; set; } = true;

    // Token de concurrencia optimista para evitar que dos operaciones simultáneas pisen cambios.
    public uint Version { get; set; }
}