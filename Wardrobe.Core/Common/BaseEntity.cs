namespace Wardrobe.Core.Common;

/// <summary>
/// Entidad base con identificador único y trazabilidad de creación y modificación.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset FechaCreacion { get; protected set; } = DateTimeOffset.UtcNow;
    public Guid? CreadoPor { get; protected set; }
    public DateTimeOffset? FechaActualizacion { get; protected set; }
    public Guid? ActualizadoPor { get; protected set; }

    public void RegistrarCreacion(Guid? usuarioId = null)
    {
        FechaCreacion = DateTimeOffset.UtcNow;
        CreadoPor = usuarioId;
    }

    public void RegistrarActualizacion(Guid? usuarioId = null)
    {
        FechaActualizacion = DateTimeOffset.UtcNow;
        ActualizadoPor = usuarioId;
    }
}
