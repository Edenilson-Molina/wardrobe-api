using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;
using Wardrobe.Core.Security;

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
            .AsSplitQuery()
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
            .AsSplitQuery()
            .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
                    .ThenInclude(r => r.rolPermisos)
                        .ThenInclude(rp => rp.Permiso)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public Task<Usuario?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _context.Usuarios
            .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Usuario>> ListWithRolesAsync(
        string? query = null,
        bool? activo = null,
        CancellationToken cancellationToken = default)
    {
        var q = _context.Usuarios
            .AsNoTracking()
            .AsSplitQuery()
            .Include(u => u.UsuarioRoles)
                .ThenInclude(ur => ur.Rol)
            .AsQueryable();

        if (activo.HasValue)
        {
            q = q.Where(u => u.Activo == activo.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = $"%{query.Trim()}%";
            q = q.Where(u =>
                EF.Functions.ILike(u.Name, term) ||
                EF.Functions.ILike(u.LastName, term) ||
                EF.Functions.ILike(u.UserName, term) ||
                EF.Functions.ILike(u.Email, term));
        }

        return await q
            .OrderByDescending(u => u.Activo)
            .ThenBy(u => u.Name)
            .ThenBy(u => u.LastName)
            .ToListAsync(cancellationToken);
    }

    public Task<bool> ExistsByUserNameAsync(
        string userName,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = userName.Trim().ToLowerInvariant();
        return _context.Usuarios.AnyAsync(
            u => u.UserName.ToLower() == normalized && (!excludeUserId.HasValue || u.Id != excludeUserId.Value),
            cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();
        return _context.Usuarios.AnyAsync(
            u => u.Email.ToLower() == normalized && (!excludeUserId.HasValue || u.Id != excludeUserId.Value),
            cancellationToken);
    }

    public Task<int> CountActiveAdminsAsync(
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default)
    {
        return _context.Usuarios.CountAsync(
            u => u.Activo
                 && (!excludeUserId.HasValue || u.Id != excludeUserId.Value)
                 && u.UsuarioRoles.Any(ur => ur.Rol.Code == RolesSistema.Administrador),
            cancellationToken);
    }

    public async Task<IReadOnlyList<Rol>> ListRolesWithPermisosAsync(
        CancellationToken cancellationToken = default)
    {
        return await _context.Roles
            .AsNoTracking()
            .AsSplitQuery()
            .Include(r => r.rolPermisos)
                .ThenInclude(rp => rp.Permiso)
            .OrderBy(r => r.Name)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Rol>> GetRolesByCodesAsync(
        IEnumerable<string> codes,
        CancellationToken cancellationToken = default)
    {
        var normalized = codes
            .Select(c => c.Trim().ToUpperInvariant())
            .Where(c => !string.IsNullOrEmpty(c))
            .Distinct()
            .ToList();

        return await _context.Roles
            .Where(r => normalized.Contains(r.Code.ToUpper()))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default)
    {
        await _context.Usuarios.AddAsync(usuario, cancellationToken);
    }
}
