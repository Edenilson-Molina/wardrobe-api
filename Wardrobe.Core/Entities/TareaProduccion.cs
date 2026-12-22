using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class TareaProduccion : BaseEntity
{
    public Guid PedidoPrendaId { get; private set; }
    public PedidoPrenda PedidoPrenda { get; private set; } = null!;
    public ActividadProduccion Actividad { get; private set; }
    public int Ciclo { get; private set; } = 1;
    public int Orden { get; private set; }
    public EstadoTareaProduccion Estado { get; private set; } = EstadoTareaProduccion.Bloqueada;
    public Guid? TareaPredecesoraId { get; private set; }

    public string? MotivoOmision { get; private set; }
    public Guid? OmitidaPor { get; private set; }
    public string? OmitidaPorNombre { get; private set; }
    public DateTimeOffset? FechaOmision { get; private set; }

    public DateTimeOffset? FechaCompletado { get; private set; }
    public Guid? CompletadaPor { get; private set; }

    public IReadOnlyCollection<SesionTrabajo> Sesiones => _sesiones.AsReadOnly();
    private readonly List<SesionTrabajo> _sesiones = new();

    private TareaProduccion() { }

    public TareaProduccion(
        Guid pedidoPrendaId,
        ActividadProduccion actividad,
        int ciclo,
        int orden,
        EstadoTareaProduccion estadoInicial,
        Guid? tareaPredecesoraId = null,
        Guid? usuarioId = null)
    {
        if (ciclo < 1)
        {
            throw new DomainException("El ciclo de producción debe ser mayor o igual a 1.");
        }

        PedidoPrendaId = pedidoPrendaId;
        Actividad = actividad;
        Ciclo = ciclo;
        Orden = orden;
        Estado = estadoInicial;
        TareaPredecesoraId = tareaPredecesoraId;
        RegistrarCreacion(usuarioId);
    }

    public void Desbloquear(Guid? usuarioId = null)
    {
        if (Estado == EstadoTareaProduccion.Bloqueada)
        {
            Estado = EstadoTareaProduccion.Disponible;
            RegistrarActualizacion(usuarioId);
        }
    }

    public void BloquearPorNuevoCiclo(Guid? nuevaPredecesoraId, Guid? usuarioId = null)
    {
        if (Estado == EstadoTareaProduccion.Completada || Estado == EstadoTareaProduccion.NoRequerida)
        {
            return;
        }

        TareaPredecesoraId = nuevaPredecesoraId;
        if (Estado == EstadoTareaProduccion.Disponible)
        {
            Estado = EstadoTareaProduccion.Bloqueada;
        }
        RegistrarActualizacion(usuarioId);
    }

    public SesionTrabajo IniciarSesion(string? registradoPorNombre = null, Guid? usuarioId = null)
    {
        if (Estado != EstadoTareaProduccion.Disponible && Estado != EstadoTareaProduccion.Pausada)
        {
            throw new DomainException("Solo puedes iniciar sesión en una tarea disponible o pausada.");
        }

        if (_sesiones.Any(s => s.Fin == null))
        {
            throw new DomainException("La tarea ya tiene una sesión de trabajo abierta.");
        }

        var sesion = new SesionTrabajo(Id, DateTimeOffset.UtcNow, registradoPorNombre, usuarioId);
        _sesiones.Add(sesion);
        Estado = EstadoTareaProduccion.EnProgreso;
        RegistrarActualizacion(usuarioId);
        return sesion;
    }

    public SesionTrabajo FinalizarSesionActiva(Guid? usuarioId = null)
    {
        var sesion = _sesiones.FirstOrDefault(s => s.Fin == null)
            ?? throw new DomainException("No hay ninguna sesión de trabajo activa en esta tarea.");

        sesion.Finalizar(DateTimeOffset.UtcNow, usuarioId);
        Estado = EstadoTareaProduccion.Pausada;
        RegistrarActualizacion(usuarioId);
        return sesion;
    }

    public void Completar(Guid? usuarioId = null)
    {
        if (Estado == EstadoTareaProduccion.Bloqueada)
        {
            throw new DomainException("No se puede completar una tarea bloqueada por dependencias.");
        }

        if (Estado == EstadoTareaProduccion.Completada || Estado == EstadoTareaProduccion.NoRequerida)
        {
            throw new DomainException("La tarea ya fue cerrada previamente.");
        }

        var sesionActiva = _sesiones.FirstOrDefault(s => s.Fin == null);
        if (sesionActiva is not null)
        {
            sesionActiva.Finalizar(DateTimeOffset.UtcNow, usuarioId);
        }

        Estado = EstadoTareaProduccion.Completada;
        FechaCompletado = DateTimeOffset.UtcNow;
        CompletadaPor = usuarioId;
        RegistrarActualizacion(usuarioId);
    }

    public void Omitir(string motivo, string? omitidaPorNombre = null, Guid? usuarioId = null)
    {
        if (Estado == EstadoTareaProduccion.Completada || Estado == EstadoTareaProduccion.NoRequerida)
        {
            throw new DomainException("La tarea ya fue cerrada y no puede omitirse.");
        }

        var sesionActiva = _sesiones.FirstOrDefault(s => s.Fin == null);
        if (sesionActiva is not null)
        {
            sesionActiva.Finalizar(DateTimeOffset.UtcNow, usuarioId);
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new DomainException("Debes indicar el motivo para omitir la actividad.");
        }

        Estado = EstadoTareaProduccion.NoRequerida;
        MotivoOmision = motivo.Trim();
        OmitidaPor = usuarioId;
        OmitidaPorNombre = string.IsNullOrWhiteSpace(omitidaPorNombre)
            ? null
            : omitidaPorNombre.Trim();
        FechaOmision = DateTimeOffset.UtcNow;
        RegistrarActualizacion(usuarioId);
    }

    public int ObtenerMinutosEfectivosTotales() =>
        _sesiones.Where(s => s.MinutosEfectivos.HasValue).Sum(s => s.MinutosEfectivos!.Value);

    public bool TieneSesionActiva() => _sesiones.Any(s => s.Fin == null);

    public void Reabrir(Guid? usuarioId = null)
    {
        if (Estado != EstadoTareaProduccion.Completada && Estado != EstadoTareaProduccion.NoRequerida)
        {
            throw new DomainException("Solo se puede reabrir una tarea previamente completada u omitida.");
        }

        Estado = _sesiones.Count > 0
            ? EstadoTareaProduccion.Pausada
            : EstadoTareaProduccion.Disponible;
        FechaCompletado = null;
        CompletadaPor = null;
        MotivoOmision = null;
        OmitidaPor = null;
        OmitidaPorNombre = null;
        FechaOmision = null;
        RegistrarActualizacion(usuarioId);
    }

    public void RevertirABloqueada(Guid? usuarioId = null)
    {
        var sesionActiva = _sesiones.FirstOrDefault(s => s.Fin == null);
        if (sesionActiva is not null)
        {
            sesionActiva.Finalizar(DateTimeOffset.UtcNow, usuarioId);
        }

        Estado = EstadoTareaProduccion.Bloqueada;
        FechaCompletado = null;
        CompletadaPor = null;
        RegistrarActualizacion(usuarioId);
    }
}
