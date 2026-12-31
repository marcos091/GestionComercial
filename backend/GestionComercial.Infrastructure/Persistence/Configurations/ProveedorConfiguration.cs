using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class ProveedorConfiguration : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(p => p.Telefono)
            .HasMaxLength(30);

        builder.Property(p => p.Cuit)
            .HasMaxLength(20);

        builder.HasOne(p => p.Negocio)
            .WithMany()
            .HasForeignKey(p => p.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Dato semilla inicial para registrar compras ocasionales sin un proveedor específico.
        builder.HasData(new Proveedor
        {
            Id = 1,
            Nombre = "Varios",
            NegocioId = 1,
            Activo = true
        });
    }
}
