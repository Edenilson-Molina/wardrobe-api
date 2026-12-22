using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class PedidoConfiguration : IEntityTypeConfiguration<Pedido>
{
    public void Configure(EntityTypeBuilder<Pedido> builder)
    {
        builder.ToTable("Pedidos");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();

        builder.Property(p => p.Correlativo).IsRequired().HasMaxLength(20);
        builder.HasIndex(p => p.Correlativo).IsUnique();

        builder.Property(p => p.Estado).HasConversion<string>().HasMaxLength(25).IsRequired();
        builder.Property(p => p.AnticipoAcordado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.TotalAcordado).HasColumnType("numeric(12,2)").IsRequired();
        builder.Property(p => p.Observaciones).HasMaxLength(600);
        builder.Property(p => p.EntregadoPorNombre).HasMaxLength(150);
        builder.Property(p => p.RecibidoPorNombre).HasMaxLength(150);
        builder.Property(p => p.NotasEntrega).HasMaxLength(500);

        builder.HasOne(p => p.Cliente)
            .WithMany()
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(p => p.Prendas)
            .WithOne()
            .HasForeignKey(pp => pp.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.Prendas).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.NotasSeguimiento)
            .WithOne()
            .HasForeignKey(o => o.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(p => p.NotasSeguimiento).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(p => p.Pagos)
            .WithOne(pg => pg.Pedido)
            .HasForeignKey(pg => pg.PedidoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(p => p.Pagos).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
