using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PlanPrendaConfiguration : IEntityTypeConfiguration<PlanPrenda>
{
    public void Configure(EntityTypeBuilder<PlanPrenda> builder)
    {
        builder.ToTable("PlanPrendas");
        builder.HasKey(pp => pp.Id);
        builder.Property(pp => pp.Id).ValueGeneratedNever();

        builder.Property(pp => pp.PuntosAsignados).IsRequired();
        builder.Property(pp => pp.Prioridad).IsRequired();

        builder.HasIndex(pp => new { pp.PlanProduccionId, pp.PedidoPrendaId }).IsUnique();

        builder.HasOne(pp => pp.PedidoPrenda)
            .WithMany()
            .HasForeignKey(pp => pp.PedidoPrendaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
