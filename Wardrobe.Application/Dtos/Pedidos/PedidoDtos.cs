using System.Text.Json;
using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Dtos.Pedidos;

public record PedidoResumenResponse(
    Guid Id,
    string Correlativo,
    Guid? CotizacionId,
    Guid ClienteId,
    string ClienteNombre,
    EstadoPedido Estado,
    DateTimeOffset FechaPrometida,
    DateTimeOffset? FechaEstimada,
    decimal AnticipoAcordado,
    decimal TotalAcordado,
    int CantidadPrendas,
    DateTimeOffset FechaCreacion,
    decimal TotalPagado = 0m,
    decimal SaldoPendiente = 0m,
    bool ClienteAutorizadoSinAnticipo = false,
    bool PuedeIniciarProduccion = false,
    bool PuedeEntregarse = false,
    DateTimeOffset? FechaEntregaReal = null,
    string? EntregadoPorNombre = null,
    string? RecibidoPorNombre = null,
    string? NotasEntrega = null,
    string? ClienteTelefono = null
);

public record PedidoPrendaResponse(
    Guid Id,
    Guid DestinatarioId,
    string NombreDestinatarioSnapshot,
    Guid TipoPrendaId,
    string NombreTipoPrendaSnapshot,
    EstadoPrendaPedido Estado,
    ComplejidadDiseno Complejidad,
    bool TelaPorCliente,
    decimal PrecioManoObraAcordado,
    decimal CargoMaterialesAcordado,
    decimal PrecioTotalAcordado,
    Dictionary<string, JsonElement>? MedidasSnapshot,
    string? Notas
);

public record PedidoObservacionResponse(
    Guid Id,
    string Contenido,
    string? AutorNombre,
    DateTimeOffset FechaCreacion
);

public record AgregarObservacionPedidoRequest(string Contenido);

public record RegistrarEntregaRequest(
    string? RecibidoPorNombre = null,
    string? NotasEntrega = null);

public record PedidoDetalleResponse(
    Guid Id,
    string Correlativo,
    Guid? CotizacionId,
    Guid ClienteId,
    string ClienteNombre,
    EstadoPedido Estado,
    DateTimeOffset FechaPrometida,
    DateTimeOffset? FechaEstimada,
    decimal AnticipoAcordado,
    decimal TotalAcordado,
    string? Observaciones,
    DateTimeOffset FechaCreacion,
    IReadOnlyList<PedidoPrendaResponse> Prendas,
    IReadOnlyList<PedidoObservacionResponse> NotasSeguimiento,
    decimal TotalPagado = 0m,
    decimal SaldoPendiente = 0m,
    bool ClienteAutorizadoSinAnticipo = false,
    bool PuedeIniciarProduccion = false,
    bool PuedeEntregarse = false,
    DateTimeOffset? FechaEntregaReal = null,
    string? EntregadoPorNombre = null,
    string? RecibidoPorNombre = null,
    string? NotasEntrega = null,
    string? ClienteTelefono = null
);
