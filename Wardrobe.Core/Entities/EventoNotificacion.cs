using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class EventoNotificacion : BaseEntity
{
    public Guid PedidoId { get; private set; }
    public string CodigoPlantilla { get; private set; } = string.Empty;
    public string Canal { get; private set; } = "WhatsApp";
    public string ContenidoGenerado { get; private set; } = string.Empty;
    public string? RegistradoPorNombre { get; private set; }

    private EventoNotificacion() { }

    public EventoNotificacion(
        Guid pedidoId,
        string codigoPlantilla,
        string contenidoGenerado,
        string canal = "WhatsApp",
        string? registradoPorNombre = null,
        Guid? usuarioId = null)
    {
        if (pedidoId == Guid.Empty || string.IsNullOrWhiteSpace(contenidoGenerado))
        {
            throw new DomainException("El pedido y el contenido de la notificación son obligatorios.");
        }

        PedidoId = pedidoId;
        CodigoPlantilla = codigoPlantilla.Trim().ToUpperInvariant();
        Canal = string.IsNullOrWhiteSpace(canal) ? "WhatsApp" : canal.Trim();
        ContenidoGenerado = contenidoGenerado.Trim();
        RegistradoPorNombre = string.IsNullOrWhiteSpace(registradoPorNombre) ? null : registradoPorNombre.Trim();
        RegistrarCreacion(usuarioId);
    }
}
