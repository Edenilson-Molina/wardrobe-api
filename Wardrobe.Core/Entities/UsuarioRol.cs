namespace Wardrobe.Core.Entities;

public class UsuarioRol
{
    public Guid UsuarioId { get; private set; }
    public Usuario Usuario { get; private set; } = null!;

    public Guid RolId { get; private set; }
    public Rol Rol { get; private set; } = null!;

    private UsuarioRol() { }

    public UsuarioRol(Guid usuarioId, Guid rolId)
    {
        UsuarioId = usuarioId;
        RolId = rolId;
    }
}
