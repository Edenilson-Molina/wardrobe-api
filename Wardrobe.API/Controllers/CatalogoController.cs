using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Catalogo;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/catalogo")]
public class CatalogoController : ControllerBase
{
    private readonly ICatalogoService _catalogoService;

    public CatalogoController(ICatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    [HttpGet("tipos-prenda")]
    public async Task<ActionResult<IReadOnlyList<TipoPrendaResponse>>> GetTiposPrenda(
        CancellationToken cancellationToken)
    {
        var tipos = await _catalogoService.GetTiposPrendaActivosAsync(cancellationToken);
        return Ok(tipos);
    }

    [HttpGet("tipos-prenda/{id:guid}")]
    public async Task<ActionResult<TipoPrendaResponse>> GetTipoPrendaById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var tipo = await _catalogoService.GetTipoPrendaByIdAsync(id, cancellationToken);
        return Ok(tipo);
    }

    [HttpPatch("tipos-prenda/{id:guid}/precio")]
    [TienePermiso(PermisosSistema.PreciosEditar)]
    public async Task<ActionResult<TipoPrendaResponse>> ActualizarPrecioBase(
        Guid id,
        [FromBody] ActualizarPrecioBaseRequest request,
        [FromServices] IValidator<ActualizarPrecioBaseRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var tipo = await _catalogoService.ActualizarPrecioBaseAsync(
            id,
            request,
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(tipo);
    }

    [HttpPut("tipos-prenda/{id:guid}/esquema")]
    [TienePermiso(PermisosSistema.PreciosEditar)]
    public async Task<ActionResult<TipoPrendaResponse>> ActualizarEsquema(
        Guid id,
        [FromBody] ActualizarEsquemaMedidaRequest request,
        [FromServices] IValidator<ActualizarEsquemaMedidaRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var tipo = await _catalogoService.ActualizarEsquemaAsync(
            id,
            request,
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(tipo);
    }

    private Guid? ObtenerUsuarioId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var userId) ? userId : null;
    }
}
