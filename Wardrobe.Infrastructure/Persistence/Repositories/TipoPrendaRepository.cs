using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class TipoPrendaRepository : ITipoPrendaRepository
{
    private readonly WardrobeDbContext _context;

    public TipoPrendaRepository(WardrobeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<TipoPrenda>> GetAllActivosWithEsquemaAsync(
        CancellationToken cancellationToken = default)
        => await _context.TiposPrenda
            .AsNoTracking()
            .Include(t => t.Esquemas.Where(e => e.Activo))
            .Where(t => t.Activo)
            .OrderBy(t => t.Nombre)
            .ToListAsync(cancellationToken);

    public Task<TipoPrenda?> GetByIdWithEsquemasAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        => _context.TiposPrenda
            .Include(t => t.Esquemas)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<TipoPrenda?> GetByCodigoWithEsquemasAsync(
        string codigo,
        CancellationToken cancellationToken = default)
    {
        var normalized = codigo.Trim().ToUpperInvariant();
        return _context.TiposPrenda
            .Include(t => t.Esquemas)
            .FirstOrDefaultAsync(t => t.Codigo == normalized, cancellationToken);
    }

    public async Task AddAsync(TipoPrenda tipoPrenda, CancellationToken cancellationToken = default)
        => await _context.TiposPrenda.AddAsync(tipoPrenda, cancellationToken);
}
