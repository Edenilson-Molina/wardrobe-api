using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class PlanificacionRepository : IPlanificacionRepository
{
    private readonly WardrobeDbContext _context;

    public PlanificacionRepository(WardrobeDbContext context)
    {
        _context = context;
    }

    public async Task<ConfiguracionCapacidad?> GetConfiguracionCapacidadAsync(
        CancellationToken cancellationToken = default) =>
        await _context.ConfiguracionesCapacidad
            .OrderBy(c => c.FechaCreacion)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task AddConfiguracionCapacidadAsync(
        ConfiguracionCapacidad configuracion,
        CancellationToken cancellationToken = default) =>
        await _context.ConfiguracionesCapacidad.AddAsync(configuracion, cancellationToken);

    public async Task<IReadOnlyList<DisponibilidadEtapa>> ListDisponibilidadesAsync(
        CancellationToken cancellationToken = default) =>
        await _context.DisponibilidadesEtapa
            .OrderBy(d => d.Actividad)
            .ThenBy(d => d.DiaSemana)
            .ToListAsync(cancellationToken);

    public async Task AddRangeDisponibilidadesAsync(
        IEnumerable<DisponibilidadEtapa> disponibilidades,
        CancellationToken cancellationToken = default) =>
        await _context.DisponibilidadesEtapa.AddRangeAsync(disponibilidades, cancellationToken);

    public async Task<IReadOnlyList<PlanProduccion>> ListPlanesAsync(
        CancellationToken cancellationToken = default) =>
        await _context.PlanesProduccion
            .AsSplitQuery()
            .Include(p => p.Prendas)
            .Include(p => p.Bloques)
            .OrderByDescending(p => p.SemanaInicio)
            .ToListAsync(cancellationToken);

    public async Task<PlanProduccion?> GetPlanByIdWithDetallesAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        await _context.PlanesProduccion
            .AsSplitQuery()
            .Include(p => p.Prendas)
                .ThenInclude(pp => pp.PedidoPrenda)
            .Include(p => p.Bloques)
                .ThenInclude(b => b.TareaProduccion)
                    .ThenInclude(t => t.Sesiones)
            .Include(p => p.Bloques)
                .ThenInclude(b => b.TareaProduccion)
                    .ThenInclude(t => t.PedidoPrenda)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<PlanProduccion?> GetPlanBySemanaAsync(
        DateOnly semanaInicio,
        CancellationToken cancellationToken = default) =>
        await _context.PlanesProduccion
            .AsSplitQuery()
            .Include(p => p.Prendas)
                .ThenInclude(pp => pp.PedidoPrenda)
            .Include(p => p.Bloques)
                .ThenInclude(b => b.TareaProduccion)
                    .ThenInclude(t => t.Sesiones)
            .FirstOrDefaultAsync(p => p.SemanaInicio == semanaInicio, cancellationToken);

    public async Task AddPlanAsync(
        PlanProduccion plan,
        CancellationToken cancellationToken = default) =>
        await _context.PlanesProduccion.AddAsync(plan, cancellationToken);

    public async Task RemoveBloquesYPrendasAsync(
        Guid planId,
        CancellationToken cancellationToken = default)
    {
        var bloques = await _context.BloquesPlanificados
            .Where(b => b.PlanProduccionId == planId)
            .ToListAsync(cancellationToken);
        if (bloques.Count > 0)
        {
            _context.BloquesPlanificados.RemoveRange(bloques);
        }

        var prendas = await _context.PlanPrendas
            .Where(pp => pp.PlanProduccionId == planId)
            .ToListAsync(cancellationToken);
        if (prendas.Count > 0)
        {
            _context.PlanPrendas.RemoveRange(prendas);
        }
    }
}
