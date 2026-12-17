using Wardrobe.Application.Dtos.Pagos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class PagoService : IPagoService
{
    private readonly IPagoRepository _pagoRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PagoService(
        IPagoRepository pagoRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _pagoRepository = pagoRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ResumenPagosPedidoResponse> ListByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var pagos = pedido.Pagos
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.FechaCreacion)
            .Select(MapPago)
            .ToList();

        var autorizadoSinAnticipo = pedido.Cliente?.AutorizadoSinAnticipo ?? false;

        return new ResumenPagosPedidoResponse(
            pedido.Id,
            pedido.TotalAcordado,
            pedido.AnticipoAcordado,
            pedido.CalcularTotalPagado(),
            pedido.CalcularSaldoPendiente(),
            autorizadoSinAnticipo,
            pedido.PuedeIniciarProduccion(autorizadoSinAnticipo),
            pagos);
    }

    public async Task<PagoResponse> RegistrarAsync(
        Guid pedidoId,
        RegistrarPagoRequest request,
        string? registradoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        if (pedido.Estado == EstadoPedido.Cancelado)
        {
            throw new DomainException("No se pueden registrar pagos en un pedido cancelado.");
        }

        var saldoPendiente = pedido.CalcularSaldoPendiente();
        if (saldoPendiente <= 0m)
        {
            throw new DomainException("El pedido ya se encuentra liquidado.");
        }

        if (request.Monto > saldoPendiente)
        {
            throw new DomainException(
                $"El monto del pago (${request.Monto:F2}) supera el saldo pendiente (${saldoPendiente:F2}).");
        }

        var pago = new Pago(
            pedido.Id,
            request.Monto,
            request.Tipo,
            request.Metodo,
            request.FechaPago,
            request.Referencia,
            request.Observaciones,
            registradoPorNombre,
            usuarioId);

        await _pagoRepository.AddAsync(pago, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapPago(pago);
    }

    public async Task<PagoResponse> AnularAsync(
        Guid pagoId,
        AnularPagoRequest request,
        string? anuladoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pago = await _pagoRepository.GetByIdAsync(pagoId, cancellationToken)
            ?? throw new NotFoundException("El pago solicitado no existe.");

        pago.Anular(request.Motivo, anuladoPorNombre, usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapPago(pago);
    }

    private static PagoResponse MapPago(Pago p) =>
        new(
            p.Id,
            p.PedidoId,
            p.Monto,
            p.Tipo,
            p.Metodo,
            p.Estado,
            p.FechaPago,
            p.Referencia,
            p.Observaciones,
            p.RegistradoPorNombre,
            p.FechaAnulacion,
            p.AnuladoPorNombre,
            p.MotivoAnulacion,
            p.FechaCreacion);
}
