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
}
