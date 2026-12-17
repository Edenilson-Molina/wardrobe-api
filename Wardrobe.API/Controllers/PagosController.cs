using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Pagos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
public class PagosController : ControllerBase
{
    private readonly IPagoService _pagoService;

    public PagosController(IPagoService pagoService)
    {
        _pagoService = pagoService;
    }

    [HttpGet("api/pedidos/{pedidoId:guid}/pagos")]
    public async Task<ActionResult<ResumenPagosPedidoResponse>> ListByPedido(
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        var resumen = await _pagoService.ListByPedidoAsync(pedidoId, cancellationToken);
        return Ok(resumen);
    }

    [HttpPost("api/pedidos/{pedidoId:guid}/pagos")]
    public async Task<ActionResult<PagoResponse>> Registrar(
        Guid pedidoId,
        [FromBody] RegistrarPagoRequest request,
        [FromServices] IValidator<RegistrarPagoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var (usuarioId, usuarioNombre) = GetCurrentUser();

        var pago = await _pagoService.RegistrarAsync(
            pedidoId,
            request,
            usuarioNombre,
            usuarioId,
            cancellationToken);

        return CreatedAtAction(nameof(ListByPedido), new { pedidoId }, pago);
    }

    [HttpPost("api/pagos/{id:guid}/anular")]
    [TienePermiso(PermisosSistema.PagosAnular)]
    public async Task<ActionResult<PagoResponse>> Anular(
        Guid id,
        [FromBody] AnularPagoRequest request,
        [FromServices] IValidator<AnularPagoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var (usuarioId, usuarioNombre) = GetCurrentUser();

        var pago = await _pagoService.AnularAsync(
            id,
            request,
            usuarioNombre,
            usuarioId,
            cancellationToken);

        return Ok(pago);
    }

    private (Guid? UsuarioId, string? UsuarioNombre) GetCurrentUser()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        var usuarioId = Guid.TryParse(sub, out var parsed) ? parsed : (Guid?)null;
        var nombre = User.FindFirstValue(ClaimTypes.Name)
            ?? User.FindFirstValue("name")
            ?? User.FindFirstValue(ClaimTypes.Email);
        return (usuarioId, nombre);
    }
}
