using Wardrobe.Application.Dtos.Cotizaciones;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Core.Enums;

namespace Wardrobe.Application.Interfaces;

public interface ICotizacionService
{
    Task<IReadOnlyList<CotizacionResumenResponse>> ListAsync(
        EstadoCotizacion? estado,
        string? query,
        CancellationToken cancellationToken = default);

    Task<CotizacionCompletaResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CotizacionCompletaResponse> CreateAsync(
        CrearCotizacionRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<CotizacionCompletaResponse> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoCotizacionRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<PedidoDetalleResponse> ConvertirAPedidoAsync(
        Guid id,
        ConvertirCotizacionAPedidoRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
