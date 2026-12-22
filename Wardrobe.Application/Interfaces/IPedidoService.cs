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

    Task<PedidoObservacionResponse> AgregarObservacionAsync(
        Guid id,
        AgregarObservacionPedidoRequest request,
        string? autorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PedidoDetalleResponse> HabilitarProduccionAsync(
        Guid id,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PedidoDetalleResponse> RegistrarEntregaAsync(
        Guid id,
        RegistrarEntregaRequest request,
        string? entregadoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<(byte[] Content, string FileName)> GenerarFichaPdfAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
