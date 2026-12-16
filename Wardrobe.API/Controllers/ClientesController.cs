using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Clientes;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/clientes")]
public class ClientesController : ControllerBase
{
    private readonly IClienteService _clienteService;

    public ClientesController(IClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClienteResumenResponse>>> Search(
        [FromQuery(Name = "q")] string? query,
        CancellationToken cancellationToken)
    {
        var clientes = await _clienteService.SearchAsync(query, cancellationToken);
        return Ok(clientes);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ClienteDetalleResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteService.GetByIdAsync(id, cancellationToken);
        return Ok(cliente);
    }

    [HttpPost]
    public async Task<ActionResult<ClienteDetalleResponse>> Create(
        [FromBody] CrearClienteRequest request,
        [FromServices] IValidator<CrearClienteRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var cliente = await _clienteService.CreateAsync(request, ObtenerUsuarioId(), cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ClienteDetalleResponse>> Update(
        Guid id,
        [FromBody] ActualizarClienteRequest request,
        [FromServices] IValidator<ActualizarClienteRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var cliente = await _clienteService.UpdateAsync(id, request, ObtenerUsuarioId(), cancellationToken);
        return Ok(cliente);
    }

    [HttpPatch("{id:guid}/excepcion-anticipo")]
    [TienePermiso(PermisosSistema.AnticiposExonerar)]
    public async Task<ActionResult<ClienteDetalleResponse>> AutorizarSinAnticipo(
        Guid id,
        [FromBody] AutorizarSinAnticipoRequest request,
        CancellationToken cancellationToken)
    {
        var cliente = await _clienteService.SetAutorizacionSinAnticipoAsync(
            id,
            request.Autorizado,
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(cliente);
    }

    [HttpPost("{id:guid}/destinatarios")]
    public async Task<ActionResult<DestinatarioDetalleResponse>> AddDestinatario(
        Guid id,
        [FromBody] CrearDestinatarioRequest request,
        [FromServices] IValidator<CrearDestinatarioRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var destinatario = await _clienteService.AddDestinatarioAsync(
            id,
            request,
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(destinatario);
    }

    [HttpPost("{id:guid}/destinatarios/{destinatarioId:guid}/medidas")]
    public async Task<ActionResult<MedidaDestinatarioResponse>> RegistrarMedida(
        Guid id,
        Guid destinatarioId,
        [FromBody] RegistrarMedidaRequest request,
        [FromServices] IValidator<RegistrarMedidaRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);

        var medida = await _clienteService.RegistrarMedidaAsync(
            id,
            destinatarioId,
            request,
            ObtenerUsuarioId(),
            cancellationToken);

        return Ok(medida);
    }

    private Guid? ObtenerUsuarioId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(sub, out var userId) ? userId : null;
    }
}
