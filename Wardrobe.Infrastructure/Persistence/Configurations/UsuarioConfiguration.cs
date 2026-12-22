using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Name).IsRequired().HasMaxLength(150);
        builder.Property(u => u.LastName).IsRequired().HasMaxLength(150);
        builder.Property(u => u.Email).IsRequired().HasMaxLength(150);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.UserName).IsRequired().HasMaxLength(150);
        builder.HasIndex(u => u.UserName).IsUnique();
        builder.Property(u => u.Password).IsRequired().HasMaxLength(500);
        builder.Property(u => u.Activo).IsRequired().HasDefaultValue(true);
        
        builder.HasMany(u => u.UsuarioRoles).WithOne(ur => ur.Usuario).HasForeignKey(ur => ur.UsuarioId);
    }
}
