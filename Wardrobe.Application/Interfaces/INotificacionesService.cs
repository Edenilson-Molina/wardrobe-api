using Wardrobe.Application.Dtos.Notificaciones;

namespace Wardrobe.Application.Interfaces;

public interface INotificacionesService
{
    Task<IReadOnlyList<PlantillaMensajeResponse>> ListPlantillasAsync(
        CancellationToken cancellationToken = default);

    Task<NotificacionesPedidoResponse> GetParaPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<EventoNotificacionResponse> RegistrarEventoAsync(
        Guid pedidoId,
        RegistrarNotificacionRequest request,
        string? registradoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
