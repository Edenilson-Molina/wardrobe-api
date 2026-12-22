using Wardrobe.Application.Dtos.Reportes;

namespace Wardrobe.Application.Interfaces;

public interface IReportesService
{
    Task<ResumenReportesResponse> GetResumenAsync(
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default);
}
