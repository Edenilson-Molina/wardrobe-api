using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Notificaciones;
using Wardrobe.Application.Interfaces;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/notificaciones")]
public class NotificacionesController : ControllerBase
{
    private readonly INotificacionesService _notificacionesService;

    public NotificacionesController(INotificacionesService notificacionesService)
    {
        _notificacionesService = notificacionesService;
    }

    [HttpGet("plantillas")]
    public async Task<ActionResult<IReadOnlyList<PlantillaMensajeResponse>>> ListPlantillas(
        CancellationToken cancellationToken)
    {
        var plantillas = await _notificacionesService.ListPlantillasAsync(cancellationToken);
        return Ok(plantillas);
    }

    [HttpGet("pedidos/{pedidoId:guid}")]
    public async Task<ActionResult<NotificacionesPedidoResponse>> GetParaPedido(
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        var result = await _notificacionesService.GetParaPedidoAsync(pedidoId, cancellationToken);
        return Ok(result);
    }

    [HttpPost("pedidos/{pedidoId:guid}/registrar")]
    public async Task<ActionResult<EventoNotificacionResponse>> RegistrarEvento(
        Guid pedidoId,
        [FromBody] RegistrarNotificacionRequest request,
        CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var usuarioId = Guid.TryParse(sub, out var parsed) ? parsed : (Guid?)null;
        var nombre = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("name")
            ?? User.FindFirstValue(ClaimTypes.Email);

        var evento = await _notificacionesService.RegistrarEventoAsync(
            pedidoId,
            request,
            nombre,
            usuarioId,
            cancellationToken);
        return Ok(evento);
    }
}
