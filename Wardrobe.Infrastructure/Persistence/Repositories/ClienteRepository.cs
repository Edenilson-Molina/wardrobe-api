using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Infrastructure.Persistence.Repositories;

public class ClienteRepository : IClienteRepository
{
    private readonly WardrobeDbContext _context;

    public ClienteRepository(WardrobeDbContext context)
    {
        _context = context;
    }

    public Task<Cliente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => _context.Clientes.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<Cliente?> GetByIdWithDestinatariosAsync(
        Guid id,
        CancellationToken cancellationToken = default)
        => _context.Clientes
            .Include(c => c.Destinatarios)
                .ThenInclude(d => d.Medidas)
                    .ThenInclude(m => m.TipoPrenda)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Cliente>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        var q = _context.Clientes
            .AsNoTracking()
            .Include(c => c.Destinatarios)
            .Where(c => c.Activo);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = $"%{query.Trim()}%";
            q = q.Where(c =>
                EF.Functions.ILike(c.Nombre, term) ||
                (c.Telefono != null && EF.Functions.ILike(c.Telefono, term)) ||
                (c.Email != null && EF.Functions.ILike(c.Email, term)));
        }

        return await q
            .OrderBy(c => c.Nombre)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default)
        => await _context.Clientes.AddAsync(cliente, cancellationToken);
}
