using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(c => c.Genero)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(c => c.Telefono).HasMaxLength(30);
        builder.Property(c => c.Email).HasMaxLength(150);
        builder.Property(c => c.Notas).HasMaxLength(500);
        builder.Property(c => c.AutorizadoSinAnticipo).IsRequired().HasDefaultValue(false);
        builder.Property(c => c.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(c => c.Nombre);
        builder.HasIndex(c => c.Telefono);
        builder.HasIndex(c => c.Email);

        builder.HasMany(c => c.Destinatarios)
            .WithOne(d => d.Cliente)
            .HasForeignKey(d => d.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
