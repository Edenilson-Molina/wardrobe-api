using Wardrobe.Application.Dtos.Produccion;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class ProduccionService : IProduccionService
{
    private readonly ITareaProduccionRepository _tareaRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ProduccionService(
        ITareaProduccionRepository tareaRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _tareaRepository = tareaRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task GenerarTareasIdempotenteParaPedidoAsync(
        Pedido pedido,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var nuevas = new List<TareaProduccion>();

        foreach (var prenda in pedido.Prendas)
        {
            var existentes = await _tareaRepository.ListByPrendaIdAsync(prenda.Id, cancellationToken);
            if (existentes.Count > 0)
            {
                continue;
            }

            var corte = new TareaProduccion(
                prenda.Id,
                ActividadProduccion.Corte,
                ciclo: 1,
                orden: 1,
                EstadoTareaProduccion.Disponible,
                tareaPredecesoraId: null,
                usuarioId);
            corte.IniciarSesion(registradoPorNombre: null, usuarioId);

            var costura = new TareaProduccion(
                prenda.Id,
                ActividadProduccion.Costura,
                ciclo: 1,
                orden: 2,
                EstadoTareaProduccion.Bloqueada,
                tareaPredecesoraId: corte.Id,
                usuarioId);

            var prueba = new TareaProduccion(
                prenda.Id,
                ActividadProduccion.Prueba,
                ciclo: 1,
                orden: 3,
                EstadoTareaProduccion.Bloqueada,
                tareaPredecesoraId: costura.Id,
                usuarioId);

            var ajustes = new TareaProduccion(
                prenda.Id,
                ActividadProduccion.Ajustes,
                ciclo: 1,
                orden: 4,
                EstadoTareaProduccion.Bloqueada,
                tareaPredecesoraId: prueba.Id,
                usuarioId);

            var revision = new TareaProduccion(
                prenda.Id,
                ActividadProduccion.RevisionFinal,
                ciclo: 1,
                orden: 5,
                EstadoTareaProduccion.Bloqueada,
                tareaPredecesoraId: ajustes.Id,
                usuarioId);

            nuevas.AddRange([corte, costura, prueba, ajustes, revision]);
        }

        if (nuevas.Count > 0)
        {
            await _tareaRepository.AddRangeAsync(nuevas, cancellationToken);
            pedido.RecalcularEstadoDesdePrendas(usuarioId);
        }
    }

    public async Task<IReadOnlyList<PrendaKanbanCardResponse>> GetTableroKanbanAsync(
        CancellationToken cancellationToken = default)
    {
        var enProduccion = await _pedidoRepository.ListAsync(EstadoPedido.EnProduccion, null, cancellationToken);
        var terminados = await _pedidoRepository.ListAsync(EstadoPedido.Terminado, null, cancellationToken);

        var pedidos = enProduccion
            .Concat(terminados)
            .OrderBy(p => p.FechaPrometida)
            .ToList();

        var todasTareas = await _tareaRepository.ListParaTableroAsync(cancellationToken);
        var tareasPorPrenda = todasTareas
            .GroupBy(t => t.PedidoPrendaId)
            .ToDictionary(g => g.Key, g => g.OrderBy(t => t.Orden).ThenBy(t => t.Ciclo).ToList());

        var tarjetas = new List<PrendaKanbanCardResponse>();

        foreach (var pedido in pedidos)
        {
            foreach (var prenda in pedido.Prendas)
            {
                if (!tareasPorPrenda.TryGetValue(prenda.Id, out var tareas) || tareas.Count == 0)
                {
                    continue;
                }

                var tareasDto = tareas.Select(MapTarea).ToList();
                var tareaActual = tareas.FirstOrDefault(t =>
                        t.Estado is EstadoTareaProduccion.EnProgreso
                            or EstadoTareaProduccion.Pausada
                            or EstadoTareaProduccion.Disponible)
                    ?? tareas.LastOrDefault(t => t.Estado == EstadoTareaProduccion.Bloqueada);

                var etapaKanban = tareaActual is null
                    ? "Terminado"
                    : tareaActual.Actividad.ToString();

                var minutosTotales = tareas.Sum(t => t.ObtenerMinutosEfectivosTotales());

                tarjetas.Add(new PrendaKanbanCardResponse(
                    prenda.Id,
                    pedido.Id,
                    pedido.Correlativo,
                    pedido.Cliente?.Nombre ?? string.Empty,
                    pedido.FechaPrometida,
                    prenda.NombreTipoPrendaSnapshot,
                    prenda.NombreDestinatarioSnapshot,
                    prenda.Complejidad,
                    prenda.Estado,
                    etapaKanban,
                    tareaActual is null ? null : MapTarea(tareaActual),
                    minutosTotales,
                    tareasDto));
            }
        }

        return tarjetas;
    }

    public async Task<IReadOnlyList<TareaProduccionResponse>> ListTareasByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var tareas = await _tareaRepository.ListByPedidoIdAsync(pedido.Id, cancellationToken);
        return tareas.Select(MapTarea).ToList();
    }

    public async Task<TareaProduccionResponse> IniciarSesionAsync(
        Guid tareaId,
        string? responsableNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdWithSesionesAsync(tareaId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        var sesion = tarea.IniciarSesion(responsableNombre, usuarioId);
        await _tareaRepository.AddSesionAsync(sesion, cancellationToken);

        var tareasPrenda = await _tareaRepository.ListByPrendaIdAsync(tarea.PedidoPrendaId, cancellationToken);
        tarea.PedidoPrenda.ActualizarEstadoDesdeTareas(tareasPrenda, usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapTarea(tarea);
    }

    public async Task<TareaProduccionResponse> FinalizarSesionAsync(
        Guid sesionId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var sesion = await _tareaRepository.GetSesionByIdAsync(sesionId, cancellationToken)
            ?? throw new NotFoundException("La sesión de trabajo no existe.");

        var tarea = await _tareaRepository.GetByIdWithSesionesAsync(sesion.TareaProduccionId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        tarea.FinalizarSesionActiva(usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapTarea(tarea);
    }

    public async Task<TareaProduccionResponse> CorregirSesionAsync(
        Guid sesionId,
        CorregirSesionRequest request,
        string? corregidoPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var sesion = await _tareaRepository.GetSesionByIdAsync(sesionId, cancellationToken)
            ?? throw new NotFoundException("La sesión de trabajo no existe.");

        sesion.CorregirTiempo(
            request.NuevoInicio,
            request.NuevoFin,
            request.Motivo,
            corregidoPorNombre,
            usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var tarea = await _tareaRepository.GetByIdWithSesionesAsync(sesion.TareaProduccionId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        return MapTarea(tarea);
    }

    public async Task<TareaProduccionResponse> CompletarTareaAsync(
        Guid tareaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdWithSesionesAsync(tareaId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        tarea.Completar(usuarioId);
        await ActualizarDependenciasYEstadosAsync(tarea, usuarioId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapTarea(tarea);
    }

    public async Task<TareaProduccionResponse> OmitirTareaAsync(
        Guid tareaId,
        OmitirTareaRequest request,
        string? omitidaPorNombre,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tarea = await _tareaRepository.GetByIdWithSesionesAsync(tareaId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        tarea.Omitir(request.Motivo, omitidaPorNombre, usuarioId);
        await ActualizarDependenciasYEstadosAsync(tarea, usuarioId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapTarea(tarea);
    }

    public async Task<TareaProduccionResponse> RetrocederTareaAsync(
        Guid tareaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tareaActual = await _tareaRepository.GetByIdWithSesionesAsync(tareaId, cancellationToken)
            ?? throw new NotFoundException("La tarea de producción no existe.");

        var tareasPrenda = (await _tareaRepository.ListByPrendaIdAsync(tareaActual.PedidoPrendaId, cancellationToken))
            .OrderBy(t => t.Orden)
            .ThenBy(t => t.Ciclo)
            .ToList();

        var predecesoraRef = tareaActual.TareaPredecesoraId.HasValue
            ? tareasPrenda.FirstOrDefault(t => t.Id == tareaActual.TareaPredecesoraId.Value)
            : tareasPrenda.LastOrDefault(t => t.Orden < tareaActual.Orden);

        if (predecesoraRef is null)
        {
            throw new DomainException("La etapa inicial no tiene una etapa anterior a la cual retroceder.");
        }

        var predecesora = await _tareaRepository.GetByIdWithSesionesAsync(predecesoraRef.Id, cancellationToken)
            ?? throw new NotFoundException("No se encontró la etapa anterior.");

        tareaActual.RevertirABloqueada(usuarioId);
        predecesora.Reabrir(usuarioId);

        if (predecesora.Actividad != ActividadProduccion.Prueba && !predecesora.TieneSesionActiva())
        {
            var sesion = predecesora.IniciarSesion(registradoPorNombre: null, usuarioId);
            await _tareaRepository.AddSesionAsync(sesion, cancellationToken);
        }

        tareaActual.PedidoPrenda.ActualizarEstadoDesdeTareas(tareasPrenda, usuarioId);

        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(tareaActual.PedidoPrenda.PedidoId, cancellationToken);
        pedido?.RecalcularEstadoDesdePrendas(usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapTarea(predecesora);
    }

    public async Task<IReadOnlyList<TareaProduccionResponse>> AbrirNuevoCicloAjustesAsync(
        Guid prendaId,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tareas = (await _tareaRepository.ListByPrendaIdAsync(prendaId, cancellationToken)).ToList();
        if (tareas.Count == 0)
        {
            throw new NotFoundException("La prenda no tiene tareas de producción generadas.");
        }

        var ajusteAbierto = tareas.Any(t =>
            t.Actividad == ActividadProduccion.Ajustes &&
            t.Estado is EstadoTareaProduccion.Disponible
                or EstadoTareaProduccion.Pausada
                or EstadoTareaProduccion.EnProgreso);
        if (ajusteAbierto)
        {
            throw new DomainException("Ya existe un ciclo de ajustes pendiente para esta prenda.");
        }

        var faltanEtapasBase = tareas.Any(t =>
            t.Actividad is ActividadProduccion.Corte or ActividadProduccion.Costura &&
            t.Estado is not (EstadoTareaProduccion.Completada or EstadoTareaProduccion.NoRequerida));
        if (faltanEtapasBase)
        {
            throw new DomainException("Solo puedes abrir un nuevo ajuste cuando la prenda ya pasó Corte y Costura.");
        }

        foreach (var tareaActiva in tareas.Where(t => t.TieneSesionActiva()))
        {
            tareaActiva.FinalizarSesionActiva(usuarioId);
        }

        var maxCicloAjuste = tareas
            .Where(t => t.Actividad == ActividadProduccion.Ajustes)
            .Select(t => t.Ciclo)
            .DefaultIfEmpty(1)
            .Max();

        var nuevoCiclo = maxCicloAjuste + 1;
        var nuevaAjustes = new TareaProduccion(
            prendaId,
            ActividadProduccion.Ajustes,
            ciclo: nuevoCiclo,
            orden: 4,
            EstadoTareaProduccion.Disponible,
            tareaPredecesoraId: null,
            usuarioId);
        var sesionAjuste = nuevaAjustes.IniciarSesion(registradoPorNombre: null, usuarioId);

        await _tareaRepository.AddAsync(nuevaAjustes, cancellationToken);
        await _tareaRepository.AddSesionAsync(sesionAjuste, cancellationToken);
        tareas.Add(nuevaAjustes);

        var revisionPendiente = tareas
            .OrderByDescending(t => t.Ciclo)
            .FirstOrDefault(t =>
                t.Actividad == ActividadProduccion.RevisionFinal &&
                t.Estado != EstadoTareaProduccion.Completada &&
                t.Estado != EstadoTareaProduccion.NoRequerida);

        if (revisionPendiente is not null)
        {
            revisionPendiente.BloquearPorNuevoCiclo(nuevaAjustes.Id, usuarioId);
        }
        else
        {
            var nuevaRevision = new TareaProduccion(
                prendaId,
                ActividadProduccion.RevisionFinal,
                ciclo: nuevoCiclo,
                orden: 5,
                EstadoTareaProduccion.Bloqueada,
                tareaPredecesoraId: nuevaAjustes.Id,
                usuarioId);

            await _tareaRepository.AddAsync(nuevaRevision, cancellationToken);
            tareas.Add(nuevaRevision);
        }

        var tareaConPrenda = await _tareaRepository.GetByIdWithSesionesAsync(tareas[0].Id, cancellationToken)
            ?? throw new NotFoundException("No se encontró la prenda.");

        tareaConPrenda.PedidoPrenda.ActualizarEstadoDesdeTareas(tareas, usuarioId);

        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(tareaConPrenda.PedidoPrenda.PedidoId, cancellationToken);
        pedido?.RecalcularEstadoDesdePrendas(usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return tareas
            .OrderBy(t => t.Orden)
            .ThenBy(t => t.Ciclo)
            .Select(MapTarea)
            .ToList();
    }

    private async Task ActualizarDependenciasYEstadosAsync(
        TareaProduccion tareaCerrada,
        Guid? usuarioId,
        CancellationToken cancellationToken)
    {
        var tareasPrenda = await _tareaRepository.ListByPrendaIdAsync(tareaCerrada.PedidoPrendaId, cancellationToken);

        foreach (var sucesora in tareasPrenda.Where(t => t.TareaPredecesoraId == tareaCerrada.Id))
        {
            sucesora.Desbloquear(usuarioId);

            // Opción B: todas las etapas arrancan automáticamente al entrar en su piscina,
            // excepto Prueba que espera a que el cliente llegue al taller.
            if (sucesora.Estado == EstadoTareaProduccion.Disponible &&
                sucesora.Actividad != ActividadProduccion.Prueba &&
                !sucesora.TieneSesionActiva())
            {
                var sesion = sucesora.IniciarSesion(registradoPorNombre: null, usuarioId);
                await _tareaRepository.AddSesionAsync(sesion, cancellationToken);
            }
        }

        tareaCerrada.PedidoPrenda.ActualizarEstadoDesdeTareas(tareasPrenda, usuarioId);

        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(tareaCerrada.PedidoPrenda.PedidoId, cancellationToken);
        pedido?.RecalcularEstadoDesdePrendas(usuarioId);
    }

    private static TareaProduccionResponse MapTarea(TareaProduccion t)
    {
        var sesiones = t.Sesiones
            .OrderByDescending(s => s.Inicio)
            .Select(MapSesion)
            .ToList();

        var sesionActiva = sesiones.FirstOrDefault(s => s.Fin is null);

        return new TareaProduccionResponse(
            t.Id,
            t.PedidoPrendaId,
            t.Actividad,
            t.Ciclo,
            t.Orden,
            t.Estado,
            t.TareaPredecesoraId,
            t.ObtenerMinutosEfectivosTotales(),
            sesionActiva is not null,
            sesionActiva,
            t.MotivoOmision,
            t.OmitidaPorNombre,
            t.FechaOmision,
            t.FechaCompletado,
            sesiones);
    }

    private static SesionTrabajoResponse MapSesion(SesionTrabajo s) =>
        new(
            s.Id,
            s.TareaProduccionId,
            s.Inicio,
            s.Fin,
            s.MinutosEfectivos,
            s.Origen,
            s.RegistradoPorNombre,
            s.MotivoCorreccion,
            s.CorregidoPorNombre,
            s.FechaCorreccion);
}
