using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class PedidoObservacion : BaseEntity
{
    public Guid PedidoId { get; private set; }
    public string Contenido { get; private set; } = string.Empty;
    public string? AutorNombre { get; private set; }

    private PedidoObservacion() { }

    public PedidoObservacion(
        Guid pedidoId,
        string contenido,
        string? autorNombre = null,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(contenido))
        {
            throw new DomainException("El contenido de la observación es obligatorio.");
        }

        var limpio = contenido.Trim();
        if (limpio.Length > 600)
        {
            throw new DomainException("La observación no puede superar 600 caracteres.");
        }

        PedidoId = pedidoId;
        Contenido = limpio;
        AutorNombre = string.IsNullOrWhiteSpace(autorNombre) ? null : autorNombre.Trim();
        RegistrarCreacion(usuarioId);
    }
}
