using Wardrobe.Application.Dtos.Clientes;

namespace Wardrobe.Application.Interfaces;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteResumenResponse>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default);

    Task<ClienteDetalleResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<ClienteDetalleResponse> CreateAsync(
        CrearClienteRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<ClienteDetalleResponse> UpdateAsync(
        Guid id,
        ActualizarClienteRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<ClienteDetalleResponse> SetAutorizacionSinAnticipoAsync(
        Guid id,
        bool autorizado,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<DestinatarioDetalleResponse> AddDestinatarioAsync(
        Guid clienteId,
        CrearDestinatarioRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<MedidaDestinatarioResponse> RegistrarMedidaAsync(
        Guid clienteId,
        Guid destinatarioId,
        RegistrarMedidaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
