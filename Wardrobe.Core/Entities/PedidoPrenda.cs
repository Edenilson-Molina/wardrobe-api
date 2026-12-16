using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class PedidoPrenda : BaseEntity
{
    public Guid PedidoId { get; private set; }
    public Guid DestinatarioId { get; private set; }
    public Destinatario Destinatario { get; private set; } = null!;
    public Guid TipoPrendaId { get; private set; }
    public string NombreTipoPrendaSnapshot { get; private set; } = string.Empty;
    public string NombreDestinatarioSnapshot { get; private set; } = string.Empty;
    public EstadoPrendaPedido Estado { get; private set; } = EstadoPrendaPedido.Pendiente;
    public ComplejidadDiseno Complejidad { get; private set; }
    public bool TelaPorCliente { get; private set; }
    public decimal PrecioManoObraAcordado { get; private set; }
    public decimal CargoMaterialesAcordado { get; private set; }
    public decimal PrecioTotalAcordado { get; private set; }
    public string? MedidasSnapshotJson { get; private set; }
    public string? Notas { get; private set; }

    private PedidoPrenda() { }

    public PedidoPrenda(
        Guid pedidoId,
        Guid destinatarioId,
        Guid tipoPrendaId,
        string nombreTipoPrendaSnapshot,
        string nombreDestinatarioSnapshot,
        ComplejidadDiseno complejidad,
        bool telaPorCliente,
        decimal precioManoObraAcordado,
        decimal cargoMaterialesAcordado,
        string? medidasSnapshotJson,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (precioManoObraAcordado < 0 || cargoMaterialesAcordado < 0)
        {
            throw new DomainException("Los montos acordados de la prenda no pueden ser negativos.");
        }

        PedidoId = pedidoId;
        DestinatarioId = destinatarioId;
        TipoPrendaId = tipoPrendaId;
        NombreTipoPrendaSnapshot = nombreTipoPrendaSnapshot.Trim();
        NombreDestinatarioSnapshot = nombreDestinatarioSnapshot.Trim();
        Complejidad = complejidad;
        TelaPorCliente = telaPorCliente;
        PrecioManoObraAcordado = decimal.Round(precioManoObraAcordado, 2, MidpointRounding.AwayFromZero);
        CargoMaterialesAcordado = decimal.Round(cargoMaterialesAcordado, 2, MidpointRounding.AwayFromZero);
        PrecioTotalAcordado = decimal.Round(
            PrecioManoObraAcordado + CargoMaterialesAcordado,
            2,
            MidpointRounding.AwayFromZero);
        MedidasSnapshotJson = string.IsNullOrWhiteSpace(medidasSnapshotJson) ? null : medidasSnapshotJson;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        Estado = EstadoPrendaPedido.Pendiente;

        RegistrarCreacion(usuarioId);
    }
}
