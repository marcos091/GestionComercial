using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
{
    public void Configure(EntityTypeBuilder<Producto> builder)
    {
        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.UnidadMedida)
            .IsRequired()
            .HasMaxLength(30);

        // Dinero con 2 decimales; stock con 3 decimales para soportar unidades fraccionables.
        builder.Property(p => p.Precio)
            .HasPrecision(18, 2);

        builder.Property(p => p.StockActual)
            .HasPrecision(18, 3);

        builder.Property(p => p.StockMinimo)
            .HasPrecision(18, 3);

        builder.HasOne(p => p.Negocio)
            .WithMany()
            .HasForeignKey(p => p.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Categoria)
            .WithMany()
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        // Token de concurrencia optimista: Npgsql mapea uint + IsRowVersion() a la columna
        // de sistema xmin de PostgreSQL sin crear una columna nueva en la tabla.
        builder.Property(p => p.Version)
            .IsRowVersion();
    }
}
