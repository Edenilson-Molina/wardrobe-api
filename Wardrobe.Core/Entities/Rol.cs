namespace Wardrobe.Core.Entities;

public class Rol
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }

    public IReadOnlyCollection<UsuarioRol> usuarioRoles => _usuarioRoles.AsReadOnly();
    private readonly List<UsuarioRol> _usuarioRoles = new();

    public IReadOnlyCollection<RolPermiso> rolPermisos => _rolPermisos.AsReadOnly();
    private readonly List<RolPermiso> _rolPermisos = new();


    private Rol() { }
    public Rol(string name, string code)
    {
        Id = Guid.NewGuid();
        Name = name;
        Code = code;
    }

    public void AsignarPermisos(Guid permisoId)
    {
        if (!_rolPermisos.Any(rp => rp.PermisoId == permisoId))
        {
            var rolPermiso = new RolPermiso(this.Id, permisoId);
            _rolPermisos.Add(rolPermiso);
        }
    }
}
