namespace Wardrobe.Core.Entities;

public class Permiso
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;

    // Relacion de muchos a muchos con Rol
    public IReadOnlyCollection<RolPermiso> RolPermisos => _rolPermisos.AsReadOnly();
    private readonly List<RolPermiso> _rolPermisos = new();

    private Permiso() { }
    public Permiso(string nombre, string code)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        Code = code;
    }

}