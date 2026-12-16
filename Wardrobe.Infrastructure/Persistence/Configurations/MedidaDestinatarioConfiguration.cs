using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class MedidaDestinatarioConfiguration : IEntityTypeConfiguration<MedidaDestinatario>
{
    private static readonly JsonSerializerOptions JsonOptions = new();

    public void Configure(EntityTypeBuilder<MedidaDestinatario> builder)
    {
        builder.ToTable("MedidasDestinatario");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();

        builder.Property(m => m.VersionEsquema).IsRequired();
        builder.Property(m => m.Unidad).IsRequired().HasMaxLength(20);
        builder.Property(m => m.FechaToma).IsRequired();
        builder.Property(m => m.LugarToma).IsRequired().HasMaxLength(80);
        builder.Property(m => m.Notas).HasMaxLength(500);

        var comparer = new ValueComparer<Dictionary<string, decimal>>(
            (a, b) => (a ?? new()).Count == (b ?? new()).Count &&
                      !(a ?? new()).Except(b ?? new()).Any(),
            v => v.Aggregate(0, (acc, kv) => HashCode.Combine(acc, kv.Key.GetHashCode(), kv.Value.GetHashCode())),
            v => v.ToDictionary(kv => kv.Key, kv => kv.Value));

        builder.Property(m => m.Valores)
            .HasColumnType("jsonb")
            .HasConversion(
                v => JsonSerializer.Serialize(v, JsonOptions),
                v => JsonSerializer.Deserialize<Dictionary<string, decimal>>(v, JsonOptions) ?? new Dictionary<string, decimal>())
            .Metadata.SetValueComparer(comparer);

        builder.HasOne(m => m.TipoPrenda)
            .WithMany()
            .HasForeignKey(m => m.TipoPrendaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(m => m.EsquemaMedida)
            .WithMany()
            .HasForeignKey(m => m.EsquemaMedidaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(m => new { m.DestinatarioId, m.TipoPrendaId, m.FechaToma });
    }
}
