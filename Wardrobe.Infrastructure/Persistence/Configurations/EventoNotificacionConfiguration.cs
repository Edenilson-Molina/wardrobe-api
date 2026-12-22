using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class EventoNotificacionConfiguration : IEntityTypeConfiguration<EventoNotificacion>
{
    public void Configure(EntityTypeBuilder<EventoNotificacion> builder)
    {
        builder.ToTable("EventosNotificacion");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.PedidoId).IsRequired();
        builder.Property(e => e.CodigoPlantilla).IsRequired().HasMaxLength(60);
        builder.Property(e => e.Canal).IsRequired().HasMaxLength(30);
        builder.Property(e => e.ContenidoGenerado).IsRequired().HasMaxLength(1500);
        builder.Property(e => e.RegistradoPorNombre).HasMaxLength(150);

        builder.HasIndex(e => e.PedidoId);
    }
}
