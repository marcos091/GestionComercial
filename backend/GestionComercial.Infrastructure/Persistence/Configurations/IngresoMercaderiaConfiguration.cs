using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class IngresoMercaderiaConfiguration : IEntityTypeConfiguration<IngresoMercaderia>
{
    public const string IndiceComprobanteUnico =
        "IX_IngresosMercaderia_NegocioId_ProveedorId_NumeroComprobante";

    public void Configure(EntityTypeBuilder<IngresoMercaderia> builder)
    {
        builder.Property(i => i.NumeroComprobante)
            .HasMaxLength(50);

        builder.Property(i => i.Total)
            .HasPrecision(18, 2);

        // Garantiza a nivel de base que no existan dos ingresos con el mismo comprobante
        // para el mismo proveedor y negocio. En PostgreSQL los valores NULL no chocan entre sí,
        // por lo que siguen permitiéndose múltiples ingresos sin comprobante.
        builder.HasIndex(i => new { i.NegocioId, i.ProveedorId, i.NumeroComprobante })
            .IsUnique()
            .HasDatabaseName(IndiceComprobanteUnico);

        builder.HasOne(i => i.Negocio)
            .WithMany()
            .HasForeignKey(i => i.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Proveedor)
            .WithMany()
            .HasForeignKey(i => i.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
