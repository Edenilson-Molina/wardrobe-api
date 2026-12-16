using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;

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
}
