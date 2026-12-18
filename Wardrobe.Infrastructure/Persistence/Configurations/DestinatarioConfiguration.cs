using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class DestinatarioConfiguration : IEntityTypeConfiguration<Destinatario>
{
    public void Configure(EntityTypeBuilder<Destinatario> builder)
    {
        builder.ToTable("Destinatarios");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Nombre).IsRequired().HasMaxLength(150);
        builder.Property(d => d.Genero)
            .HasConversion<string>()
            .HasMaxLength(20);
        builder.Property(d => d.Relacion).HasMaxLength(80);
        builder.Property(d => d.Notas).HasMaxLength(500);
        builder.Property(d => d.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(d => new { d.ClienteId, d.Nombre });

        builder.HasMany(d => d.Medidas)
            .WithOne(m => m.Destinatario)
            .HasForeignKey(m => m.DestinatarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
