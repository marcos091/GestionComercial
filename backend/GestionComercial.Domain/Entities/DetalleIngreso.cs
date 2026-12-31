namespace GestionComercial.Domain.Entities;

public class DetalleIngreso : EntidadBase
{
    public int IngresoMercaderiaId { get; set; }
    public IngresoMercaderia IngresoMercaderia { get; set; } = null!;
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public decimal Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
}
