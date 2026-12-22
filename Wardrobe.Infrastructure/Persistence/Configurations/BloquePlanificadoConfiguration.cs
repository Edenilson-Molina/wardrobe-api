using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class BloquePlanificadoConfiguration : IEntityTypeConfiguration<BloquePlanificado>
{
    public void Configure(EntityTypeBuilder<BloquePlanificado> builder)
    {
        builder.ToTable("BloquesPlanificados");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).ValueGeneratedNever();

        builder.Property(b => b.Fecha).IsRequired();
        builder.Property(b => b.MinutosPlanificados).IsRequired();
        builder.Property(b => b.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
        builder.Property(b => b.Notas).HasMaxLength(300);

        builder.HasIndex(b => new { b.PlanProduccionId, b.Fecha });

        builder.HasOne(b => b.TareaProduccion)
            .WithMany()
            .HasForeignKey(b => b.TareaProduccionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
