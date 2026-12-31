using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        // Enums persistidos como texto para legibilidad y estabilidad ante cambios de orden.
        builder.Property(p => p.Tipo)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Estado)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.MedioPago)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.Total)
            .HasPrecision(18, 2);

        builder.Property(p => p.Observaciones)
            .HasMaxLength(500);

        // Cada negocio mantiene su propia numeración única de pedidos.
        builder.HasIndex(p => new { p.NegocioId, p.Numero })
            .IsUnique();

        builder.HasOne(p => p.Negocio)
            .WithMany()
            .HasForeignKey(p => p.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
