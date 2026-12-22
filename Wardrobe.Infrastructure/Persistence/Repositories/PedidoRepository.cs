using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly WardrobeDbContext _dbContext;

    public PedidoRepository(WardrobeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Pedido?> GetByIdWithPrendasAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Pedidos
            .AsSplitQuery()
            .Include(p => p.Cliente)
            .Include(p => p.Prendas)
            .Include(p => p.NotasSeguimiento)
            .Include(p => p.Pagos)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Pedido>> ListAsync(
        EstadoPedido? estado = null,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        var q = _dbContext.Pedidos
            .AsNoTracking()
            .AsSplitQuery()
            .Include(p => p.Cliente)
            .Include(p => p.Prendas)
            .Include(p => p.Pagos)
            .AsQueryable();

        if (estado.HasValue)
        {
            q = q.Where(p => p.Estado == estado.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = $"%{query.Trim()}%";
            q = q.Where(p =>
                EF.Functions.ILike(p.Correlativo, term) ||
                EF.Functions.ILike(p.Cliente.Nombre, term));
        }

        return await q
            .OrderByDescending(p => p.FechaCreacion)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task<string> GenerateNextCorrelativoAsync(int year, CancellationToken cancellationToken = default)
    {
        var prefix = $"PED-{year}-";
        var ultimo = await _dbContext.Pedidos
            .AsNoTracking()
            .Where(p => p.Correlativo.StartsWith(prefix))
            .OrderByDescending(p => p.Correlativo)
            .Select(p => p.Correlativo)
            .FirstOrDefaultAsync(cancellationToken);

        var nextNumber = 1;
        if (!string.IsNullOrWhiteSpace(ultimo) &&
            int.TryParse(ultimo[prefix.Length..], out var parsed))
        {
            nextNumber = parsed + 1;
        }

        return $"{prefix}{nextNumber:D4}";
    }

    public async Task AddAsync(Pedido pedido, CancellationToken cancellationToken = default)
    {
        await _dbContext.Pedidos.AddAsync(pedido, cancellationToken);
    }

    public async Task AddObservacionAsync(PedidoObservacion observacion, CancellationToken cancellationToken = default)
    {
        await _dbContext.PedidoObservaciones.AddAsync(observacion, cancellationToken);
    }
}
