using GestionComercial.Domain.Enums;

namespace GestionComercial.Domain.Entities;

public class Pedido : EntidadDeNegocio
{
    public int Numero { get; set; }
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public TipoPedido Tipo { get; set; }
    public EstadoPedido Estado { get; set; } = EstadoPedido.Pendiente;
    public MedioPago MedioPago { get; set; }
    public decimal Total { get; set; }
    public string? Observaciones { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; } = new List<DetallePedido>();
}
