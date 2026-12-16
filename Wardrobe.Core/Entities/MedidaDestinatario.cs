using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class MedidaDestinatario : BaseEntity
{
    public Guid DestinatarioId { get; private set; }
    public Destinatario Destinatario { get; private set; } = null!;
    public Guid TipoPrendaId { get; private set; }
    public TipoPrenda TipoPrenda { get; private set; } = null!;
    public Guid EsquemaMedidaId { get; private set; }
    public EsquemaMedida EsquemaMedida { get; private set; } = null!;
    public int VersionEsquema { get; private set; }
    public string Unidad { get; private set; } = "cm";
    public Dictionary<string, decimal> Valores { get; private set; } = new();
    public DateTimeOffset FechaToma { get; private set; }
    public Guid? TomadoPorUsuarioId { get; private set; }
    public string LugarToma { get; private set; } = "Taller";
    public string? Notas { get; private set; }

    private MedidaDestinatario() { }

    public MedidaDestinatario(
        Guid destinatarioId,
        EsquemaMedida esquema,
        IReadOnlyDictionary<string, decimal> valores,
        string lugarToma = "Taller",
        Guid? tomadoPorUsuarioId = null,
        DateTimeOffset? fechaToma = null,
        string? notas = null)
    {
        if (destinatarioId == Guid.Empty)
        {
            throw new DomainException("Debe indicar un destinatario válido para registrar las medidas.");
        }

        esquema.ValidarMedidas(valores);

        DestinatarioId = destinatarioId;
        TipoPrendaId = esquema.TipoPrendaId;
        EsquemaMedidaId = esquema.Id;
        VersionEsquema = esquema.Version;
        Unidad = esquema.Unidad;
        Valores = valores.ToDictionary(
            kv => kv.Key.Trim().ToLowerInvariant(),
            kv => decimal.Round(kv.Value, 2, MidpointRounding.AwayFromZero));
        LugarToma = string.IsNullOrWhiteSpace(lugarToma) ? "Taller" : lugarToma.Trim();
        TomadoPorUsuarioId = tomadoPorUsuarioId;
        FechaToma = fechaToma ?? DateTimeOffset.UtcNow;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarCreacion(tomadoPorUsuarioId);
    }
}
