using Wardrobe.Application.Dtos.Planificacion;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class PlanificacionService : IPlanificacionService
{
    private readonly IPlanificacionRepository _planificacionRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly ITareaProduccionRepository _tareaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlanificacionService(
        IPlanificacionRepository planificacionRepository,
        IPedidoRepository pedidoRepository,
        ITareaProduccionRepository tareaRepository,
        IUnitOfWork unitOfWork)
    {
        _planificacionRepository = planificacionRepository;
        _pedidoRepository = pedidoRepository;
        _tareaRepository = tareaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ConfiguracionPlanificacionResponse> GetConfiguracionAsync(
        CancellationToken cancellationToken = default)
    {
        var capacidad = await ObtenerOCrearCapacidadAsync(cancellationToken);
        var disponibilidades = await _planificacionRepository.ListDisponibilidadesAsync(cancellationToken);
        return MapearConfiguracion(capacidad, disponibilidades);
    }

    public async Task<ConfiguracionPlanificacionResponse> ActualizarCapacidadAsync(
        ActualizarCapacidadRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var capacidad = await ObtenerOCrearCapacidadAsync(cancellationToken);
        capacidad.Actualizar(
            request.CapacidadPuntosSemanal,
            request.MetaPrendasSemanal,
            request.PuntosBasica,
            request.PuntosMedia,
            request.PuntosAlta,
            request.MinutosBasica,
            request.MinutosMedia,
            request.MinutosAlta,
            usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var disponibilidades = await _planificacionRepository.ListDisponibilidadesAsync(cancellationToken);
        return MapearConfiguracion(capacidad, disponibilidades);
    }

    public async Task<ConfiguracionPlanificacionResponse> ActualizarDisponibilidadesAsync(
        ActualizarDisponibilidadesRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var existentes = (await _planificacionRepository.ListDisponibilidadesAsync(cancellationToken))
            .ToDictionary(d => (d.Actividad, d.DiaSemana));

        var nuevas = new List<DisponibilidadEtapa>();
        foreach (var item in request.Items)
        {
            if (existentes.TryGetValue((item.Actividad, item.DiaSemana), out var actual))
            {
                actual.Actualizar(item.MinutosDisponibles, item.Activa, usuarioId);
            }
            else
            {
                nuevas.Add(new DisponibilidadEtapa(
                    item.Actividad,
                    item.DiaSemana,
                    item.MinutosDisponibles,
                    item.Activa,
                    usuarioId));
            }
        }

        if (nuevas.Count > 0)
        {
            await _planificacionRepository.AddRangeDisponibilidadesAsync(nuevas, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var capacidad = await ObtenerOCrearCapacidadAsync(cancellationToken);
        var disponibilidades = await _planificacionRepository.ListDisponibilidadesAsync(cancellationToken);
        return MapearConfiguracion(capacidad, disponibilidades);
    }

    public async Task<IReadOnlyList<PlanProduccionResumenResponse>> ListPlanesAsync(
        CancellationToken cancellationToken = default)
    {
        var planes = await _planificacionRepository.ListPlanesAsync(cancellationToken);
        return planes.Select(p => new PlanProduccionResumenResponse(
                p.Id,
                p.SemanaInicio,
                p.SemanaFin,
                p.CapacidadPuntos,
                p.MetaPrendas,
                p.Estado,
                p.Prendas.Count,
                p.Bloques.Count,
                p.Prendas.Sum(pp => pp.PuntosAsignados),
                p.FechaConfirmacion))
            .ToList();
    }

    public async Task<PlanProduccionDetalleResponse> GetPlanByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var plan = await _planificacionRepository.GetPlanByIdWithDetallesAsync(id, cancellationToken)
            ?? throw new NotFoundException("El plan semanal solicitado no existe.");

        return await MapearDetalleAsync(plan, cancellationToken);
    }

    public async Task<PlanProduccionDetalleResponse> GenerarOActualizarBorradorAsync(
        GenerarPlanSemanalRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var semanaInicio = NormalizarInicioSemana(request.SemanaInicio);
        var semanaFin = semanaInicio.AddDays(6);

        var capacidadConfig = await ObtenerOCrearCapacidadAsync(cancellationToken);
        var disponibilidades = await _planificacionRepository.ListDisponibilidadesAsync(cancellationToken);

        var capacidadPuntos = request.CapacidadPuntos ?? capacidadConfig.CapacidadPuntosSemanal;
        var metaPrendas = request.MetaPrendas ?? capacidadConfig.MetaPrendasSemanal;

        var planExistente = await _planificacionRepository.GetPlanBySemanaAsync(semanaInicio, cancellationToken);
        PlanProduccion plan;

        if (planExistente is not null)
        {
            if (planExistente.Estado != EstadoPlanProduccion.Borrador)
            {
                throw new DomainException("La semana seleccionada ya tiene un plan confirmado o cerrado.");
            }

            await _planificacionRepository.RemoveBloquesYPrendasAsync(planExistente.Id, cancellationToken);
            planExistente.LimpiarBorrador(usuarioId);
            planExistente.ActualizarParametros(capacidadPuntos, metaPrendas, request.Notas, usuarioId);
            plan = planExistente;
        }
        else
        {
            plan = new PlanProduccion(
                semanaInicio,
                semanaFin,
                capacidadPuntos,
                metaPrendas,
                request.Notas,
                usuarioId);
            await _planificacionRepository.AddPlanAsync(plan, cancellationToken);
        }

        // Cargar pedidos en producción y tareas activas/pendientes
        var pedidosEnProduccion = await _pedidoRepository.ListAsync(EstadoPedido.EnProduccion, null, cancellationToken);
        var todasTareas = await _tareaRepository.ListParaTableroAsync(cancellationToken);
        var tareasPorPrenda = todasTareas
            .GroupBy(t => t.PedidoPrendaId)
            .ToDictionary(g => g.Key, g => g.OrderBy(t => t.Orden).ThenBy(t => t.Ciclo).ToList());

        var candidatas = pedidosEnProduccion
            .OrderBy(p => p.FechaPrometida)
            .ThenBy(p => p.FechaCreacion)
            .SelectMany(p => p.Prendas
                .Where(pr => pr.Estado != EstadoPrendaPedido.Terminada)
                .Select(pr => new { Pedido = p, Prenda = pr }))
            .ToList();

        // Capacidad diaria por actividad para la semana [0..6]
        var dispLookup = disponibilidades
            .Where(d => d.Activa && d.MinutosDisponibles > 0)
            .ToDictionary(d => (d.Actividad, d.DiaSemana), d => d.MinutosDisponibles);

        var minutosRestantesPorDia = new Dictionary<(ActividadProduccion, DateOnly), int>();
        for (var offset = 0; offset < 7; offset++)
        {
            var fecha = semanaInicio.AddDays(offset);
            foreach (var actividad in Enum.GetValues<ActividadProduccion>())
            {
                if (dispLookup.TryGetValue((actividad, fecha.DayOfWeek), out var mins))
                {
                    minutosRestantesPorDia[(actividad, fecha)] = mins;
                }
            }
        }

        var puntosAcumulados = 0;
        var prioridad = 1;

        foreach (var item in candidatas)
        {
            if (!tareasPorPrenda.TryGetValue(item.Prenda.Id, out var tareasPrenda))
            {
                continue;
            }

            var tareasPendientes = tareasPrenda
                .Where(t => t.Estado is EstadoTareaProduccion.Disponible
                    or EstadoTareaProduccion.Pausada
                    or EstadoTareaProduccion.EnProgreso
                    or EstadoTareaProduccion.Bloqueada)
                .OrderBy(t => t.Orden)
                .ThenBy(t => t.Ciclo)
                .ToList();

            if (tareasPendientes.Count == 0)
            {
                continue;
            }

            var puntosPrenda = capacidadConfig.ObtenerPuntos(item.Prenda.Complejidad);
            if (puntosAcumulados > 0 && puntosAcumulados + puntosPrenda > capacidadPuntos)
            {
                continue;
            }

            plan.AgregarPrenda(item.Prenda.Id, puntosPrenda, prioridad++, usuarioId);
            puntosAcumulados += puntosPrenda;

            var minutosTotalesPrenda = capacidadConfig.ObtenerMinutosEstimados(item.Prenda.Complejidad);
            var minutosPorTarea = Math.Max(15, (int)Math.Ceiling((double)minutosTotalesPrenda / tareasPendientes.Count));

            var cursorFecha = semanaInicio;
            foreach (var tarea in tareasPendientes)
            {
                var fechaAsignada = BuscarFechaDisponible(
                    tarea.Actividad,
                    cursorFecha,
                    semanaInicio,
                    semanaFin,
                    minutosPorTarea,
                    minutosRestantesPorDia);

                plan.AgregarBloque(
                    tarea.Id,
                    fechaAsignada,
                    minutosPorTarea,
                    notas: null,
                    usuarioId);

                var key = (tarea.Actividad, fechaAsignada);
                if (minutosRestantesPorDia.TryGetValue(key, out var restante))
                {
                    minutosRestantesPorDia[key] = Math.Max(0, restante - minutosPorTarea);
                }

                cursorFecha = fechaAsignada;
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var recargado = await _planificacionRepository.GetPlanByIdWithDetallesAsync(plan.Id, cancellationToken)
            ?? throw new NotFoundException("No se pudo recargar el plan generado.");
        return await MapearDetalleAsync(recargado, cancellationToken);
    }

    public async Task<PlanProduccionDetalleResponse> ReprogramarBloqueAsync(
        Guid planId,
        Guid bloqueId,
        ReprogramarBloqueRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var plan = await _planificacionRepository.GetPlanByIdWithDetallesAsync(planId, cancellationToken)
            ?? throw new NotFoundException("El plan semanal solicitado no existe.");

        if (plan.Estado == EstadoPlanProduccion.Cerrado)
        {
            throw new DomainException("No puedes modificar bloques de un plan cerrado.");
        }

        if (request.Fecha < plan.SemanaInicio || request.Fecha > plan.SemanaFin)
        {
            throw new DomainException("La fecha del bloque debe estar dentro de la semana planificada.");
        }

        var bloque = plan.Bloques.FirstOrDefault(b => b.Id == bloqueId)
            ?? throw new NotFoundException("El bloque planificado no existe en este plan.");

        bloque.Reprogramar(request.Fecha, request.MinutosPlanificados, request.Notas, usuarioId);
        if (request.Estado.HasValue)
        {
            bloque.CambiarEstado(request.Estado.Value, request.Notas, usuarioId);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapearDetalleAsync(plan, cancellationToken);
    }

    public async Task<PlanProduccionDetalleResponse> ConfirmarPlanAsync(
        Guid planId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var plan = await _planificacionRepository.GetPlanByIdWithDetallesAsync(planId, cancellationToken)
            ?? throw new NotFoundException("El plan semanal solicitado no existe.");

        plan.Confirmar(usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapearDetalleAsync(plan, cancellationToken);
    }

    public async Task<PlanProduccionDetalleResponse> CerrarPlanAsync(
        Guid planId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var plan = await _planificacionRepository.GetPlanByIdWithDetallesAsync(planId, cancellationToken)
            ?? throw new NotFoundException("El plan semanal solicitado no existe.");

        plan.Cerrar(usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapearDetalleAsync(plan, cancellationToken);
    }

    private async Task<ConfiguracionCapacidad> ObtenerOCrearCapacidadAsync(
        CancellationToken cancellationToken)
    {
        var config = await _planificacionRepository.GetConfiguracionCapacidadAsync(cancellationToken);
        if (config is null)
        {
            config = new ConfiguracionCapacidad();
            await _planificacionRepository.AddConfiguracionCapacidadAsync(config, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return config;
    }

    private static DateOnly NormalizarInicioSemana(DateOnly fecha)
    {
        var diff = ((int)fecha.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
        return fecha.AddDays(-diff);
    }

    private static DateOnly BuscarFechaDisponible(
        ActividadProduccion actividad,
        DateOnly desde,
        DateOnly semanaInicio,
        DateOnly semanaFin,
        int minutosRequeridos,
        Dictionary<(ActividadProduccion, DateOnly), int> minutosRestantes)
    {
        // 1. Buscar día habilitado con capacidad suficiente desde `desde`
        for (var cursor = desde; cursor <= semanaFin; cursor = cursor.AddDays(1))
        {
            if (minutosRestantes.TryGetValue((actividad, cursor), out var disp) && disp >= minutosRequeridos)
            {
                return cursor;
            }
        }

        // 2. Respaldo: cualquier día habilitado de esa actividad dentro de la semana
        for (var cursor = desde; cursor <= semanaFin; cursor = cursor.AddDays(1))
        {
            if (minutosRestantes.ContainsKey((actividad, cursor)))
            {
                return cursor;
            }
        }

        // 3. Respaldo final: primer día de la semana habilitado o `desde`
        for (var cursor = semanaInicio; cursor <= semanaFin; cursor = cursor.AddDays(1))
        {
            if (minutosRestantes.ContainsKey((actividad, cursor)))
            {
                return cursor;
            }
        }

        return desde <= semanaFin ? desde : semanaFin;
    }

    private async Task<PlanProduccionDetalleResponse> MapearDetalleAsync(
        PlanProduccion plan,
        CancellationToken cancellationToken)
    {
        var enProduccion = await _pedidoRepository.ListAsync(EstadoPedido.EnProduccion, null, cancellationToken);
        var terminados = await _pedidoRepository.ListAsync(EstadoPedido.Terminado, null, cancellationToken);
        var entregados = await _pedidoRepository.ListAsync(EstadoPedido.Entregado, null, cancellationToken);

        var pedidosMap = enProduccion
            .Concat(terminados)
            .Concat(entregados)
            .ToDictionary(p => p.Id);

        var prendasDto = plan.Prendas
            .OrderBy(pp => pp.Prioridad)
            .Select(pp =>
            {
                pedidosMap.TryGetValue(pp.PedidoPrenda.PedidoId, out var pedido);
                return new PlanPrendaResumenResponse(
                    pp.Id,
                    pp.PedidoPrendaId,
                    pp.PedidoPrenda.PedidoId,
                    pedido?.Correlativo ?? string.Empty,
                    pedido?.Cliente?.Nombre ?? string.Empty,
                    pp.PedidoPrenda.NombreTipoPrendaSnapshot,
                    pp.PedidoPrenda.NombreDestinatarioSnapshot,
                    pp.PedidoPrenda.Complejidad,
                    pedido?.FechaPrometida ?? DateTimeOffset.UtcNow,
                    pp.PedidoPrenda.Estado,
                    pp.PuntosAsignados,
                    pp.Prioridad);
            })
            .ToList();

        var bloquesDto = plan.Bloques
            .OrderBy(b => b.Fecha)
            .ThenBy(b => b.TareaProduccion.Orden)
            .Select(b =>
            {
                var prenda = b.TareaProduccion.PedidoPrenda;
                pedidosMap.TryGetValue(prenda.PedidoId, out var pedido);
                return new BloquePlanificadoResponse(
                    b.Id,
                    b.TareaProduccionId,
                    prenda.Id,
                    prenda.PedidoId,
                    pedido?.Correlativo ?? string.Empty,
                    pedido?.Cliente?.Nombre ?? string.Empty,
                    prenda.NombreTipoPrendaSnapshot,
                    b.TareaProduccion.Actividad,
                    b.TareaProduccion.Ciclo,
                    b.TareaProduccion.Estado,
                    b.Fecha,
                    b.MinutosPlanificados,
                    b.TareaProduccion.ObtenerMinutosEfectivosTotales(),
                    b.Estado,
                    b.Notas);
            })
            .ToList();

        var puntosPlanificados = prendasDto.Sum(p => p.PuntosAsignados);
        var puntosEjecutados = prendasDto
            .Where(p => p.EstadoPrenda == EstadoPrendaPedido.Terminada)
            .Sum(p => p.PuntosAsignados);
        var minutosPlanificados = bloquesDto.Sum(b => b.MinutosPlanificados);
        var minutosEfectivosReales = bloquesDto
            .GroupBy(b => b.TareaProduccionId)
            .Sum(g => g.First().MinutosEfectivosReales);
        var prendasTerminadas = prendasDto.Count(p => p.EstadoPrenda == EstadoPrendaPedido.Terminada);
        var prendasEnProceso = prendasDto.Count(p => p.EstadoPrenda != EstadoPrendaPedido.Terminada);

        var metricas = new MetricasPlanSemanalResponse(
            puntosPlanificados,
            puntosEjecutados,
            minutosPlanificados,
            minutosEfectivosReales,
            prendasDto.Count,
            prendasTerminadas,
            prendasEnProceso);

        return new PlanProduccionDetalleResponse(
            plan.Id,
            plan.SemanaInicio,
            plan.SemanaFin,
            plan.CapacidadPuntos,
            plan.MetaPrendas,
            plan.Estado,
            plan.Notas,
            plan.FechaConfirmacion,
            metricas,
            prendasDto,
            bloquesDto);
    }

    private static ConfiguracionPlanificacionResponse MapearConfiguracion(
        ConfiguracionCapacidad capacidad,
        IReadOnlyList<DisponibilidadEtapa> disponibilidades) =>
        new(
            new ConfiguracionCapacidadResponse(
                capacidad.Id,
                capacidad.CapacidadPuntosSemanal,
                capacidad.MetaPrendasSemanal,
                capacidad.PuntosBasica,
                capacidad.PuntosMedia,
                capacidad.PuntosAlta,
                capacidad.MinutosBasica,
                capacidad.MinutosMedia,
                capacidad.MinutosAlta),
            disponibilidades
                .Select(d => new DisponibilidadEtapaResponse(
                    d.Id,
                    d.Actividad,
                    d.DiaSemana,
                    d.MinutosDisponibles,
                    d.Activa))
                .ToList());
}
