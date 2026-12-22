using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class ConfiguracionCapacidadConfiguration : IEntityTypeConfiguration<ConfiguracionCapacidad>
{
    public void Configure(EntityTypeBuilder<ConfiguracionCapacidad> builder)
    {
        builder.ToTable("ConfiguracionesCapacidad");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();

        builder.Property(c => c.CapacidadPuntosSemanal).IsRequired();
        builder.Property(c => c.MetaPrendasSemanal).IsRequired();
        builder.Property(c => c.PuntosBasica).IsRequired();
        builder.Property(c => c.PuntosMedia).IsRequired();
        builder.Property(c => c.PuntosAlta).IsRequired();
        builder.Property(c => c.MinutosBasica).IsRequired();
        builder.Property(c => c.MinutosMedia).IsRequired();
        builder.Property(c => c.MinutosAlta).IsRequired();
    }
}
