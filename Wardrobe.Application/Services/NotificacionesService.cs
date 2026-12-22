using System.Globalization;
using Wardrobe.Application.Dtos.Notificaciones;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class NotificacionesService : INotificacionesService
{
    private readonly INotificacionRepository _notificacionRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public NotificacionesService(
        INotificacionRepository notificacionRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _notificacionRepository = notificacionRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<PlantillaMensajeResponse>> ListPlantillasAsync(
        CancellationToken cancellationToken = default)
    {
        var plantillas = await _notificacionRepository.ListPlantillasActivasAsync(cancellationToken);
        return plantillas
            .Select(p => new PlantillaMensajeResponse(p.Id, p.Codigo, p.Titulo, p.Cuerpo))
            .ToList();
    }

    public async Task<NotificacionesPedidoResponse> GetParaPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var plantillas = await _notificacionRepository.ListPlantillasActivasAsync(cancellationToken);
        var historial = await _notificacionRepository.ListEventosByPedidoAsync(pedidoId, cancellationToken);

        var clienteNombre = pedido.Cliente?.Nombre ?? "Cliente";
        var saldo = pedido.CalcularSaldoPendiente()
            .ToString("C2", CultureInfo.GetCultureInfo("en-US"));

        var sugeridos = plantillas.Select(p =>
        {
            var texto = p.Cuerpo
                .Replace("{Cliente}", clienteNombre, StringComparison.OrdinalIgnoreCase)
                .Replace("{Correlativo}", pedido.Correlativo, StringComparison.OrdinalIgnoreCase)
                .Replace("{Saldo}", saldo, StringComparison.OrdinalIgnoreCase);

            return new MensajeSugeridoPedidoResponse(p.Codigo, p.Titulo, texto);
        }).ToList();

        var historialDto = historial.Select(h => new EventoNotificacionResponse(
            h.Id,
            h.PedidoId,
            h.CodigoPlantilla,
            h.Canal,
            h.ContenidoGenerado,
            h.RegistradoPorNombre,
            h.FechaCreacion)).ToList();

        return new NotificacionesPedidoResponse(
            pedido.Id,
            pedido.Correlativo,
            clienteNombre,
            pedido.Cliente?.Telefono,
            sugeridos,
            historialDto);
    }

    public async Task<EventoNotificacionResponse> RegistrarEventoAsync(
        Guid pedidoId,
        RegistrarNotificacionRequest request,
        string? registradoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var evento = new EventoNotificacion(
            pedido.Id,
            request.CodigoPlantilla,
            request.ContenidoGenerado,
            request.Canal,
            registradoPorNombre,
            usuarioId);

        await _notificacionRepository.AddEventoAsync(evento, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new EventoNotificacionResponse(
            evento.Id,
            evento.PedidoId,
            evento.CodigoPlantilla,
            evento.Canal,
            evento.ContenidoGenerado,
            evento.RegistradoPorNombre,
            evento.FechaCreacion);
    }
}
