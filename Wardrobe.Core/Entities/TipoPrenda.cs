using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class TipoPrenda : BaseEntity
{
    public string Nombre { get; private set; } = string.Empty;
    public string Codigo { get; private set; } = string.Empty;
    public GeneroPrenda Genero { get; private set; } = GeneroPrenda.Hombre;
    public decimal PrecioBase { get; private set; }
    public bool Activo { get; private set; } = true;

    public IReadOnlyCollection<EsquemaMedida> Esquemas => _esquemas.AsReadOnly();
    private readonly List<EsquemaMedida> _esquemas = new();

    private TipoPrenda() { }

    public TipoPrenda(
        string nombre,
        string codigo,
        decimal precioBase,
        GeneroPrenda genero = GeneroPrenda.Hombre,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del tipo de prenda es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(codigo))
        {
            throw new DomainException("El código del tipo de prenda es obligatorio.");
        }

        if (precioBase < 0)
        {
            throw new DomainException("El precio base no puede ser negativo.");
        }

        Nombre = nombre.Trim();
        Codigo = codigo.Trim().ToUpperInvariant();
        Genero = genero;
        PrecioBase = decimal.Round(precioBase, 2, MidpointRounding.AwayFromZero);
        RegistrarCreacion(usuarioId);
    }

    public void ActualizarPresentacion(string nombre, GeneroPrenda genero, Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            throw new DomainException("El nombre del tipo de prenda es obligatorio.");
        }

        Nombre = nombre.Trim();
        Genero = genero;
        RegistrarActualizacion(usuarioId);
    }

    public void ActualizarPrecioBase(decimal nuevoPrecio, Guid? usuarioId = null)
    {
        if (nuevoPrecio < 0)
        {
            throw new DomainException("El precio base no puede ser negativo.");
        }

        PrecioBase = decimal.Round(nuevoPrecio, 2, MidpointRounding.AwayFromZero);
        RegistrarActualizacion(usuarioId);
    }

    public EsquemaMedida AgregarEsquema(
        int version,
        IReadOnlyCollection<string> camposRequeridos,
        string unidad = "cm",
        Guid? usuarioId = null)
    {
        foreach (var esquemaExistente in _esquemas.Where(e => e.Activo))
        {
            esquemaExistente.Desactivar(usuarioId);
        }

        var nuevo = new EsquemaMedida(Id, version, camposRequeridos, unidad, usuarioId);
        _esquemas.Add(nuevo);
        return nuevo;
    }
}
