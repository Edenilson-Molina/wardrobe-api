using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class CotizacionDetalleConfiguration : IEntityTypeConfiguration<CotizacionDetalle>
{
    public void Configure(EntityTypeBuilder<CotizacionDetalle> builder)
    {
        builder.ToTable("CotizacionDetalles");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.PrecioBaseUnitario).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.TipoAjuste).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(d => d.ValorAjuste).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.PrecioUnitarioManoObra).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.Complejidad).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(d => d.CostoMaterialesReal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.CargoMaterialesCliente).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.Subtotal).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(d => d.Notas).HasMaxLength(500);

        builder.HasOne(d => d.Destinatario)
            .WithMany()
            .HasForeignKey(d => d.DestinatarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(d => d.TipoPrenda)
            .WithMany()
            .HasForeignKey(d => d.TipoPrendaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
