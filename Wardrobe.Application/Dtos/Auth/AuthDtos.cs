namespace Wardrobe.Application.Dtos.Auth;

public sealed record LoginRequest(string UserNameOrEmail, string Password);

public sealed record UsuarioAutenticadoResponse(
    Guid Id,
    string Name,
    string LastName,
    string Email,
    string UserName,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permisos);

public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    UsuarioAutenticadoResponse Usuario);
