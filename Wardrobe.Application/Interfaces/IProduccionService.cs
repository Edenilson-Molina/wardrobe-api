using Wardrobe.Application.Dtos.Produccion;
using Wardrobe.Core.Entities;

namespace Wardrobe.Application.Interfaces;

public interface IProduccionService
{
    Task GenerarTareasIdempotenteParaPedidoAsync(
        Pedido pedido,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PrendaKanbanCardResponse>> GetTableroKanbanAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TareaProduccionResponse>> ListTareasByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> IniciarSesionAsync(
        Guid tareaId,
        string? responsableNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> FinalizarSesionAsync(
        Guid sesionId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> CorregirSesionAsync(
        Guid sesionId,
        CorregirSesionRequest request,
        string? corregidoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> CompletarTareaAsync(
        Guid tareaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> OmitirTareaAsync(
        Guid tareaId,
        OmitirTareaRequest request,
        string? omitidaPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<TareaProduccionResponse> RetrocederTareaAsync(
        Guid tareaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TareaProduccionResponse>> AbrirNuevoCicloAjustesAsync(
        Guid prendaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default);
}
