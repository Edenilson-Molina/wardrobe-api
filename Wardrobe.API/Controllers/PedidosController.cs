using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/pedidos")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PedidoResumenResponse>>> List(
        [FromQuery] EstadoPedido? estado,
        [FromQuery(Name = "q")] string? query,
        CancellationToken cancellationToken)
    {
        var items = await _pedidoService.ListAsync(estado, query, cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<PedidoDetalleResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var item = await _pedidoService.GetByIdAsync(id, cancellationToken);
        return Ok(item);
    }

    [HttpPost("{id:guid}/observaciones")]
    public async Task<ActionResult<PedidoObservacionResponse>> AgregarObservacion(
        Guid id,
        [FromBody] AgregarObservacionPedidoRequest request,
        [FromServices] IValidator<AgregarObservacionPedidoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var usuarioId = Guid.TryParse(sub, out var parsed) ? parsed : (Guid?)null;
        var autorNombre = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("name")
            ?? User.FindFirstValue(ClaimTypes.Email);

        var nota = await _pedidoService.AgregarObservacionAsync(
            id,
            request,
            autorNombre,
            usuarioId,
            cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id }, nota);
    }

    [HttpPost("{id:guid}/habilitar-produccion")]
    public async Task<ActionResult<PedidoDetalleResponse>> HabilitarProduccion(
        Guid id,
        CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var usuarioId = Guid.TryParse(sub, out var parsed) ? parsed : (Guid?)null;

        var pedido = await _pedidoService.HabilitarProduccionAsync(id, usuarioId, cancellationToken);
        return Ok(pedido);
    }

    [HttpPost("{id:guid}/entregar")]
    [TienePermiso(PermisosSistema.EntregasRegistrar)]
    public async Task<ActionResult<PedidoDetalleResponse>> RegistrarEntrega(
        Guid id,
        [FromBody] RegistrarEntregaRequest request,
        CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var usuarioId = Guid.TryParse(sub, out var parsed) ? parsed : (Guid?)null;
        var entregadoPorNombre = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("name")
            ?? User.FindFirstValue(ClaimTypes.Email);

        var pedido = await _pedidoService.RegistrarEntregaAsync(
            id,
            request,
            entregadoPorNombre,
            usuarioId,
            cancellationToken);
        return Ok(pedido);
    }

    [HttpGet("{id:guid}/ficha-pdf")]
    public async Task<IActionResult> DescargarFichaPdf(
        Guid id,
        CancellationToken cancellationToken)
    {
        var (content, fileName) = await _pedidoService.GenerarFichaPdfAsync(id, cancellationToken);
        return File(content, "application/pdf", fileName);
    }
}
