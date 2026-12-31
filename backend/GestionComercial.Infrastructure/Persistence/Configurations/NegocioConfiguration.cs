using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class NegocioConfiguration : IEntityTypeConfiguration<Negocio>
{
    public void Configure(EntityTypeBuilder<Negocio> builder)
    {
        builder.Property(n => n.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(n => n.Rubro)
            .IsRequired()
            .HasMaxLength(100);

        // Dato semilla inicial del primer comercio.
        // Se usa una fecha fija en UTC (nunca DateTime.UtcNow) para evitar migraciones distintas en cada ejecución.
        builder.HasData(new Negocio
        {
            Id = 1,
            Nombre = "Sandwichería",
            Rubro = "Sandwichería",
            Activo = true,
            FechaAlta = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });
    }
}
