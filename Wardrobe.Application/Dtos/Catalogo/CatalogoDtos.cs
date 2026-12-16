namespace Wardrobe.Application.Dtos.Catalogo;

public sealed record EsquemaMedidaResponse(
    Guid Id,
    int Version,
    string Unidad,
    IReadOnlyList<string> CamposRequeridos,
    bool Activo);

public sealed record TipoPrendaResponse(
    Guid Id,
    string Nombre,
    string Codigo,
    decimal PrecioBase,
    bool Activo,
    EsquemaMedidaResponse? EsquemaActivo);

public sealed record ActualizarPrecioBaseRequest(decimal PrecioBase);

public sealed record ActualizarEsquemaMedidaRequest(
    IReadOnlyList<string> CamposRequeridos,
    string Unidad = "cm");
