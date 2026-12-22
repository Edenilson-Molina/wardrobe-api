using Wardrobe.Application.Dtos.Usuarios;

namespace Wardrobe.Application.Interfaces;

public interface IUsuariosService
{
    Task<IReadOnlyList<UsuarioResumenResponse>> ListAsync(
        string? query = null,
        bool? activo = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<RolResumenResponse>> ListRolesAsync(
        CancellationToken cancellationToken = default);

    Task<UsuarioResumenResponse> CreateAsync(
        CrearUsuarioRequest request,
        CancellationToken cancellationToken = default);

    Task<UsuarioResumenResponse> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default);

    Task CambiarPasswordAsync(
        Guid id,
        CambiarPasswordUsuarioRequest request,
        CancellationToken cancellationToken = default);

    Task<UsuarioResumenResponse> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoUsuarioRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default);
}
