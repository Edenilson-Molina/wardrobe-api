namespace Wardrobe.Application.Dtos.Notificaciones;

public sealed record PlantillaMensajeResponse(
    Guid Id,
    string Codigo,
    string Titulo,
    string Cuerpo);

public sealed record MensajeSugeridoPedidoResponse(
    string CodigoPlantilla,
    string Titulo,
    string MensajeRenderizado);

public sealed record EventoNotificacionResponse(
    Guid Id,
    Guid PedidoId,
    string CodigoPlantilla,
    string Canal,
    string ContenidoGenerado,
    string? RegistradoPorNombre,
    DateTimeOffset FechaCreacion);

public sealed record NotificacionesPedidoResponse(
    Guid PedidoId,
    string Correlativo,
    string ClienteNombre,
    string? ClienteTelefono,
    IReadOnlyList<MensajeSugeridoPedidoResponse> Sugeridos,
    IReadOnlyList<EventoNotificacionResponse> Historial);

public sealed record RegistrarNotificacionRequest(
    string CodigoPlantilla,
    string ContenidoGenerado,
    string Canal = "WhatsApp");
