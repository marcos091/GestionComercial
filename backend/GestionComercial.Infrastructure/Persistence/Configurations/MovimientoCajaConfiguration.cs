using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class MovimientoCajaConfiguration : IEntityTypeConfiguration<MovimientoCaja>
{
    public void Configure(EntityTypeBuilder<MovimientoCaja> builder)
    {
        builder.Property(m => m.Tipo)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(m => m.Monto)
            .HasPrecision(18, 2);

        builder.Property(m => m.Concepto)
            .IsRequired()
            .HasMaxLength(300);

        builder.HasOne(m => m.Negocio)
            .WithMany()
            .HasForeignKey(m => m.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
