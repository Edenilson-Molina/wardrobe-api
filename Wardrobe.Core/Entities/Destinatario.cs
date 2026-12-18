using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class Destinatario : BaseEntity
{
    public Guid ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public string Nombre { get; private set; } = string.Empty;
    public GeneroPrenda? Genero { get; private set; }
    public string? Relacion { get; private set; }
    public string? Notas { get; private set; }
    public bool Activo { get; private set; } = true;

    public IReadOnlyCollection<MedidaDestinatario> Medidas => _medidas.AsReadOnly();
    private readonly List<MedidaDestinatario> _medidas = new();

    private Destinatario() { }

    public Destinatario(
        Guid clienteId,
        string nombre,
        string? relacion = null,
        string? notas = null,
        Guid? usuarioId = null,
        GeneroPrenda? genero = null)
    {
        if (clienteId == Guid.Empty)
        {
            throw new DomainException("El destinatario debe asociarse a un cliente válido.");
        }

        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del destinatario es obligatorio.");
        }

        ClienteId = clienteId;
        Nombre = nombre.Trim();
        Genero = genero;
        Relacion = string.IsNullOrWhiteSpace(relacion) ? null : relacion.Trim();
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarCreacion(usuarioId);
    }

    public void Actualizar(
        string nombre,
        string? relacion,
        string? notas,
        Guid? usuarioId = null,
        GeneroPrenda? genero = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del destinatario es obligatorio.");
        }

        Nombre = nombre.Trim();
        Genero = genero;
        Relacion = string.IsNullOrWhiteSpace(relacion) ? null : relacion.Trim();
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarActualizacion(usuarioId);
    }

    public MedidaDestinatario RegistrarMedida(
        EsquemaMedida esquema,
        IReadOnlyDictionary<string, decimal> valores,
        string lugarToma = "Taller",
        Guid? tomadoPorUsuarioId = null,
        DateTimeOffset? fechaToma = null,
        string? notas = null)
    {
        var medida = new MedidaDestinatario(
            Id,
            esquema,
            valores,
            lugarToma,
            tomadoPorUsuarioId,
            fechaToma,
            notas);

        _medidas.Add(medida);
        return medida;
    }
}
