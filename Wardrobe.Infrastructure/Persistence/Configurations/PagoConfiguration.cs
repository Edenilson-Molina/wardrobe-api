using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.ToTable("Pagos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Monto).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.Tipo).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(p => p.Metodo).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(p => p.Estado).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(p => p.FechaPago).IsRequired();

        builder.Property(p => p.Referencia).HasMaxLength(100);
        builder.Property(p => p.Observaciones).HasMaxLength(400);
        builder.Property(p => p.RegistradoPorNombre).HasMaxLength(120);
        builder.Property(p => p.AnuladoPorNombre).HasMaxLength(120);
        builder.Property(p => p.MotivoAnulacion).HasMaxLength(400);

        builder.HasIndex(p => new { p.PedidoId, p.FechaPago });
    }
}
