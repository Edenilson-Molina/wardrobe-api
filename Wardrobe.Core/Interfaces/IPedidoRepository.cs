using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Core.Interfaces;

public interface IPedidoRepository
{
    Task<Pedido?> GetByIdWithPrendasAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Pedido>> ListAsync(
        EstadoPedido? estado = null,
        string? query = null,
        CancellationToken cancellationToken = default);
    Task<string> GenerateNextCorrelativoAsync(int year, CancellationToken cancellationToken = default);
    Task AddAsync(Pedido pedido, CancellationToken cancellationToken = default);
    Task AddObservacionAsync(PedidoObservacion observacion, CancellationToken cancellationToken = default);
}
