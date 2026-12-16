using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;

    public PedidoService(IPedidoRepository pedidoRepository)
    {
        _pedidoRepository = pedidoRepository;
    }

    public async Task<IReadOnlyList<PedidoResumenResponse>> ListAsync(
        EstadoPedido? estado,
        string? query,
        CancellationToken cancellationToken = default)
    {
        var pedidos = await _pedidoRepository.ListAsync(estado, query, cancellationToken);
        return pedidos.Select(p => new PedidoResumenResponse(
            p.Id,
            p.Correlativo,
            p.CotizacionId,
            p.ClienteId,
            p.Cliente.Nombre,
            p.Estado,
            p.FechaPrometida,
            p.FechaEstimada,
            p.AnticipoAcordado,
            p.TotalAcordado,
            p.Prendas.Count,
            p.FechaCreacion
        )).ToList();
    }

    public async Task<PedidoDetalleResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        return CotizacionService.MapPedidoDetalle(pedido);
    }
}
