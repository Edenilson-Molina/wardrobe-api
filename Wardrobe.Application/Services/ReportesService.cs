using Wardrobe.Application.Dtos.Reportes;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class ReportesService : IReportesService
{
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ITareaProduccionRepository _tareaRepository;

    public ReportesService(
        IPedidoRepository pedidoRepository,
        ITareaProduccionRepository tareaRepository)
    {
        _pedidoRepository = pedidoRepository;
        _tareaRepository = tareaRepository;
    }

    public async Task<ResumenReportesResponse> GetResumenAsync(
        DateOnly? desde = null,
        DateOnly? hasta = null,
        CancellationToken cancellationToken = default)
    {
        var todos = await _pedidoRepository.ListAsync(null, null, cancellationToken);

        var filtrados = todos.Where(p =>
        {
            if (p.Estado == EstadoPedido.Cancelado) return false;
            var fechaRef = DateOnly.FromDateTime(p.FechaCreacion.UtcDateTime);
            if (desde.HasValue && fechaRef < desde.Value) return false;
            if (hasta.HasValue && fechaRef > hasta.Value) return false;
            return true;
        }).ToList();

        var entregados = filtrados
            .Where(p => p.Estado == EstadoPedido.Entregado && p.FechaEntregaReal.HasValue)
            .ToList();

        var entregasATiempo = entregados.Count(p =>
            DateOnly.FromDateTime(p.FechaEntregaReal!.Value.UtcDateTime) <=
            DateOnly.FromDateTime(p.FechaPrometida.UtcDateTime));
        var entregasConRetraso = entregados.Count - entregasATiempo;
        var porcentajeCumplimiento = entregados.Count > 0
            ? (int)Math.Round((double)entregasATiempo * 100 / entregados.Count)
            : 100;

        var totalFacturado = filtrados.Sum(p => p.TotalAcordado);
        var totalCobrado = filtrados.Sum(p => p.CalcularTotalPagado());
        var saldoPendiente = filtrados.Sum(p => p.CalcularSaldoPendiente());

        var todasTareas = await _tareaRepository.ListParaTableroAsync(cancellationToken);
        var idsPedidos = filtrados.Select(p => p.Id).ToHashSet();
        var idsPrendas = filtrados
            .SelectMany(p => p.Prendas)
            .Select(pp => pp.Id)
            .ToHashSet();

        var tareasFiltradas = todasTareas
            .Where(t => idsPrendas.Contains(t.PedidoPrendaId))
            .ToList();

        var minutosTotales = tareasFiltradas.Sum(t => t.ObtenerMinutosEfectivosTotales());
        var prendasTerminadas = filtrados
            .SelectMany(p => p.Prendas)
            .Count(pp => pp.Estado == EstadoPrendaPedido.Terminada);

        var tiemposPorActividad = Enum.GetValues<ActividadProduccion>()
            .Select(act =>
            {
                var delTipo = tareasFiltradas.Where(t => t.Actividad == act).ToList();
                var completadas = delTipo.Count(t => t.Estado == EstadoTareaProduccion.Completada);
                var min = delTipo.Sum(t => t.ObtenerMinutosEfectivosTotales());
                var prom = completadas > 0 ? (int)Math.Round((double)min / completadas) : 0;
                return new TiempoPorActividadReporteResponse(act, completadas, min, prom);
            })
            .ToList();

        var entregasRecientes = entregados
            .OrderByDescending(p => p.FechaEntregaReal)
            .Take(15)
            .Select(p => new EntregaRecienteReporteResponse(
                p.Id,
                p.Correlativo,
                p.Cliente?.Nombre ?? string.Empty,
                p.FechaPrometida,
                p.FechaEntregaReal!.Value,
                DateOnly.FromDateTime(p.FechaEntregaReal!.Value.UtcDateTime) <=
                    DateOnly.FromDateTime(p.FechaPrometida.UtcDateTime),
                p.TotalAcordado,
                p.RecibidoPorNombre))
            .ToList();

        return new ResumenReportesResponse(
            filtrados.Count,
            entregados.Count,
            filtrados.Count(p => p.Estado == EstadoPedido.EnProduccion),
            filtrados.Count(p => p.Estado == EstadoPedido.Terminado),
            entregasATiempo,
            entregasConRetraso,
            porcentajeCumplimiento,
            totalFacturado,
            totalCobrado,
            saldoPendiente,
            minutosTotales,
            prendasTerminadas,
            tiemposPorActividad,
            entregasRecientes);
    }
}
