using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Core.Interfaces;

public interface ICotizacionRepository
{
    Task<Cotizacion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Cotizacion?> GetByIdWithDetallesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Cotizacion>> ListAsync(
        EstadoCotizacion? estado = null,
        string? query = null,
        CancellationToken cancellationToken = default);
    Task<string> GenerateNextCorrelativoAsync(int year, CancellationToken cancellationToken = default);
    Task AddAsync(Cotizacion cotizacion, CancellationToken cancellationToken = default);
}
