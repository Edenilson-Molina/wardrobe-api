using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Cotizaciones;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/cotizaciones")]
public class CotizacionesController : ControllerBase
{
    private readonly ICotizacionService _cotizacionService;

    public CotizacionesController(ICotizacionService cotizacionService)
    {
        _cotizacionService = cotizacionService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CotizacionResumenResponse>>> List(
        [FromQuery] EstadoCotizacion? estado,
        [FromQuery(Name = "q")] string? query,
        CancellationToken cancellationToken)
    {
        var items = await _cotizacionService.ListAsync(estado, query, cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CotizacionCompletaResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var item = await _cotizacionService.GetByIdAsync(id, cancellationToken);
        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<CotizacionCompletaResponse>> Create(
        [FromBody] CrearCotizacionRequest request,
        [FromServices] IValidator<CrearCotizacionRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var creada = await _cotizacionService.CreateAsync(request, ObtenerUsuarioId(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<ActionResult<CotizacionCompletaResponse>> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoCotizacionRequest request,
        [FromServices] IValidator<CambiarEstadoCotizacionRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var actualizada = await _cotizacionService.CambiarEstadoAsync(id, request, ObtenerUsuarioId(), cancellationToken);
        return Ok(actualizada);
    }

    [HttpPost("{id:guid}/convertir-pedido")]
    public async Task<ActionResult<PedidoDetalleResponse>> ConvertirAPedido(
        Guid id,
        [FromBody] ConvertirCotizacionAPedidoRequest request,
        [FromServices] IValidator<ConvertirCotizacionAPedidoRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var pedido = await _cotizacionService.ConvertirAPedidoAsync(id, request, ObtenerUsuarioId(), cancellationToken);
        return CreatedAtAction("GetById", "Pedidos", new { id = pedido.Id }, pedido);
    }

    private Guid? ObtenerUsuarioId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var id) ? id : null;
    }
}
