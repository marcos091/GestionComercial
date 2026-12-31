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
    }
}
