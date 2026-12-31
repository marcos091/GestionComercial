using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class IngresoMercaderiaConfiguration : IEntityTypeConfiguration<IngresoMercaderia>
{
    public void Configure(EntityTypeBuilder<IngresoMercaderia> builder)
    {
        builder.Property(i => i.NumeroComprobante)
            .HasMaxLength(50);

        builder.Property(i => i.Total)
            .HasPrecision(18, 2);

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
