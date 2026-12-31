using GestionComercial.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GestionComercial.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.Property(u => u.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(u => u.Email)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Rol)
            .HasConversion<string>()
            .IsRequired()
            .HasMaxLength(30);

        // El email identifica de forma única a cada usuario del sistema.
        builder.HasIndex(u => u.Email)
            .IsUnique();

        builder.HasOne(u => u.Negocio)
            .WithMany()
            .HasForeignKey(u => u.NegocioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
