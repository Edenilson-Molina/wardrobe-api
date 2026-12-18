using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class Cliente : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public GeneroPrenda? Genero { get; private set; }
    public string? Telefono { get; private set; }
    public string? Email { get; private set; }
    public string? Notas { get; private set; }
    public bool AutorizadoSinAnticipo { get; private set; }
    public bool Activo { get; private set; } = true;

    public IReadOnlyCollection<Destinatario> Destinatarios => _destinatarios.AsReadOnly();
    private readonly List<Destinatario> _destinatarios = new();

    private Cliente() { }

    public Cliente(
        string nombre,
        string? telefono = null,
        string? email = null,
        string? notas = null,
        Guid? usuarioId = null,
        GeneroPrenda? genero = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del cliente es obligatorio.");
        }

        Nombre = nombre.Trim();
        Genero = genero;
        Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarCreacion(usuarioId);
    }

    public void Actualizar(
        string nombre,
        string? telefono,
        string? email,
        string? notas,
        Guid? usuarioId = null,
        GeneroPrenda? genero = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del cliente es obligatorio.");
        }

        Nombre = nombre.Trim();
        Genero = genero;
        Telefono = string.IsNullOrWhiteSpace(telefono) ? null : telefono.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarActualizacion(usuarioId);
    }

    public void ConfigurarExcepcionAnticipo(bool autorizado, Guid? usuarioId = null)
    {
        AutorizadoSinAnticipo = autorizado;
        RegistrarActualizacion(usuarioId);
    }

    public Destinatario AgregarDestinatario(
        string nombre,
        string? relacion = null,
        string? notas = null,
        Guid? usuarioId = null,
        GeneroPrenda? genero = null)
    {
        var destinatario = new Destinatario(Id, nombre, relacion, notas, usuarioId, genero);
        _destinatarios.Add(destinatario);
        return destinatario;
    }
}
