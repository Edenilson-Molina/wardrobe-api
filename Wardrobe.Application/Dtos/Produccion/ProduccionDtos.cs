using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Produccion;

public record SesionTrabajoResponse(
    Guid Id,
    Guid TareaProduccionId,
    DateTimeOffset Inicio,
    DateTimeOffset? Fin,
    int? MinutosEfectivos,
    OrigenRegistroTiempo Origen,
    string? RegistradoPorNombre,
    string? MotivoCorreccion,
    string? CorregidoPorNombre,
    DateTimeOffset? FechaCorreccion
);

public record TareaProduccionResponse(
    Guid Id,
    Guid PedidoPrendaId,
    ActividadProduccion Actividad,
    int Ciclo,
    int Orden,
    EstadoTareaProduccion Estado,
    Guid? TareaPredecesoraId,
    int MinutosEfectivosTotales,
    bool TieneSesionActiva,
    SesionTrabajoResponse? SesionActiva,
    string? MotivoOmision,
    string? OmitidaPorNombre,
    DateTimeOffset? FechaOmision,
    DateTimeOffset? FechaCompletado,
    IReadOnlyList<SesionTrabajoResponse> Sesiones
);

public record PrendaKanbanCardResponse(
    Guid PrendaId,
    Guid PedidoId,
    string Correlativo,
    string ClienteNombre,
    DateTimeOffset FechaPrometida,
    string NombrePrenda,
    string NombreDestinatario,
    ComplejidadDiseno Complejidad,
    EstadoPrendaPedido EstadoPrenda,
    string EtapaKanban,
    TareaProduccionResponse? TareaActual,
    int MinutosTotalesPrenda,
    IReadOnlyList<TareaProduccionResponse> Tareas
);

public record OmitirTareaRequest(string Motivo);

public record CorregirSesionRequest(
    DateTimeOffset NuevoInicio,
    DateTimeOffset NuevoFin,
    string Motivo
);
