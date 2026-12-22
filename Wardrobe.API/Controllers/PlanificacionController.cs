using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wardrobe.API.Security;
using Wardrobe.Application.Dtos.Planificacion;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Security;

namespace Wardrobe.API.Controllers;

[ApiController]
[Authorize]
[Route("api/planificacion")]
public class PlanificacionController : ControllerBase
{
    private readonly IPlanificacionService _planificacionService;

    public PlanificacionController(IPlanificacionService planificacionService)
    {
        _planificacionService = planificacionService;
    }

    [HttpGet("configuracion")]
    public async Task<ActionResult<ConfiguracionPlanificacionResponse>> GetConfiguracion(
        CancellationToken cancellationToken)
    {
        var config = await _planificacionService.GetConfiguracionAsync(cancellationToken);
        return Ok(config);
    }

    [HttpPut("configuracion/capacidad")]
    [TienePermiso(PermisosSistema.PlanesConfirmar)]
    public async Task<ActionResult<ConfiguracionPlanificacionResponse>> ActualizarCapacidad(
        [FromBody] ActualizarCapacidadRequest request,
        [FromServices] IValidator<ActualizarCapacidadRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var config = await _planificacionService.ActualizarCapacidadAsync(
            request,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(config);
    }

    [HttpPut("configuracion/disponibilidades")]
    [TienePermiso(PermisosSistema.PlanesConfirmar)]
    public async Task<ActionResult<ConfiguracionPlanificacionResponse>> ActualizarDisponibilidades(
        [FromBody] ActualizarDisponibilidadesRequest request,
        [FromServices] IValidator<ActualizarDisponibilidadesRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var config = await _planificacionService.ActualizarDisponibilidadesAsync(
            request,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(config);
    }

    [HttpGet("planes")]
    public async Task<ActionResult<IReadOnlyList<PlanProduccionResumenResponse>>> ListPlanes(
        CancellationToken cancellationToken)
    {
        var planes = await _planificacionService.ListPlanesAsync(cancellationToken);
        return Ok(planes);
    }

    [HttpGet("planes/{id:guid}")]
    public async Task<ActionResult<PlanProduccionDetalleResponse>> GetPlanById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var plan = await _planificacionService.GetPlanByIdAsync(id, cancellationToken);
        return Ok(plan);
    }

    [HttpPost("planes/generar-borrador")]
    public async Task<ActionResult<PlanProduccionDetalleResponse>> GenerarBorrador(
        [FromBody] GenerarPlanSemanalRequest request,
        [FromServices] IValidator<GenerarPlanSemanalRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var plan = await _planificacionService.GenerarOActualizarBorradorAsync(
            request,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(plan);
    }

    [HttpPut("planes/{planId:guid}/bloques/{bloqueId:guid}")]
    public async Task<ActionResult<PlanProduccionDetalleResponse>> ReprogramarBloque(
        Guid planId,
        Guid bloqueId,
        [FromBody] ReprogramarBloqueRequest request,
        [FromServices] IValidator<ReprogramarBloqueRequest> validator,
        CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(request, cancellationToken);
        var plan = await _planificacionService.ReprogramarBloqueAsync(
            planId,
            bloqueId,
            request,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(plan);
    }

    [HttpPost("planes/{id:guid}/confirmar")]
    [TienePermiso(PermisosSistema.PlanesConfirmar)]
    public async Task<ActionResult<PlanProduccionDetalleResponse>> ConfirmarPlan(
        Guid id,
        CancellationToken cancellationToken)
    {
        var plan = await _planificacionService.ConfirmarPlanAsync(
            id,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(plan);
    }

    [HttpPost("planes/{id:guid}/cerrar")]
    [TienePermiso(PermisosSistema.PlanesConfirmar)]
    public async Task<ActionResult<PlanProduccionDetalleResponse>> CerrarPlan(
        Guid id,
        CancellationToken cancellationToken)
    {
        var plan = await _planificacionService.CerrarPlanAsync(
            id,
            ObtenerUsuarioId(),
            cancellationToken);
        return Ok(plan);
    }

    private Guid? ObtenerUsuarioId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(sub, out var parsed) ? parsed : null;
    }
}
