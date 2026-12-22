using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Reportes;

public sealed record TiempoPorActividadReporteResponse(
    ActividadProduccion Actividad,
    int TareasCompletadas,
    int MinutosTotales,
    int PromedioMinutos);

public sealed record EntregaRecienteReporteResponse(
    Guid PedidoId,
    string Correlativo,
    string ClienteNombre,
    DateTimeOffset FechaPrometida,
    DateTimeOffset FechaEntregaReal,
    bool ATiempo,
    decimal TotalAcordado,
    string? RecibidoPorNombre);

public sealed record ResumenReportesResponse(
    int PedidosTotales,
    int PedidosEntregados,
    int PedidosEnProduccion,
    int PedidosTerminadosPendientesEntrega,
    int EntregasATiempo,
    int EntregasConRetraso,
    int PorcentajeCumplimiento,
    decimal TotalFacturado,
    decimal TotalCobrado,
    decimal SaldoPendienteTotal,
    int MinutosTotalesInvertidos,
    int PrendasTerminadas,
    IReadOnlyList<TiempoPorActividadReporteResponse> TiemposPorActividad,
    IReadOnlyList<EntregaRecienteReporteResponse> EntregasRecientes);
