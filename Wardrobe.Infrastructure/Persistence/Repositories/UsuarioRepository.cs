using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly WardrobeDbContext _context;

    public UsuarioRepository(WardrobeDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> GetByUserNameOrEmailWithRolesAsync(
        string userNameOrEmail,
        CancellationToken cancellationToken = default)
    {
        var normalized = userNameOrEmail.Trim().ToLowerInvariant();

        return _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.rolPermisos)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(
                u => u.UserName.ToLower() == normalized || u.Email.ToLower() == normalized,
                cancellationToken);
    }

    public Task<Usuario?> GetByIdWithRolesAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Usuarios
            .AsNoTracking()
            .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.rolPermisos)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
