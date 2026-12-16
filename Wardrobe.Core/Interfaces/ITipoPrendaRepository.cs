using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface ITipoPrendaRepository
{
    Task<IReadOnlyList<TipoPrenda>> GetAllActivosWithEsquemaAsync(
        CancellationToken cancellationToken = default);

    Task<TipoPrenda?> GetByIdWithEsquemasAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<TipoPrenda?> GetByCodigoWithEsquemasAsync(
        string codigo,
        CancellationToken cancellationToken = default);

    Task AddAsync(TipoPrenda tipoPrenda, CancellationToken cancellationToken = default);
}
