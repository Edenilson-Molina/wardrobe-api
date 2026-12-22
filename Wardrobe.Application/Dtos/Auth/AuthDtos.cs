namespace Wardrobe.Application.Dtos.Auth;

public sealed record LoginRequest(string UserNameOrEmail, string Password);

public sealed record AuthenticatedUserResponse(
    Guid Id,
    string Name,
    string LastName,
    string Email,
    string UserName,
    IReadOnlyCollection<string> Roles,
    IReadOnlyCollection<string> Permissions);

public sealed record LoginResponse(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    AuthenticatedUserResponse User);

public sealed record ActualizarMiPerfilRequest(
    string Name,
    string LastName,
    string Email,
    string UserName);

public sealed record CambiarMiPasswordRequest(
    string CurrentPassword,
    string NewPassword);
