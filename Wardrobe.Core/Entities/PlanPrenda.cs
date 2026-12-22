using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class PlanPrenda : BaseEntity
{
    public Guid PlanProduccionId { get; private set; }
    public PlanProduccion PlanProduccion { get; private set; } = null!;
    public Guid PedidoPrendaId { get; private set; }
    public PedidoPrenda PedidoPrenda { get; private set; } = null!;
    public int PuntosAsignados { get; private set; }
    public int Prioridad { get; private set; }

    private PlanPrenda() { }

    public PlanPrenda(
        Guid planProduccionId,
        Guid pedidoPrendaId,
        int puntosAsignados,
        int prioridad,
        Guid? usuarioId = null)
    {
        if (planProduccionId == Guid.Empty || pedidoPrendaId == Guid.Empty)
        {
            throw new DomainException("El plan y la prenda son obligatorios.");
        }

        if (puntosAsignados <= 0)
        {
            throw new DomainException("Los puntos asignados deben ser mayores a 0.");
        }

        PlanProduccionId = planProduccionId;
        PedidoPrendaId = pedidoPrendaId;
        PuntosAsignados = puntosAsignados;
        Prioridad = prioridad;
        RegistrarCreacion(usuarioId);
    }

    public void ActualizarPrioridad(int prioridad, Guid? usuarioId = null)
    {
        Prioridad = prioridad;
        RegistrarActualizacion(usuarioId);
    }
}
