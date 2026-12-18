using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PedidoPrendaConfiguration : IEntityTypeConfiguration<PedidoPrenda>
{
    public void Configure(EntityTypeBuilder<PedidoPrenda> builder)
    {
        builder.ToTable("PedidoPrendas");
        builder.HasKey(pp => pp.Id);
        builder.Property(pp => pp.Id).ValueGeneratedNever();

        builder.Property(pp => pp.NombreTipoPrendaSnapshot).IsRequired().HasMaxLength(120);
        builder.Property(pp => pp.NombreDestinatarioSnapshot).IsRequired().HasMaxLength(150);
        builder.Property(pp => pp.Estado).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(pp => pp.Complejidad).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(pp => pp.PrecioManoObraAcordado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(pp => pp.CargoMaterialesAcordado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(pp => pp.PrecioTotalAcordado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(pp => pp.MedidasSnapshotJson).HasColumnType("jsonb");
        builder.Property(pp => pp.Notas).HasMaxLength(500);

        builder.HasOne(pp => pp.Destinatario)
            .WithMany()
            .HasForeignKey(pp => pp.DestinatarioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(pp => pp.Tareas).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
