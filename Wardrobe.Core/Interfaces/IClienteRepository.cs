using Wardrobe.Core.Entities;

namespace Wardrobe.Core.Interfaces;

public interface IClienteRepository
{
    Task<Cliente?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Cliente?> GetByIdWithDestinatariosAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Cliente>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default);

    Task AddAsync(Cliente cliente, CancellationToken cancellationToken = default);
}
