using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class SesionTrabajoConfiguration : IEntityTypeConfiguration<SesionTrabajo>
{
    public void Configure(EntityTypeBuilder<SesionTrabajo> builder)
    {
        builder.ToTable("SesionesTrabajo");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.Property(s => s.Inicio).IsRequired();
        builder.Property(s => s.Origen).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(s => s.RegistradoPorNombre).HasMaxLength(120);
        builder.Property(s => s.MotivoCorreccion).HasMaxLength(400);
        builder.Property(s => s.CorregidoPorNombre).HasMaxLength(120);

        builder.HasIndex(s => s.TareaProduccionId);
        builder.HasIndex(s => s.TareaProduccionId)
            .HasDatabaseName("IX_SesionesTrabajo_TareaProduccionId_Activa")
            .IsUnique()
            .HasFilter("\"Fin\" IS NULL");
    }
}
