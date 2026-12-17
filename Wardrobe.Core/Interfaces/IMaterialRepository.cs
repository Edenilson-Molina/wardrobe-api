using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface IMaterialRepository
{
    Task<CompraMaterial?> GetCompraByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CompraMaterial>> ListComprasAsync(string? query = null, CancellationToken cancellationToken = default);
    Task<CompraMaterialDetalle?> GetDetalleByIdAsync(Guid detalleId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<AsignacionMaterial>> ListAsignacionesByPedidoIdAsync(Guid pedidoId, CancellationToken cancellationToken = default);
    Task AddCompraAsync(CompraMaterial compra, CancellationToken cancellationToken = default);
    Task AddAsignacionAsync(AsignacionMaterial asignacion, CancellationToken cancellationToken = default);
}
