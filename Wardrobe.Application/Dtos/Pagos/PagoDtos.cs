using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Pagos;

public record PagoResponse(
    Guid Id,
    Guid PedidoId,
    decimal Monto,
    TipoPago Tipo,
    MetodoPago Metodo,
    EstadoPago Estado,
    DateTimeOffset FechaPago,
    string? Referencia,
    string? Observaciones,
    string? RegistradoPorNombre,
    DateTimeOffset? FechaAnulacion,
    string? AnuladoPorNombre,
    string? MotivoAnulacion,
    DateTimeOffset FechaCreacion
);

public record ResumenPagosPedidoResponse(
    Guid PedidoId,
    decimal TotalAcordado,
    decimal AnticipoAcordado,
    decimal TotalPagado,
    decimal SaldoPendiente,
    bool ClienteAutorizadoSinAnticipo,
    bool PuedeIniciarProduccion,
    IReadOnlyList<PagoResponse> Pagos
);

public record RegistrarPagoRequest(
    decimal Monto,
    TipoPago Tipo,
    MetodoPago Metodo,
    DateTimeOffset? FechaPago,
    string? Referencia,
    string? Observaciones
);

public record AnularPagoRequest(string Motivo);
