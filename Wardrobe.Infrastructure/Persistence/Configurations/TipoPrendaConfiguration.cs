using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class TipoPrendaConfiguration : IEntityTypeConfiguration<TipoPrenda>
{
    public void Configure(EntityTypeBuilder<TipoPrenda> builder)
    {
        builder.ToTable("TiposPrenda");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.Nombre).IsRequired().HasMaxLength(120);
        builder.Property(t => t.Codigo).IsRequired().HasMaxLength(60);
        builder.HasIndex(t => t.Codigo).IsUnique();
        builder.Property(t => t.Genero)
            .HasConversion<string>()
            .HasMaxLength(20)
            .HasDefaultValue(GeneroPrenda.Hombre)
            .IsRequired();

        builder.Property(t => t.PrecioBase).IsRequired().HasColumnType("numeric(12,2)");
        builder.Property(t => t.Activo).IsRequired().HasDefaultValue(true);

        builder.HasMany(t => t.Esquemas)
            .WithOne(e => e.TipoPrenda)
            .HasForeignKey(e => e.TipoPrendaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
