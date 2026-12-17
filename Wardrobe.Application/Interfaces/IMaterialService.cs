using Wardrobe.Application.Dtos.Materiales;

namespace Wardrobe.Application.Interfaces;

public interface IMaterialService
{
    Task<IReadOnlyList<CompraMaterialResponse>> ListComprasAsync(
        string? query,
        CancellationToken cancellationToken = default);

    Task<CompraMaterialResponse> GetCompraByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<CompraMaterialResponse> RegistrarCompraAsync(
        RegistrarCompraMaterialRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AsignacionMaterialResponse>> ListAsignacionesByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<AsignacionMaterialResponse> AsignarAPrendaAsync(
        Guid pedidoId,
        AsignarMaterialPrendaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
