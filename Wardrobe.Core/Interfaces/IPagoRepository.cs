using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface IPagoRepository
{
    Task<Pago?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pago>> ListByPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task AddAsync(Pago pago, CancellationToken cancellationToken = default);
}
