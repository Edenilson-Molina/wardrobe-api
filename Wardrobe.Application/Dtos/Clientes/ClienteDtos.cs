using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Clientes;

public sealed record CrearClienteRequest(
    string Nombre,
    string? Telefono,
    string? Email,
    string? Notas,
    GeneroPrenda? Genero = null);

public sealed record ActualizarClienteRequest(
    string Nombre,
    string? Telefono,
    string? Email,
    string? Notas,
    GeneroPrenda? Genero = null);

public sealed record AutorizarSinAnticipoRequest(bool Autorizado);

public sealed record CrearDestinatarioRequest(
    string Nombre,
    string? Relacion,
    string? Notas,
    GeneroPrenda? Genero = null);

public sealed record RegistrarMedidaRequest(
    Guid TipoPrendaId,
    Dictionary<string, decimal> Valores,
    string LugarToma = "Taller",
    string? Notas = null);

public sealed record ClienteResumenResponse(
    Guid Id,
    string Nombre,
    string? Telefono,
    string? Email,
    bool AutorizadoSinAnticipo,
    int CantidadDestinatarios,
    GeneroPrenda? Genero = null);

public sealed record MedidaDestinatarioResponse(
    Guid Id,
    Guid TipoPrendaId,
    string TipoPrendaNombre,
    int VersionEsquema,
    string Unidad,
    Dictionary<string, decimal> Valores,
    DateTimeOffset FechaToma,
    string LugarToma,
    string? Notas);

public sealed record DestinatarioDetalleResponse(
    Guid Id,
    string Nombre,
    string? Relacion,
    string? Notas,
    IReadOnlyList<MedidaDestinatarioResponse> Medidas,
    GeneroPrenda? Genero = null);

public sealed record ClienteDetalleResponse(
    Guid Id,
    string Nombre,
    string? Telefono,
    string? Email,
    string? Notas,
    bool AutorizadoSinAnticipo,
    IReadOnlyList<DestinatarioDetalleResponse> Destinatarios,
    GeneroPrenda? Genero = null);
