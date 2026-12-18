using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface ITareaProduccionRepository
{
    Task<TareaProduccion?> GetByIdWithSesionesAsync(Guid tareaId, CancellationToken cancellationToken = default);
    Task<SesionTrabajo?> GetSesionByIdAsync(Guid sesionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TareaProduccion>> ListByPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TareaProduccion>> ListByPrendaIdAsync(Guid prendaId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TareaProduccion>> ListParaTableroAsync(CancellationToken cancellationToken = default);
    Task AddAsync(TareaProduccion tarea, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<TareaProduccion> tareas, CancellationToken cancellationToken = default);
    Task AddSesionAsync(SesionTrabajo sesion, CancellationToken cancellationToken = default);
}
