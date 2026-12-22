using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Core.Interfaces;

public interface IPlanificacionRepository
{
    Task<ConfiguracionCapacidad?> GetConfiguracionCapacidadAsync(CancellationToken cancellationToken = default);
    Task AddConfiguracionCapacidadAsync(ConfiguracionCapacidad configuracion, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DisponibilidadEtapa>> ListDisponibilidadesAsync(CancellationToken cancellationToken = default);
    Task AddRangeDisponibilidadesAsync(IEnumerable<DisponibilidadEtapa> disponibilidades, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlanProduccion>> ListPlanesAsync(CancellationToken cancellationToken = default);
    Task<PlanProduccion?> GetPlanByIdWithDetallesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PlanProduccion?> GetPlanBySemanaAsync(DateOnly semanaInicio, CancellationToken cancellationToken = default);
    Task AddPlanAsync(PlanProduccion plan, CancellationToken cancellationToken = default);
    Task RemoveBloquesYPrendasAsync(Guid planId, CancellationToken cancellationToken = default);
}
