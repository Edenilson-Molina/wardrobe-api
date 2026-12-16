using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class EsquemaMedida : BaseEntity
{
    public Guid TipoPrendaId { get; private set; }
    public TipoPrenda TipoPrenda { get; private set; } = null!;
    public int Version { get; private set; }
    public string Unidad { get; private set; } = "cm";
    public List<string> CamposRequeridos { get; private set; } = new();
    public bool Activo { get; private set; } = true;

    private EsquemaMedida() { }

    public EsquemaMedida(
        Guid tipoPrendaId,
        int version,
        IReadOnlyCollection<string> camposRequeridos,
        string unidad = "cm",
        Guid? usuarioId = null)
    {
        if (tipoPrendaId == Guid.Empty)
        {
            throw new DomainException("El esquema debe pertenecer a un tipo de prenda válido.");
        }

        if (version <= 0)
        {
            throw new DomainException("La versión del esquema debe ser mayor que cero.");
        }

        if (camposRequeridos.Count == 0)
        {
            throw new DomainException("El esquema debe definir al menos un campo de medida requerido.");
        }

        TipoPrendaId = tipoPrendaId;
        Version = version;
        Unidad = string.IsNullOrWhiteSpace(unidad) ? "cm" : unidad.Trim().ToLowerInvariant();
        CamposRequeridos = camposRequeridos
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Select(c => c.Trim().ToLowerInvariant())
            .Distinct()
            .ToList();

        if (CamposRequeridos.Count == 0)
        {
            throw new DomainException("El esquema debe contener campos de medida válidos.");
        }

        RegistrarCreacion(usuarioId);
    }

    public void Desactivar(Guid? usuarioId = null)
    {
        Activo = false;
        RegistrarActualizacion(usuarioId);
    }

    public void ValidarMedidas(IReadOnlyDictionary<string, decimal> medidas)
    {
        var faltantes = CamposRequeridos
            .Where(campo => !medidas.TryGetValue(campo, out var valor) || valor <= 0)
            .ToList();

        if (faltantes.Count > 0)
        {
            throw new DomainException(
                $"Faltan o son inválidas las medidas requeridas: {string.Join(", ", faltantes)}.");
        }
    }
}
