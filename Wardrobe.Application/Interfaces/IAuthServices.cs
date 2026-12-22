using Wardrobe.Application.Dtos.Auth;
using Wardrobe.Core.Entities;

namespace Wardrobe.Application.Interfaces;

public interface IPasswordHasherService
{
    string HashPassword(Usuario usuario, string password);
    bool VerifyPassword(Usuario usuario, string passwordHash, string password);
}

public interface IJwtTokenService
{
    (string Token, DateTimeOffset ExpiresAt) GenerateToken(
        Usuario usuario,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permisos);
}

public interface ITokenRevocationService
{
    void Revoke(string jti, DateTimeOffset expiresAt);
    bool IsRevoked(string jti);
}

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<AuthenticatedUserResponse?> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<AuthenticatedUserResponse> UpdateCurrentUserProfileAsync(
        Guid userId,
        ActualizarMiPerfilRequest request,
        CancellationToken cancellationToken = default);

    Task ChangeCurrentUserPasswordAsync(
        Guid userId,
        CambiarMiPasswordRequest request,
        CancellationToken cancellationToken = default);
}
