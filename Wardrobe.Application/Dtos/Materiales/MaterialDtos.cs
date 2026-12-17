namespace Wardrobe.Application.Dtos.Materiales;

public record CompraMaterialDetalleRequest(
    string NombreMaterial,
    string Unidad,
    decimal Cantidad,
    decimal CostoUnitarioReal
);

public record RegistrarCompraMaterialRequest(
    string Proveedor,
    DateTimeOffset? FechaCompra,
    string? NumeroComprobante,
    string? Observaciones,
    IReadOnlyList<CompraMaterialDetalleRequest> Detalles
);

public record CompraMaterialDetalleResponse(
    Guid Id,
    string NombreMaterial,
    string Unidad,
    decimal Cantidad,
    decimal CostoUnitarioReal,
    decimal SubtotalReal,
    decimal CantidadAsignada,
    decimal CantidadDisponible
);

public record CompraMaterialResponse(
    Guid Id,
    string Proveedor,
    string? NumeroComprobante,
    DateTimeOffset FechaCompra,
    decimal TotalReal,
    string? Observaciones,
    DateTimeOffset FechaCreacion,
    IReadOnlyList<CompraMaterialDetalleResponse> Detalles
);

public record AsignarMaterialPrendaRequest(
    Guid CompraMaterialDetalleId,
    Guid PedidoPrendaId,
    decimal CantidadAsignada,
    decimal CargoCliente,
    string? Notas
);

public record AsignacionMaterialResponse(
    Guid Id,
    Guid CompraMaterialDetalleId,
    string NombreMaterial,
    string Unidad,
    string Proveedor,
    Guid PedidoPrendaId,
    string NombrePrendaSnapshot,
    string NombreDestinatarioSnapshot,
    decimal CantidadAsignada,
    decimal CostoRealAsignado,
    decimal CargoCliente,
    string? Notas,
    DateTimeOffset FechaCreacion
);
