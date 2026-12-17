using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class MaterialRepository : IMaterialRepository
{
    private readonly WardrobeDbContext _dbContext;

    public MaterialRepository(WardrobeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CompraMaterial?> GetCompraByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.ComprasMaterial
            .Include(c => c.Detalles)
            .ThenInclude(d => d.Asignaciones)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<CompraMaterial>> ListComprasAsync(
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        var q = _dbContext.ComprasMaterial
            .AsNoTracking()
            .Include(c => c.Detalles)
            .ThenInclude(d => d.Asignaciones)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = $"%{query.Trim()}%";
            q = q.Where(c =>
                EF.Functions.ILike(c.Proveedor, term) ||
                (c.NumeroComprobante != null && EF.Functions.ILike(c.NumeroComprobante, term)) ||
                c.Detalles.Any(d => EF.Functions.ILike(d.NombreMaterial, term)));
        }

        return await q
            .OrderByDescending(c => c.FechaCompra)
            .ThenByDescending(c => c.FechaCreacion)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task<CompraMaterialDetalle?> GetDetalleByIdAsync(
        Guid detalleId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.CompraMaterialDetalles
            .Include(d => d.CompraMaterial)
            .Include(d => d.Asignaciones)
            .FirstOrDefaultAsync(d => d.Id == detalleId, cancellationToken);
    }

    public async Task<IReadOnlyList<AsignacionMaterial>> ListAsignacionesByPedidoIdAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.AsignacionesMaterial
            .AsNoTracking()
            .Include(a => a.CompraMaterialDetalle)
            .ThenInclude(d => d.CompraMaterial)
            .Include(a => a.PedidoPrenda)
            .Where(a => a.PedidoPrenda.PedidoId == pedidoId)
            .OrderByDescending(a => a.FechaCreacion)
            .ToListAsync(cancellationToken);
    }

    public async Task AddCompraAsync(CompraMaterial compra, CancellationToken cancellationToken = default)
    {
        await _dbContext.ComprasMaterial.AddAsync(compra, cancellationToken);
    }

    public async Task AddAsignacionAsync(AsignacionMaterial asignacion, CancellationToken cancellationToken = default)
    {
        await _dbContext.AsignacionesMaterial.AddAsync(asignacion, cancellationToken);
    }
}
