namespace Wardrobe.Core.Entities;

public class Usuario
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string UserName { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;

    public IReadOnlyCollection<UsuarioRol> UsuarioRoles => _usuarioRoles.AsReadOnly();
    private readonly List<UsuarioRol> _usuarioRoles = new();

    private Usuario() { }
    public Usuario(string name, string lastName, string email, string userName, string passwordHash)
    {
        Id = Guid.NewGuid();
        Name = name;
        LastName = lastName;
        Email = email;
        UserName = userName;
        Password = passwordHash;
    }

    public void AsignarRol(Rol rol)
    {
        if (!_usuarioRoles.Any(ur => ur.RolId == rol.Id))
        {
            _usuarioRoles.Add(new UsuarioRol(Id, rol.Id));
        }
    }

    public void RemoverRol(Guid rolId)
    {
        var rolExistente = _usuarioRoles.FirstOrDefault(ur => ur.RolId == rolId);
        if (rolExistente != null)
        {
            _usuarioRoles.Remove(rolExistente);
        }
    }

}
