using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface INotificacionRepository
{
    Task<IReadOnlyList<PlantillaMensaje>> ListPlantillasActivasAsync(CancellationToken cancellationToken = default);
    Task<PlantillaMensaje?> GetPlantillaByCodigoAsync(string codigo, CancellationToken cancellationToken = default);
    Task AddRangePlantillasAsync(IEnumerable<PlantillaMensaje> plantillas, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<EventoNotificacion>> ListEventosByPedidoAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task AddEventoAsync(EventoNotificacion evento, CancellationToken cancellationToken = default);
}
