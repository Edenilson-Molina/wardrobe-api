using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PedidoObservacionConfiguration : IEntityTypeConfiguration<PedidoObservacion>
{
    public void Configure(EntityTypeBuilder<PedidoObservacion> builder)
    {
        builder.ToTable("PedidoObservaciones");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).ValueGeneratedNever();

        builder.Property(o => o.Contenido).IsRequired().HasMaxLength(600);
        builder.Property(o => o.AutorNombre).HasMaxLength(120);
        builder.HasIndex(o => o.PedidoId);
    }
}
