using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class DisponibilidadEtapa : BaseEntity
{
    public ActividadProduccion Actividad { get; private set; }
    public DayOfWeek DiaSemana { get; private set; }
    public int MinutosDisponibles { get; private set; }
    public bool Activa { get; private set; } = true;

    private DisponibilidadEtapa() { }

    public DisponibilidadEtapa(
        ActividadProduccion actividad,
        DayOfWeek diaSemana,
        int minutosDisponibles,
        bool activa = true,
        Guid? usuarioId = null)
    {
        if (minutosDisponibles < 0)
        {
            throw new DomainException("Los minutos disponibles no pueden ser negativos.");
        }

        Actividad = actividad;
        DiaSemana = diaSemana;
        MinutosDisponibles = minutosDisponibles;
        Activa = activa;
        RegistrarCreacion(usuarioId);
    }

    public void Actualizar(int minutosDisponibles, bool activa, Guid? usuarioId = null)
    {
        if (minutosDisponibles < 0)
        {
            throw new DomainException("Los minutos disponibles no pueden ser negativos.");
        }

        MinutosDisponibles = minutosDisponibles;
        Activa = activa;
        RegistrarActualizacion(usuarioId);
    }
}
