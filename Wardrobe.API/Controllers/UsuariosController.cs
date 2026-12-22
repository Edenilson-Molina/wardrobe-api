using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.Application.Dtos.Usuarios;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize(Roles = RolesSistema.Administrador)]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuariosService _usuariosService;

    public UsuariosController(IUsuariosService usuariosService)
    {
        _usuariosService = usuariosService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<UsuarioResumenResponse>>> List(
        [FromQuery(Name = "q")] string? query,
        [FromQuery] bool? activo,
        CancellationToken cancellationToken)
    {
        var items = await _usuariosService.ListAsync(query, activo, cancellationToken);
        return Ok(items);
    }

    [HttpGet("roles")]
    public async Task<ActionResult<IReadOnlyList<RolResumenResponse>>> ListRoles(
        CancellationToken cancellationToken)
    {
        var roles = await _usuariosService.ListRolesAsync(cancellationToken);
        return Ok(roles);
    }

    [HttpPost]
    public async Task<ActionResult<UsuarioResumenResponse>> Create(
        [FromBody] CrearUsuarioRequest request,
        [FromServices] IValidator<CrearUsuarioRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var created = await _usuariosService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(List), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UsuarioResumenResponse>> Update(
        Guid id,
        [FromBody] ActualizarUsuarioRequest request,
        [FromServices] IValidator<ActualizarUsuarioRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var updated = await _usuariosService.UpdateAsync(id, request, ObtenerUsuarioId(), cancellationToken);
        return Ok(updated);
    }

    [HttpPatch("{id:guid}/password")]
    public async Task<IActionResult> CambiarPassword(
        Guid id,
        [FromBody] CambiarPasswordUsuarioRequest request,
        [FromServices] IValidator<CambiarPasswordUsuarioRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        await _usuariosService.CambiarPasswordAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpPatch("{id:guid}/estado")]
    public async Task<ActionResult<UsuarioResumenResponse>> CambiarEstado(
        Guid id,
        [FromBody] CambiarEstadoUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _usuariosService.CambiarEstadoAsync(id, request, ObtenerUsuarioId(), cancellationToken);
        return Ok(updated);
    }

    private Guid ObtenerUsuarioId()
    {
        var raw = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(raw, out var id) ? id : Guid.Empty;
    }
}
