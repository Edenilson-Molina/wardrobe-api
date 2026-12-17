using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class CompraMaterialDetalleConfiguration : IEntityTypeConfiguration<CompraMaterialDetalle>
{
    public void Configure(EntityTypeBuilder<CompraMaterialDetalle> builder)
    {
        builder.ToTable("CompraMaterialDetalles");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.NombreMaterial).IsRequired().HasMaxLength(150);
        builder.Property(d => d.Unidad).IsRequired().HasMaxLength(30);
        builder.Property(d => d.Cantidad).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.CostoUnitarioReal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.SubtotalReal).HasColumnType("numeric(12,2)").IsRequired();

        builder.HasMany(d => d.Asignaciones)
            .WithOne(a => a.CompraMaterialDetalle)
            .HasForeignKey(a => a.CompraMaterialDetalleId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(d => d.Asignaciones).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
