using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class CotizacionRepository : ICotizacionRepository
{
    private readonly WardrobeDbContext _dbContext;

    public CotizacionRepository(WardrobeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Cotizacion?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cotizaciones
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<Cotizacion?> GetByIdWithDetallesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cotizaciones
            .Include(c => c.Cliente)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.Destinatario)
            .Include(c => c.Detalles)
                .ThenInclude(d => d.TipoPrenda)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Cotizacion>> ListAsync(
        EstadoCotizacion? estado = null,
        string? query = null,
        CancellationToken cancellationToken = default)
    {
        var q = _dbContext.Cotizaciones
            .AsNoTracking()
            .Include(c => c.Cliente)
            .Include(c => c.Detalles)
            .AsQueryable();

        if (estado.HasValue)
        {
            q = q.Where(c => c.Estado == estado.Value);
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = $"%{query.Trim()}%";
            q = q.Where(c =>
                EF.Functions.ILike(c.Correlativo, term) ||
                EF.Functions.ILike(c.Cliente.Nombre, term));
        }

        return await q
            .OrderByDescending(c => c.FechaCreacion)
            .Take(100)
            .ToListAsync(cancellationToken);
    }

    public async Task<string> GenerateNextCorrelativoAsync(int year, CancellationToken cancellationToken = default)
    {
        var prefix = $"COT-{year}-";
        var ultimo = await _dbContext.Cotizaciones
            .AsNoTracking()
            .Where(c => c.Correlativo.StartsWith(prefix))
            .OrderByDescending(c => c.Correlativo)
            .Select(c => c.Correlativo)
            .FirstOrDefaultAsync(cancellationToken);

        var nextNumber = 1;
        if (!string.IsNullOrWhiteSpace(ultimo) &&
            int.TryParse(ultimo[prefix.Length..], out var parsed))
        {
            nextNumber = parsed + 1;
        }

        return $"{prefix}{nextNumber:D4}";
    }

    public async Task AddAsync(Cotizacion cotizacion, CancellationToken cancellationToken = default)
    {
        await _dbContext.Cotizaciones.AddAsync(cotizacion, cancellationToken);
    }
}
