using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface IUsuarioRepository
{
    Task<Usuario?> GetByUserNameOrEmailWithRolesAsync(
        string userNameOrEmail,
        CancellationToken cancellationToken = default);

    Task<Usuario?> GetByIdWithRolesAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<Usuario?> GetByIdForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Usuario>> ListWithRolesAsync(
        string? query = null,
        bool? activo = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByUserNameAsync(
        string userName,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);

    Task<int> CountActiveAdminsAsync(
        Guid? excludeUserId = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rol>> ListRolesWithPermisosAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Rol>> GetRolesByCodesAsync(
        IEnumerable<string> codes,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default);
}
