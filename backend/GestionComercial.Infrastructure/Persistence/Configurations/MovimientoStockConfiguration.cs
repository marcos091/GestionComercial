using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class MovimientoStockConfiguration : IEntityTypeConfiguration<MovimientoStock>
{
    public void Configure(EntityTypeBuilder<MovimientoStock> builder)
    {
        builder.Property(m => m.Tipo)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(m => m.Cantidad)
            .HasPrecision(18, 3);

        builder.Property(m => m.Motivo)
            .HasMaxLength(300);

        builder.HasOne(m => m.Negocio)
            .WithMany()
            .HasForeignKey(m => m.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Producto)
            .WithMany()
            .HasForeignKey(m => m.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.Pedido)
            .WithMany()
            .HasForeignKey(m => m.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.IngresoMercaderia)
            .WithMany()
            .HasForeignKey(m => m.IngresoMercaderiaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
