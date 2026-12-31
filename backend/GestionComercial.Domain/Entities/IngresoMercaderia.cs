namespace GestionComercial.Domain.Entities;

public class IngresoMercaderia : EntidadDeNegocio
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public int ProveedorId { get; set; }
    public Proveedor Proveedor { get; set; } = null!;
    public string? NumeroComprobante { get; set; }
    public decimal Total { get; set; }
    public ICollection<DetalleIngreso> Detalles { get; set; } = new List<DetalleIngreso>();
}
