using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class PagoRepository : IPagoRepository
{
    private readonly WardrobeDbContext _dbContext;

    public PagoRepository(WardrobeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Pago?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Pagos
            .Include(p => p.Pedido)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Pago>> ListByPedidoIdAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Pagos
            .AsNoTracking()
            .Where(p => p.PedidoId == pedidoId)
            .OrderByDescending(p => p.FechaPago)
            .ThenByDescending(p => p.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Pago pago, CancellationToken cancellationToken = default)
    {
        await _dbContext.Pagos.AddAsync(pago, cancellationToken);
    }
}
