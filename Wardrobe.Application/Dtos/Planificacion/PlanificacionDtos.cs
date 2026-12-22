using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Planificacion;

public sealed record ConfiguracionCapacidadResponse(
    Guid Id,
    int CapacidadPuntosSemanal,
    int MetaPrendasSemanal,
    int PuntosBasica,
    int PuntosMedia,
    int PuntosAlta,
    int MinutosBasica,
    int MinutosMedia,
    int MinutosAlta);

public sealed record DisponibilidadEtapaResponse(
    Guid Id,
    ActividadProduccion Actividad,
    DayOfWeek DiaSemana,
    int MinutosDisponibles,
    bool Activa);

public sealed record ConfiguracionPlanificacionResponse(
    ConfiguracionCapacidadResponse Capacidad,
    IReadOnlyList<DisponibilidadEtapaResponse> Disponibilidades);

public sealed record ActualizarCapacidadRequest(
    int CapacidadPuntosSemanal,
    int MetaPrendasSemanal,
    int PuntosBasica,
    int PuntosMedia,
    int PuntosAlta,
    int MinutosBasica,
    int MinutosMedia,
    int MinutosAlta);

public sealed record DisponibilidadEtapaItemRequest(
    ActividadProduccion Actividad,
    DayOfWeek DiaSemana,
    int MinutosDisponibles,
    bool Activa);

public sealed record ActualizarDisponibilidadesRequest(
    IReadOnlyList<DisponibilidadEtapaItemRequest> Items);

public sealed record GenerarPlanSemanalRequest(
    DateOnly SemanaInicio,
    int? CapacidadPuntos = null,
    int? MetaPrendas = null,
    string? Notas = null);

public sealed record ReprogramarBloqueRequest(
    DateOnly Fecha,
    int MinutosPlanificados,
    EstadoBloquePlanificado? Estado = null,
    string? Notas = null);

public sealed record PlanPrendaResumenResponse(
    Guid Id,
    Guid PedidoPrendaId,
    Guid PedidoId,
    string Correlativo,
    string ClienteNombre,
    string NombrePrenda,
    string NombreDestinatario,
    ComplejidadDiseno Complejidad,
    DateTimeOffset FechaPrometida,
    EstadoPrendaPedido EstadoPrenda,
    int PuntosAsignados,
    int Prioridad);

public sealed record BloquePlanificadoResponse(
    Guid Id,
    Guid TareaProduccionId,
    Guid PedidoPrendaId,
    Guid PedidoId,
    string Correlativo,
    string ClienteNombre,
    string NombrePrenda,
    ActividadProduccion Actividad,
    int Ciclo,
    EstadoTareaProduccion EstadoTarea,
    DateOnly Fecha,
    int MinutosPlanificados,
    int MinutosEfectivosReales,
    EstadoBloquePlanificado Estado,
    string? Notas);

public sealed record MetricasPlanSemanalResponse(
    int PuntosPlanificados,
    int PuntosEjecutados,
    int MinutosPlanificados,
    int MinutosEfectivosReales,
    int PrendasPlanificadas,
    int PrendasTerminadas,
    int PrendasEnProceso);

public sealed record PlanProduccionResumenResponse(
    Guid Id,
    DateOnly SemanaInicio,
    DateOnly SemanaFin,
    int CapacidadPuntos,
    int MetaPrendas,
    EstadoPlanProduccion Estado,
    int CantidadPrendas,
    int CantidadBloques,
    int PuntosPlanificados,
    DateTimeOffset? FechaConfirmacion);

public sealed record PlanProduccionDetalleResponse(
    Guid Id,
    DateOnly SemanaInicio,
    DateOnly SemanaFin,
    int CapacidadPuntos,
    int MetaPrendas,
    EstadoPlanProduccion Estado,
    string? Notas,
    DateTimeOffset? FechaConfirmacion,
    MetricasPlanSemanalResponse Metricas,
    IReadOnlyList<PlanPrendaResumenResponse> Prendas,
    IReadOnlyList<BloquePlanificadoResponse> Bloques);
