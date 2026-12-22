using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Produccion;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
public class ProduccionController : ControllerBase
{
    private readonly IProduccionService _produccionService;

    public ProduccionController(IProduccionService produccionService)
    {
        _produccionService = produccionService;
    }

    [HttpGet("api/produccion/tablero")]
    public async Task<ActionResult<IReadOnlyList<PrendaKanbanCardResponse>>> GetTablero(
        CancellationToken cancellationToken)
    {
        var tarjetas = await _produccionService.GetTableroKanbanAsync(cancellationToken);
        return Ok(tarjetas);
    }

    [HttpGet("api/pedidos/{pedidoId:guid}/tareas")]
    public async Task<ActionResult<IReadOnlyList<TareaProduccionResponse>>> ListByPedido(
        Guid pedidoId,
        CancellationToken cancellationToken)
    {
        var tareas = await _produccionService.ListTareasByPedidoAsync(pedidoId, cancellationToken);
        return Ok(tareas);
    }

    [HttpPost("api/produccion/tareas/{tareaId:guid}/sesiones/iniciar")]
    public async Task<ActionResult<TareaProduccionResponse>> IniciarSesion(
        Guid tareaId,
        CancellationToken cancellationToken)
    {
        var (usuarioId, usuarioNombre) = GetCurrentUser();
        var tarea = await _produccionService.IniciarSesionAsync(
            tareaId,
            usuarioNombre,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPost("api/produccion/sesiones/{sesionId:guid}/finalizar")]
    public async Task<ActionResult<TareaProduccionResponse>> FinalizarSesion(
        Guid sesionId,
        CancellationToken cancellationToken)
    {
        var (usuarioId, _) = GetCurrentUser();
        var tarea = await _produccionService.FinalizarSesionAsync(
            sesionId,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPut("api/produccion/sesiones/{sesionId:guid}/corregir")]
    [TienePermiso(PermisosSistema.TiemposCorregir)]
    public async Task<ActionResult<TareaProduccionResponse>> CorregirSesion(
        Guid sesionId,
        [FromBody] CorregirSesionRequest request,
        [FromServices] IValidator<CorregirSesionRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var (usuarioId, usuarioNombre) = GetCurrentUser();
        var tarea = await _produccionService.CorregirSesionAsync(
            sesionId,
            request,
            usuarioNombre,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPost("api/produccion/tareas/{tareaId:guid}/completar")]
    public async Task<ActionResult<TareaProduccionResponse>> CompletarTarea(
        Guid tareaId,
        CancellationToken cancellationToken)
    {
        var (usuarioId, _) = GetCurrentUser();
        var tarea = await _produccionService.CompletarTareaAsync(
            tareaId,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPost("api/produccion/tareas/{tareaId:guid}/omitir")]
    [TienePermiso(PermisosSistema.ActividadesOmitir)]
    public async Task<ActionResult<TareaProduccionResponse>> OmitirTarea(
        Guid tareaId,
        [FromBody] OmitirTareaRequest request,
        [FromServices] IValidator<OmitirTareaRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var (usuarioId, usuarioNombre) = GetCurrentUser();
        var tarea = await _produccionService.OmitirTareaAsync(
            tareaId,
            request,
            usuarioNombre,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPost("api/produccion/tareas/{tareaId:guid}/retroceder")]
    public async Task<ActionResult<TareaProduccionResponse>> RetrocederTarea(
        Guid tareaId,
        CancellationToken cancellationToken)
    {
        var (usuarioId, _) = GetCurrentUser();
        var tarea = await _produccionService.RetrocederTareaAsync(
            tareaId,
            usuarioId,
            cancellationToken);
        return Ok(tarea);
    }

    [HttpPost("api/produccion/prendas/{prendaId:guid}/ciclo-ajustes")]
    public async Task<ActionResult<IReadOnlyList<TareaProduccionResponse>>> AbrirCicloAjustes(
        Guid prendaId,
        CancellationToken cancellationToken)
    {
        var (usuarioId, _) = GetCurrentUser();
        var tareas = await _produccionService.AbrirNuevoCicloAjustesAsync(
            prendaId,
            usuarioId,
            cancellationToken);
        return Ok(tareas);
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
