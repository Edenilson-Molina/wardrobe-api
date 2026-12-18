using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class TareaProduccionConfiguration : IEntityTypeConfiguration<TareaProduccion>
{
    public void Configure(EntityTypeBuilder<TareaProduccion> builder)
    {
        builder.ToTable("TareasProduccion");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Actividad).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(t => t.Estado).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(t => t.Ciclo).IsRequired();
        builder.Property(t => t.Orden).IsRequired();

        builder.Property(t => t.MotivoOmision).HasMaxLength(400);
        builder.Property(t => t.OmitidaPorNombre).HasMaxLength(120);

        builder.HasIndex(t => new { t.PedidoPrendaId, t.Actividad, t.Ciclo }).IsUnique();
        builder.HasIndex(t => t.PedidoPrendaId);

        builder.HasOne(t => t.PedidoPrenda)
            .WithMany(pp => pp.Tareas)
            .HasForeignKey(t => t.PedidoPrendaId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(t => t.Sesiones)
            .WithOne(s => s.TareaProduccion)
            .HasForeignKey(s => s.TareaProduccionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(t => t.Sesiones).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
