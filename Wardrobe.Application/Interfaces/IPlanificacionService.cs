using Wardrobe.Application.Dtos.Planificacion;

namespace Wardrobe.Application.Interfaces;

public interface IPlanificacionService
{
    Task<ConfiguracionPlanificacionResponse> GetConfiguracionAsync(
        CancellationToken cancellationToken = default);

    Task<ConfiguracionPlanificacionResponse> ActualizarCapacidadAsync(
        ActualizarCapacidadRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<ConfiguracionPlanificacionResponse> ActualizarDisponibilidadesAsync(
        ActualizarDisponibilidadesRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlanProduccionResumenResponse>> ListPlanesAsync(
        CancellationToken cancellationToken = default);

    Task<PlanProduccionDetalleResponse> GetPlanByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<PlanProduccionDetalleResponse> GenerarOActualizarBorradorAsync(
        GenerarPlanSemanalRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PlanProduccionDetalleResponse> ReprogramarBloqueAsync(
        Guid planId,
        Guid bloqueId,
        ReprogramarBloqueRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PlanProduccionDetalleResponse> ConfirmarPlanAsync(
        Guid planId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PlanProduccionDetalleResponse> CerrarPlanAsync(
        Guid planId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
