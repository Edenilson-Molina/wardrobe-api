using Wardrobe.Application.Dtos.Usuarios;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.Application.Services;

public class UsuariosService : IUsuariosService
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UsuariosService(
        IUsuarioRepository usuarioRepository,
        IPasswordHasherService passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UsuarioResumenResponse>> ListAsync(
        string? query = null,
        bool? activo = null,
        CancellationToken cancellationToken = default)
    {
        var usuarios = await _usuarioRepository.ListWithRolesAsync(query, activo, cancellationToken);
        return usuarios.Select(MapResumen).ToList();
    }

    public async Task<IReadOnlyList<RolResumenResponse>> ListRolesAsync(
        CancellationToken cancellationToken = default)
    {
        var roles = await _usuarioRepository.ListRolesWithPermisosAsync(cancellationToken);
        return roles.Select(r => new RolResumenResponse(
            r.Id,
            r.Code,
            r.Name,
            r.rolPermisos
                .Select(rp => rp.Permiso.Nombre)
                .Distinct()
                .OrderBy(n => n)
                .ToList()
        )).ToList();
    }

    public async Task<UsuarioResumenResponse> CreateAsync(
        CrearUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (await _usuarioRepository.ExistsByUserNameAsync(userName, null, cancellationToken))
        {
            throw new DomainException($"Ya existe un usuario registrado con el nombre de usuario '{userName}'.");
        }

        if (await _usuarioRepository.ExistsByEmailAsync(email, null, cancellationToken))
        {
            throw new DomainException($"Ya existe un usuario registrado con el correo '{email}'.");
        }

        var roles = await ResolveRolesAsync(request.Roles, cancellationToken);

        var temp = new Usuario(
            request.Name.Trim(),
            request.LastName.Trim(),
            email,
            userName,
            string.Empty,
            request.Activo);

        var hash = _passwordHasher.HashPassword(temp, request.Password);
        temp.ActualizarPasswordHash(hash);
        temp.SincronizarRoles(roles);

        await _usuarioRepository.AddAsync(temp, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var creado = await _usuarioRepository.GetByIdWithRolesAsync(temp.Id, cancellationToken) ?? temp;
        return MapResumen(creado);
    }

    public async Task<UsuarioResumenResponse> UpdateAsync(
        Guid id,
        ActualizarUsuarioRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new NotFoundException("El usuario solicitado no existe.");

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        if (await _usuarioRepository.ExistsByUserNameAsync(userName, id, cancellationToken))
        {
            throw new DomainException($"Ya existe otro usuario con el nombre de usuario '{userName}'.");
        }

        if (await _usuarioRepository.ExistsByEmailAsync(email, id, cancellationToken))
        {
            throw new DomainException($"Ya existe otro usuario con el correo '{email}'.");
        }

        var roles = await ResolveRolesAsync(request.Roles, cancellationToken);
        var seraAdmin = roles.Any(r => string.Equals(r.Code, RolesSistema.Administrador, StringComparison.OrdinalIgnoreCase));

        if (id == currentUserId && !request.Activo)
        {
            throw new DomainException("No puedes desactivar tu propia cuenta mientras tienes la sesión iniciada.");
        }

        var eraAdminActivo = usuario.Activo && usuario.UsuarioRoles.Any(ur =>
            string.Equals(ur.Rol.Code, RolesSistema.Administrador, StringComparison.OrdinalIgnoreCase));

        if (eraAdminActivo && (!request.Activo || !seraAdmin))
        {
            var otrosAdminsActivos = await _usuarioRepository.CountActiveAdminsAsync(id, cancellationToken);
            if (otrosAdminsActivos == 0)
            {
                throw new DomainException("Debe existir al menos un administrador activo en el sistema.");
            }
        }

        usuario.ActualizarPerfil(request.Name.Trim(), request.LastName.Trim(), email, userName);
        usuario.CambiarEstado(request.Activo);
        usuario.SincronizarRoles(roles);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var actualizado = await _usuarioRepository.GetByIdWithRolesAsync(id, cancellationToken) ?? usuario;
        return MapResumen(actualizado);
    }

    public async Task CambiarPasswordAsync(
        Guid id,
        CambiarPasswordUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new NotFoundException("El usuario solicitado no existe.");

        var hash = _passwordHasher.HashPassword(usuario, request.NewPassword);
        usuario.ActualizarPasswordHash(hash);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<UsuarioResumenResponse> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoUsuarioRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.GetByIdForUpdateAsync(id, cancellationToken)
            ?? throw new NotFoundException("El usuario solicitado no existe.");

        if (id == currentUserId && !request.Activo)
        {
            throw new DomainException("No puedes desactivar tu propia cuenta mientras tienes la sesión iniciada.");
        }

        var eraAdminActivo = usuario.Activo && usuario.UsuarioRoles.Any(ur =>
            string.Equals(ur.Rol.Code, RolesSistema.Administrador, StringComparison.OrdinalIgnoreCase));

        if (eraAdminActivo && !request.Activo)
        {
            var otrosAdminsActivos = await _usuarioRepository.CountActiveAdminsAsync(id, cancellationToken);
            if (otrosAdminsActivos == 0)
            {
                throw new DomainException("Debe existir al menos un administrador activo en el sistema.");
            }
        }

        usuario.CambiarEstado(request.Activo);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var actualizado = await _usuarioRepository.GetByIdWithRolesAsync(id, cancellationToken) ?? usuario;
        return MapResumen(actualizado);
    }

    private async Task<IReadOnlyList<Rol>> ResolveRolesAsync(
        IReadOnlyList<string> roleCodes,
        CancellationToken cancellationToken)
    {
        var roles = await _usuarioRepository.GetRolesByCodesAsync(roleCodes, cancellationToken);
        if (roles.Count == 0)
        {
            throw new DomainException("Debes seleccionar al menos un rol válido.");
        }

        if (roles.Count != roleCodes.Select(c => c.Trim().ToUpperInvariant()).Distinct().Count())
        {
            throw new DomainException("Uno o más roles seleccionados no existen en el sistema.");
        }

        return roles;
    }

    private static UsuarioResumenResponse MapResumen(Usuario u) => new(
        u.Id,
        u.Name,
        u.LastName,
        u.Email,
        u.UserName,
        u.Activo,
        u.UsuarioRoles.Select(ur => ur.Rol.Code).OrderBy(c => c).ToList(),
        u.UsuarioRoles.Select(ur => ur.Rol.Name).OrderBy(n => n).ToList()
    );
}
