using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IProduccionService _produccionService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFichaPedidoPdfGenerator _fichaPdfGenerator;

    public PedidoService(
        IPedidoRepository pedidoRepository,
        IProduccionService produccionService,
        IUnitOfWork unitOfWork,
        IFichaPedidoPdfGenerator fichaPdfGenerator)
    {
        _pedidoRepository = pedidoRepository;
        _produccionService = produccionService;
        _unitOfWork = unitOfWork;
        _fichaPdfGenerator = fichaPdfGenerator;
    }

    public async Task<IReadOnlyList<PedidoResumenResponse>> ListAsync(
        EstadoPedido? estado,
        string? query,
        CancellationToken cancellationToken = default)
    {
        var pedidos = await _pedidoRepository.ListAsync(estado, query, cancellationToken);
        return pedidos.Select(p =>
        {
            var autorizadoSinAnticipo = p.Cliente?.AutorizadoSinAnticipo ?? false;
            return new PedidoResumenResponse(
                p.Id,
                p.Correlativo,
                p.CotizacionId,
                p.ClienteId,
                p.Cliente?.Nombre ?? string.Empty,
                p.Estado,
                p.FechaPrometida,
                p.FechaEstimada,
                p.AnticipoAcordado,
                p.TotalAcordado,
                p.Prendas.Count,
                p.FechaCreacion,
                p.CalcularTotalPagado(),
                p.CalcularSaldoPendiente(),
                autorizadoSinAnticipo,
                p.PuedeIniciarProduccion(autorizadoSinAnticipo)
            );
        }).ToList();
    }

    public async Task<PedidoDetalleResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        return CotizacionService.MapPedidoDetalle(pedido);
    }

    public async Task<PedidoObservacionResponse> AgregarObservacionAsync(
        Guid id,
        AgregarObservacionPedidoRequest request,
        string? autorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var nota = pedido.AgregarObservacionSeguimiento(request.Contenido, autorNombre, usuarioId);
        await _pedidoRepository.AddObservacionAsync(nota, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new PedidoObservacionResponse(
            nota.Id,
            nota.Contenido,
            nota.AutorNombre,
            nota.FechaCreacion);
    }

    public async Task<PedidoDetalleResponse> HabilitarProduccionAsync(
        Guid id,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var autorizadoSinAnticipo = pedido.Cliente?.AutorizadoSinAnticipo ?? false;
        pedido.HabilitarProduccion(autorizadoSinAnticipo, usuarioId);
        await _produccionService.GenerarTareasIdempotenteParaPedidoAsync(pedido, usuarioId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CotizacionService.MapPedidoDetalle(pedido);
    }

    public async Task<PedidoDetalleResponse> RegistrarEntregaAsync(
        Guid id,
        RegistrarEntregaRequest request,
        string? entregadoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        pedido.RegistrarEntrega(
            request.RecibidoPorNombre,
            request.NotasEntrega,
            entregadoPorNombre,
            usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return CotizacionService.MapPedidoDetalle(pedido);
    }

    public async Task<(byte[] Content, string FileName)> GenerarFichaPdfAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var pedido = await GetByIdAsync(id, cancellationToken);
        var content = _fichaPdfGenerator.GenerarFichaPedido(pedido);
        return (content, $"Ficha-{pedido.Correlativo}.pdf");
    }
}
