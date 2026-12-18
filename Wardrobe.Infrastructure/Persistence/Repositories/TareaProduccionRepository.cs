using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class TareaProduccionRepository : ITareaProduccionRepository
{
    private readonly WardrobeDbContext _dbContext;

    public TareaProduccionRepository(WardrobeDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<TareaProduccion?> GetByIdWithSesionesAsync(
        Guid tareaId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TareasProduccion
            .Include(t => t.Sesiones)
            .Include(t => t.PedidoPrenda)
            .ThenInclude(pp => pp.Tareas)
            .FirstOrDefaultAsync(t => t.Id == tareaId, cancellationToken);
    }

    public async Task<SesionTrabajo?> GetSesionByIdAsync(
        Guid sesionId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.SesionesTrabajo
            .Include(s => s.TareaProduccion)
            .ThenInclude(t => t.PedidoPrenda)
            .FirstOrDefaultAsync(s => s.Id == sesionId, cancellationToken);
    }

    public async Task<IReadOnlyList<TareaProduccion>> ListByPedidoIdAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TareasProduccion
            .AsNoTracking()
            .Include(t => t.Sesiones)
            .Include(t => t.PedidoPrenda)
            .Where(t => t.PedidoPrenda.PedidoId == pedidoId)
            .OrderBy(t => t.PedidoPrendaId)
            .ThenBy(t => t.Orden)
            .ThenBy(t => t.Ciclo)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TareaProduccion>> ListByPrendaIdAsync(
        Guid prendaId,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TareasProduccion
            .Include(t => t.Sesiones)
            .Where(t => t.PedidoPrendaId == prendaId)
            .OrderBy(t => t.Orden)
            .ThenBy(t => t.Ciclo)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<TareaProduccion>> ListParaTableroAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.TareasProduccion
            .AsNoTracking()
            .Include(t => t.Sesiones)
            .Include(t => t.PedidoPrenda)
            .OrderBy(t => t.PedidoPrendaId)
            .ThenBy(t => t.Orden)
            .ThenBy(t => t.Ciclo)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TareaProduccion tarea, CancellationToken cancellationToken = default)
    {
        await _dbContext.TareasProduccion.AddAsync(tarea, cancellationToken);
    }

    public async Task AddRangeAsync(
        IEnumerable<TareaProduccion> tareas,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.TareasProduccion.AddRangeAsync(tareas, cancellationToken);
    }

    public async Task AddSesionAsync(
        SesionTrabajo sesion,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.SesionesTrabajo.AddAsync(sesion, cancellationToken);
    }
}
