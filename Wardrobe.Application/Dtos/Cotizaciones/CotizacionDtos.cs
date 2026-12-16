using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Cotizaciones;

public record CrearCotizacionDetalleRequest(
    Guid DestinatarioId,
    Guid TipoPrendaId,
    int Cantidad,
    TipoAjustePrecio TipoAjuste,
    decimal ValorAjuste,
    ComplejidadDiseno Complejidad,
    bool TelaPorCliente,
    decimal CostoMaterialesReal,
    string? Notas
);

public record CrearCotizacionRequest(
    Guid ClienteId,
    decimal MargenMaterialesPorcentaje,
    DateTimeOffset? FechaVencimiento,
    string? Observaciones,
    IReadOnlyList<CrearCotizacionDetalleRequest> Detalles
);

public record CambiarEstadoCotizacionRequest(
    EstadoCotizacion Estado
);

public record ConvertirCotizacionAPedidoRequest(
    DateTimeOffset FechaPrometida,
    DateTimeOffset? FechaEstimada,
    decimal AnticipoAcordado,
    string? Observaciones
);

public record CotizacionResumenResponse(
    Guid Id,
    string Correlativo,
    Guid ClienteId,
    string ClienteNombre,
    EstadoCotizacion Estado,
    decimal TotalManoObra,
    decimal TotalMaterialesCliente,
    decimal TotalCotizado,
    int CantidadLineas,
    Guid? PedidoConvertidoId,
    DateTimeOffset FechaCreacion,
    DateTimeOffset? FechaVencimiento
);

public record CotizacionDetalleItemResponse(
    Guid Id,
    Guid DestinatarioId,
    string DestinatarioNombre,
    Guid TipoPrendaId,
    string TipoPrendaNombre,
    int Cantidad,
    decimal PrecioBaseUnitario,
    TipoAjustePrecio TipoAjuste,
    decimal ValorAjuste,
    decimal PrecioUnitarioManoObra,
    ComplejidadDiseno Complejidad,
    bool TelaPorCliente,
    decimal CostoMaterialesReal,
    decimal CargoMaterialesCliente,
    decimal Subtotal,
    string? Notas
);

public record CotizacionCompletaResponse(
    Guid Id,
    string Correlativo,
    Guid ClienteId,
    string ClienteNombre,
    bool ClienteAutorizadoSinAnticipo,
    EstadoCotizacion Estado,
    decimal MargenMaterialesPorcentaje,
    decimal TotalManoObra,
    decimal TotalMaterialesCliente,
    decimal TotalCotizado,
    DateTimeOffset? FechaVencimiento,
    string? Observaciones,
    Guid? PedidoConvertidoId,
    DateTimeOffset FechaCreacion,
    IReadOnlyList<CotizacionDetalleItemResponse> Detalles
);
