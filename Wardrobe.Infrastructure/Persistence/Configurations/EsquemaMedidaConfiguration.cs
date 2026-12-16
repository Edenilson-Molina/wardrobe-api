using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class EsquemaMedidaConfiguration : IEntityTypeConfiguration<EsquemaMedida>
{
    private static readonly JsonSerializerOptions JsonOptions = new();

    public void Configure(EntityTypeBuilder<EsquemaMedida> builder)
    {
        builder.ToTable("EsquemasMedidas");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();

        builder.Property(e => e.Version).IsRequired();
        builder.Property(e => e.Unidad).IsRequired().HasMaxLength(20);
        builder.Property(e => e.Activo).IsRequired().HasDefaultValue(true);

        var comparer = new ValueComparer<List<string>>(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => v.Aggregate(0, (acc, item) => HashCode.Combine(acc, item.GetHashCode())),
            v => v.ToList());

        builder.Property(e => e.CamposRequeridos)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<List<string>>(v, JsonOptions) ?? new List<string>())
            .Metadata.SetValueComparer(comparer);

        builder.HasIndex(e => new { e.TipoPrendaId, e.Version }).IsUnique();
    }
}
