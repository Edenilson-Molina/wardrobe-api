using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class DisponibilidadEtapaConfiguration : IEntityTypeConfiguration<DisponibilidadEtapa>
{
    public void Configure(EntityTypeBuilder<DisponibilidadEtapa> builder)
    {
        builder.ToTable("DisponibilidadesEtapa");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();

        builder.Property(d => d.Actividad)
            .HasConversion<string>()
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(d => d.DiaSemana)
            .HasConversion<int>()
            .IsRequired();

        builder.Property(d => d.MinutosDisponibles).IsRequired();
        builder.Property(d => d.Activa).IsRequired().HasDefaultValue(true);

        builder.HasIndex(d => new { d.Actividad, d.DiaSemana }).IsUnique();
    }
}
