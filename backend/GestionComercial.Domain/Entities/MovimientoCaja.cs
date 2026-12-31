using GestionComercial.Domain.Enums;

namespace GestionComercial.Domain.Entities;

public class MovimientoCaja : EntidadDeNegocio
{
    public DateTime Fecha { get; set; } = DateTime.UtcNow;
    public TipoMovimientoCaja Tipo { get; set; }
    public decimal Monto { get; set; }
    public string Concepto { get; set; } = string.Empty;
}
