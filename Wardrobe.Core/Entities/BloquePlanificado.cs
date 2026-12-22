using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class BloquePlanificado : BaseEntity
{
    public Guid PlanProduccionId { get; private set; }
    public PlanProduccion PlanProduccion { get; private set; } = null!;
    public Guid TareaProduccionId { get; private set; }
    public TareaProduccion TareaProduccion { get; private set; } = null!;
    public DateOnly Fecha { get; private set; }
    public int MinutosPlanificados { get; private set; }
    public EstadoBloquePlanificado Estado { get; private set; } = EstadoBloquePlanificado.Pendiente;
    public string? Notas { get; private set; }

    private BloquePlanificado() { }

    public BloquePlanificado(
        Guid planProduccionId,
        Guid tareaProduccionId,
        DateOnly fecha,
        int minutosPlanificados,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (planProduccionId == Guid.Empty || tareaProduccionId == Guid.Empty)
        {
            throw new DomainException("El bloque debe asociarse a un plan y una tarea válidos.");
        }

        if (minutosPlanificados <= 0)
        {
            throw new DomainException("Los minutos planificados deben ser mayores a 0.");
        }

        PlanProduccionId = planProduccionId;
        TareaProduccionId = tareaProduccionId;
        Fecha = fecha;
        MinutosPlanificados = minutosPlanificados;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        Estado = EstadoBloquePlanificado.Pendiente;
        RegistrarCreacion(usuarioId);
    }

    public void Reprogramar(DateOnly nuevaFecha, int minutosPlanificados, string? notas, Guid? usuarioId = null)
    {
        if (minutosPlanificados <= 0)
        {
            throw new DomainException("Los minutos planificados deben ser mayores a 0.");
        }

        Fecha = nuevaFecha;
        MinutosPlanificados = minutosPlanificados;
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        if (Estado == EstadoBloquePlanificado.Pendiente)
        {
            Estado = EstadoBloquePlanificado.Reprogramado;
        }
        RegistrarActualizacion(usuarioId);
    }

    public void CambiarEstado(EstadoBloquePlanificado estado, string? notas = null, Guid? usuarioId = null)
    {
        Estado = estado;
        if (notas is not null)
        {
            Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        }
        RegistrarActualizacion(usuarioId);
    }
}
