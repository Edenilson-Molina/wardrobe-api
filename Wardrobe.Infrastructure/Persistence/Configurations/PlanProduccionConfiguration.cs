using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PlanProduccionConfiguration : IEntityTypeConfiguration<PlanProduccion>
{
    public void Configure(EntityTypeBuilder<PlanProduccion> builder)
    {
        builder.ToTable("PlanesProduccion");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.SemanaInicio).IsRequired();
        builder.Property(p => p.SemanaFin).IsRequired();
        builder.Property(p => p.CapacidadPuntos).IsRequired();
        builder.Property(p => p.MetaPrendas).IsRequired();
        builder.Property(p => p.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(p => p.Notas).HasMaxLength(500);

        builder.HasIndex(p => p.SemanaInicio).IsUnique();

        builder.HasMany(p => p.Prendas)
            .WithOne(pp => pp.PlanProduccion)
            .HasForeignKey(pp => pp.PlanProduccionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(p => p.Bloques)
            .WithOne(b => b.PlanProduccion)
            .HasForeignKey(b => b.PlanProduccionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
