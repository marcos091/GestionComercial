using GestionComercial.Domain.Enums;

namespace GestionComercial.Domain.Entities;

public class MovimientoStock : EntidadDeNegocio
{
    public int ProductoId { get; set; }
    public Producto Producto { get; set; } = null!;
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public TipoMovimientoStock Tipo { get; set; }
    public decimal Cantidad { get; set; }
    public int? PedidoId { get; set; }
    public Pedido? Pedido { get; set; }
    public int? IngresoMercaderiaId { get; set; }
    public IngresoMercaderia? IngresoMercaderia { get; set; }
    public string? Motivo { get; set; }
}
