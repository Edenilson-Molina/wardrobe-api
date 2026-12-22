using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class PlanProduccion : BaseEntity
{
    public DateOnly SemanaInicio { get; private set; }
    public DateOnly SemanaFin { get; private set; }
    public int CapacidadPuntos { get; private set; }
    public int MetaPrendas { get; private set; }
    public EstadoPlanProduccion Estado { get; private set; } = EstadoPlanProduccion.Borrador;
    public string? Notas { get; private set; }
    public DateTimeOffset? FechaConfirmacion { get; private set; }
    public Guid? ConfirmadoPor { get; private set; }

    public IReadOnlyCollection<PlanPrenda> Prendas => _prendas.AsReadOnly();
    private readonly List<PlanPrenda> _prendas = new();

    public IReadOnlyCollection<BloquePlanificado> Bloques => _bloques.AsReadOnly();
    private readonly List<BloquePlanificado> _bloques = new();

    private PlanProduccion() { }

    public PlanProduccion(
        DateOnly semanaInicio,
        DateOnly semanaFin,
        int capacidadPuntos,
        int metaPrendas,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (semanaFin < semanaInicio)
        {
            throw new DomainException("La fecha de fin de semana debe ser posterior o igual al inicio.");
        }

        if (capacidadPuntos <= 0 || metaPrendas <= 0)
        {
            throw new DomainException("La capacidad de puntos y la meta de prendas deben ser mayores a 0.");
        }

        SemanaInicio = semanaInicio;
        SemanaFin = semanaFin;
        CapacidadPuntos = capacidadPuntos;
        MetaPrendas = metaPrendas;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        Estado = EstadoPlanProduccion.Borrador;
        RegistrarCreacion(usuarioId);
    }

    public PlanPrenda AgregarPrenda(
        Guid pedidoPrendaId,
        int puntosAsignados,
        int prioridad,
        Guid? usuarioId = null)
    {
        if (Estado != EstadoPlanProduccion.Borrador)
        {
            throw new DomainException("Solo puedes modificar prendas mientras el plan está en borrador.");
        }

        var existente = _prendas.FirstOrDefault(p => p.PedidoPrendaId == pedidoPrendaId);
        if (existente is not null)
        {
            return existente;
        }

        var item = new PlanPrenda(Id, pedidoPrendaId, puntosAsignados, prioridad, usuarioId);
        _prendas.Add(item);
        RegistrarActualizacion(usuarioId);
        return item;
    }

    public BloquePlanificado AgregarBloque(
        Guid tareaProduccionId,
        DateOnly fecha,
        int minutosPlanificados,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (Estado == EstadoPlanProduccion.Cerrado)
        {
            throw new DomainException("No puedes agregar bloques a un plan cerrado.");
        }

        if (fecha < SemanaInicio || fecha > SemanaFin)
        {
            throw new DomainException("La fecha del bloque debe estar dentro de la semana planificada.");
        }

        var bloque = new BloquePlanificado(Id, tareaProduccionId, fecha, minutosPlanificados, notas, usuarioId);
        _bloques.Add(bloque);
        RegistrarActualizacion(usuarioId);
        return bloque;
    }

    public void ActualizarParametros(int capacidadPuntos, int metaPrendas, string? notas, Guid? usuarioId = null)
    {
        if (Estado != EstadoPlanProduccion.Borrador)
        {
            throw new DomainException("Solo puedes ajustar capacidad o meta mientras el plan está en borrador.");
        }

        if (capacidadPuntos <= 0 || metaPrendas <= 0)
        {
            throw new DomainException("La capacidad de puntos y la meta de prendas deben ser mayores a 0.");
        }

        CapacidadPuntos = capacidadPuntos;
        MetaPrendas = metaPrendas;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarActualizacion(usuarioId);
    }

    public void LimpiarBorrador(Guid? usuarioId = null)
    {
        if (Estado != EstadoPlanProduccion.Borrador)
        {
            throw new DomainException("Solo un plan en borrador puede regenerarse.");
        }

        _bloques.Clear();
        _prendas.Clear();
        RegistrarActualizacion(usuarioId);
    }

    public void Confirmar(Guid? usuarioId = null)
    {
        if (Estado != EstadoPlanProduccion.Borrador)
        {
            throw new DomainException("Solo un plan en borrador puede confirmarse.");
        }

        if (_bloques.Count == 0)
        {
            throw new DomainException("El plan debe tener al menos un bloque planificado antes de confirmarse.");
        }

        Estado = EstadoPlanProduccion.Confirmado;
        FechaConfirmacion = DateTimeOffset.UtcNow;
        ConfirmadoPor = usuarioId;
        RegistrarActualizacion(usuarioId);
    }

    public void Cerrar(Guid? usuarioId = null)
    {
        if (Estado != EstadoPlanProduccion.Confirmado)
        {
            throw new DomainException("Solo un plan confirmado puede cerrarse.");
        }

        Estado = EstadoPlanProduccion.Cerrado;
        RegistrarActualizacion(usuarioId);
    }
}
