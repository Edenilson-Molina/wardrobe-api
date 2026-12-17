using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class CompraMaterialConfiguration : IEntityTypeConfiguration<CompraMaterial>
{
    public void Configure(EntityTypeBuilder<CompraMaterial> builder)
    {
        builder.ToTable("ComprasMaterial");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Proveedor).IsRequired().HasMaxLength(150);
        builder.Property(c => c.NumeroComprobante).HasMaxLength(80);
        builder.Property(c => c.FechaCompra).IsRequired();
        builder.Property(c => c.TotalReal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(c => c.Observaciones).HasMaxLength(500);

        builder.HasMany(c => c.Detalles)
            .WithOne(d => d.CompraMaterial)
            .HasForeignKey(d => d.CompraMaterialId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(c => c.FechaCompra);
    }
}
