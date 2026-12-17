using Wardrobe.Application.Dtos.Pagos;

namespace Wardrobe.Application.Interfaces;

public interface IPagoService
{
    Task<ResumenPagosPedidoResponse> ListByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<PagoResponse> RegistrarAsync(
        Guid pedidoId,
        RegistrarPagoRequest request,
        string? registradoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PagoResponse> AnularAsync(
        Guid pagoId,
        AnularPagoRequest request,
        string? anuladoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
