namespace Wardrobe.Application.Dtos.Usuarios;

public sealed record RolResumenResponse(
    Guid Id,
    string Code,
    string Name,
    IReadOnlyList<string> Permisos
);

public sealed record UsuarioResumenResponse(
    Guid Id,
    string Name,
    string LastName,
    string Email,
    string UserName,
    bool Activo,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> RoleNames
);

public sealed record CrearUsuarioRequest(
    string Name,
    string LastName,
    string Email,
    string UserName,
    string Password,
    IReadOnlyList<string> Roles,
    bool Activo = true
);

public sealed record ActualizarUsuarioRequest(
    string Name,
    string LastName,
    string Email,
    string UserName,
    IReadOnlyList<string> Roles,
    bool Activo
);

public sealed record CambiarPasswordUsuarioRequest(
    string NewPassword
);

public sealed record CambiarEstadoUsuarioRequest(
    bool Activo
);
