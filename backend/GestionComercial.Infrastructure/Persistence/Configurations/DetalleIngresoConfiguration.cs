using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class DetalleIngresoConfiguration : IEntityTypeConfiguration<DetalleIngreso>
{
    public void Configure(EntityTypeBuilder<DetalleIngreso> builder)
    {
        builder.Property(d => d.Cantidad)
            .HasPrecision(18, 3);

        builder.Property(d => d.CostoUnitario)
            .HasPrecision(18, 2);

        // El detalle pertenece exclusivamente a su cabecera y se borra en cascada con ella.
        builder.HasOne(d => d.IngresoMercaderia)
            .WithMany(i => i.Detalles)
            .HasForeignKey(d => d.IngresoMercaderiaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.Producto)
            .WithMany()
            .HasForeignKey(d => d.ProductoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
