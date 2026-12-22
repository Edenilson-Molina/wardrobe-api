using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class NotificacionRepository : INotificacionRepository
{
    private readonly WardrobeDbContext _context;

    public NotificacionRepository(WardrobeDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PlantillaMensaje>> ListPlantillasActivasAsync(
        CancellationToken cancellationToken = default) =>
        await _context.PlantillasMensaje
            .Where(p => p.Activa)
            .OrderBy(p => p.Titulo)
            .ToListAsync(cancellationToken);

    public async Task<PlantillaMensaje?> GetPlantillaByCodigoAsync(
        string codigo,
        CancellationToken cancellationToken = default) =>
        await _context.PlantillasMensaje
            .FirstOrDefaultAsync(p => p.Codigo == codigo.Trim().ToUpperInvariant(), cancellationToken);

    public async Task AddRangePlantillasAsync(
        IEnumerable<PlantillaMensaje> plantillas,
        CancellationToken cancellationToken = default) =>
        await _context.PlantillasMensaje.AddRangeAsync(plantillas, cancellationToken);

    public async Task<IReadOnlyList<EventoNotificacion>> ListEventosByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default) =>
        await _context.EventosNotificacion
            .Where(e => e.PedidoId == pedidoId)
            .OrderByDescending(e => e.FechaCreacion)
            .ToListAsync(cancellationToken);

    public async Task AddEventoAsync(
        EventoNotificacion evento,
        CancellationToken cancellationToken = default) =>
        await _context.EventosNotificacion.AddAsync(evento, cancellationToken);
}
