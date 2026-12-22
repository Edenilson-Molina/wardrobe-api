using Wardrobe.Application.Dtos.Auth;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByUserNameOrEmailWithRolesAsync(
            request.UserNameOrEmail.Trim(),
            cancellationToken);

        if (usuario is null || !_passwordHasher.VerifyPassword(usuario, usuario.Password, request.Password))
        {
            return null;
        }

        if (!usuario.Activo)
        {
            throw new DomainException("Tu cuenta está desactivada. Contacta al administrador.");
        }

        var (roles, permisos) = ExtraerRolesYPermisos(usuario);
        var (token, expiresAt) = _jwtTokenService.GenerateToken(usuario, roles, permisos);

        return new LoginResponse(
            token,
            expiresAt,
            MapearUsuario(usuario, roles, permisos));
    }

    public async Task<AuthenticatedUserResponse?> GetCurrentUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdWithRolesAsync(userId, cancellationToken);
        if (usuario is null || !usuario.Activo)
        {
            return null;
        }

        var (roles, permisos) = ExtraerRolesYPermisos(usuario);
        return MapearUsuario(usuario, roles, permisos);
    }

    public async Task<AuthenticatedUserResponse> UpdateCurrentUserProfileAsync(
        Guid userId,
        ActualizarMiPerfilRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdForUpdateAsync(userId, cancellationToken)
            ?? throw new NotFoundException("El usuario autenticado no existe.");

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (await _usuarioRepository.ExistsByUserNameAsync(userName, userId, cancellationToken))
        {
            throw new DomainException($"El nombre de usuario '{userName}' ya está en uso.");
        }

        if (await _usuarioRepository.ExistsByEmailAsync(email, userId, cancellationToken))
        {
            throw new DomainException($"El correo '{email}' ya está en uso.");
        }

        usuario.ActualizarPerfil(request.Name.Trim(), request.LastName.Trim(), email, userName);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var actualizado = await _usuarioRepository.GetByIdWithRolesAsync(userId, cancellationToken) ?? usuario;
        var (roles, permisos) = ExtraerRolesYPermisos(actualizado);
        return MapearUsuario(actualizado, roles, permisos);
    }

    public async Task ChangeCurrentUserPasswordAsync(
        Guid userId,
        CambiarMiPasswordRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdForUpdateAsync(userId, cancellationToken)
            ?? throw new NotFoundException("El usuario autenticado no existe.");

        if (!_passwordHasher.VerifyPassword(usuario, usuario.Password, request.CurrentPassword))
        {
            throw new DomainException("La contraseña actual es incorrecta.");
        }

        var hash = _passwordHasher.HashPassword(usuario, request.NewPassword);
        usuario.ActualizarPasswordHash(hash);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static (IReadOnlyCollection<string> Roles, IReadOnlyCollection<string> Permisos) ExtraerRolesYPermisos(
        Usuario usuario)
    {
        var roles = usuario.UsuarioRoles
            .Select(ur => ur.Rol.Code)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToArray();

        var permisos = usuario.UsuarioRoles
            .SelectMany(ur => ur.Rol.rolPermisos)
            .Select(rp => rp.Permiso.Code)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToArray();

        return (roles, permisos);
    }

    private static AuthenticatedUserResponse MapearUsuario(
        Usuario usuario,
        IReadOnlyCollection<string> roles,
        IReadOnlyCollection<string> permisos) =>
        new(
            usuario.Id,
            usuario.Name,
            usuario.LastName,
            usuario.Email,
            usuario.UserName,
            roles,
            permisos);
}
