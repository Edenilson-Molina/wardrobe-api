using Wardrobe.Application.Dtos.Catalogo;

namespace Wardrobe.Application.Interfaces;

public interface ICatalogoService
{
    Task<IReadOnlyList<TipoPrendaResponse>> GetTiposPrendaActivosAsync(
        CancellationToken cancellationToken = default);

    Task<TipoPrendaResponse> GetTipoPrendaByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TipoPrendaResponse> ActualizarPrecioBaseAsync(
        Guid id,
        ActualizarPrecioBaseRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TipoPrendaResponse> ActualizarEsquemaAsync(
        Guid id,
        ActualizarEsquemaMedidaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
