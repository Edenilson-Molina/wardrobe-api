using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PlantillaMensajeConfiguration : IEntityTypeConfiguration<PlantillaMensaje>
{
    public void Configure(EntityTypeBuilder<PlantillaMensaje> builder)
    {
        builder.ToTable("PlantillasMensaje");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Codigo).IsRequired().HasMaxLength(60);
        builder.HasIndex(p => p.Codigo).IsUnique();
        builder.Property(p => p.Titulo).IsRequired().HasMaxLength(120);
        builder.Property(p => p.Cuerpo).IsRequired().HasMaxLength(1000);
        builder.Property(p => p.Activa).IsRequired().HasDefaultValue(true);
    }
}
