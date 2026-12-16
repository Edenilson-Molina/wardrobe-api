using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Interfaces;

public interface IPedidoService
{
    Task<IReadOnlyList<PedidoResumenResponse>> ListAsync(
        EstadoPedido? estado,
        string? query,
        CancellationToken cancellationToken = default);

    Task<PedidoDetalleResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
