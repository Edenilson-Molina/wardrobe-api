using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class AsignacionMaterialConfiguration : IEntityTypeConfiguration<AsignacionMaterial>
{
    public void Configure(EntityTypeBuilder<AsignacionMaterial> builder)
    {
        builder.ToTable("AsignacionesMaterial");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();

        builder.Property(a => a.CantidadAsignada).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(a => a.CostoRealAsignado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(a => a.CargoCliente).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(a => a.Notas).HasMaxLength(400);

        builder.HasOne(a => a.PedidoPrenda)
            .WithMany()
            .HasForeignKey(a => a.PedidoPrendaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => a.PedidoPrendaId);
    }
}
