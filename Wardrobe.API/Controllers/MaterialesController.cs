using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Materiales;
using Wardrobe.Application.Interfaces;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
public class MaterialesController : ControllerBase
{
    private readonly IMaterialService _materialService;

    public MaterialesController(IMaterialService materialService)
    {
        _materialService = materialService;
    }

    [HttpGet("api/materiales/compras")]
    public async Task<ActionResult<IReadOnlyList<CompraMaterialResponse>>> ListCompras(
        [FromQuery(Name = "q")] string? query,
        CancellationToken cancellationToken)
    {
        var items = await _materialService.ListComprasAsync(query, cancellationToken);
        return Ok(items);
    }

    [HttpGet("api/materiales/compras/{id:guid}")]
    public async Task<ActionResult<CompraMaterialResponse>> GetCompraById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var item = await _materialService.GetCompraByIdAsync(id, cancellationToken);
        return Ok(item);
    }

    [HttpPost("api/materiales/compras")]
    public async Task<ActionResult<CompraMaterialResponse>> RegistrarCompra(
        [FromBody] RegistrarCompraMaterialRequest request,
        [FromServices] IValidator<RegistrarCompraMaterialRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var usuarioId = GetCurrentUserId();

        var compra = await _materialService.RegistrarCompraAsync(
            request,
            usuarioId,
            cancellationToken);

        return CreatedAtAction(nameof(GetCompraById), new { id = compra.Id }, compra);
    }

    [HttpGet("api/pedidos/{pedidoId:guid}/materiales")]
    public async Task<ActionResult<IReadOnlyList<AsignacionMaterialResponse>>> ListAsignacionesByPedido(
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        var items = await _materialService.ListAsignacionesByPedidoAsync(pedidoId, cancellationToken);
        return Ok(items);
    }

    [HttpPost("api/pedidos/{pedidoId:guid}/materiales/asignaciones")]
    public async Task<ActionResult<AsignacionMaterialResponse>> AsignarAPrenda(
        Guid pedidoId,
        [FromBody] AsignarMaterialPrendaRequest request,
        [FromServices] IValidator<AsignarMaterialPrendaRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var usuarioId = GetCurrentUserId();

        var asignacion = await _materialService.AsignarAPrendaAsync(
            pedidoId,
            request,
            usuarioId,
            cancellationToken);

        return CreatedAtAction(nameof(ListAsignacionesByPedido), new { pedidoId }, asignacion);
    }

    private Guid? GetCurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var parsed) ? parsed : null;
    }
}
