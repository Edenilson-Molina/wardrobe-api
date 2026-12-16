using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class CotizacionConfiguration : IEntityTypeConfiguration<Cotizacion>
{
    public void Configure(EntityTypeBuilder<Cotizacion> builder)
    {
        builder.ToTable("Cotizaciones");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.Correlativo).IsRequired().HasMaxLength(20);
        builder.HasIndex(c => c.Correlativo).IsUnique();

        builder.Property(c => c.Estado).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(c => c.MargenMaterialesPorcentaje).HasColumnType("numeric(5,2)").IsRequired();
        builder.Property(c => c.TotalManoObra).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(c => c.TotalMaterialesCliente).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(c => c.TotalCotizado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(c => c.Observaciones).HasMaxLength(600);

        builder.HasOne(c => c.Cliente)
            .WithMany()
            .HasForeignKey(c => c.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(c => c.Detalles)
            .WithOne()
            .HasForeignKey(d => d.CotizacionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Detalles).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
