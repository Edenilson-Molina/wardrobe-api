using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class AsignacionMaterial : BaseEntity
{
    public Guid CompraMaterialDetalleId { get; private set; }
    public CompraMaterialDetalle CompraMaterialDetalle { get; private set; } = null!;
    public Guid PedidoPrendaId { get; private set; }
    public PedidoPrenda PedidoPrenda { get; private set; } = null!;
    public decimal CantidadAsignada { get; private set; }
    public decimal CostoRealAsignado { get; private set; }
    public decimal CargoCliente { get; private set; }
    public string? Notas { get; private set; }

    private AsignacionMaterial() { }

    public AsignacionMaterial(
        Guid compraMaterialDetalleId,
        Guid pedidoPrendaId,
        decimal cantidadAsignada,
        decimal costoRealAsignado,
        decimal cargoCliente,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (cantidadAsignada <= 0)
        {
            throw new DomainException("La cantidad asignada debe ser mayor a cero.");
        }

        if (costoRealAsignado < 0)
        {
            throw new DomainException("El costo real asignado no puede ser negativo.");
        }

        if (cargoCliente < 0)
        {
            throw new DomainException("El cargo al cliente no puede ser negativo.");
        }

        CompraMaterialDetalleId = compraMaterialDetalleId;
        PedidoPrendaId = pedidoPrendaId;
        CantidadAsignada = decimal.Round(cantidadAsignada, 2, MidpointRounding.AwayFromZero);
        CostoRealAsignado = decimal.Round(costoRealAsignado, 2, MidpointRounding.AwayFromZero);
        CargoCliente = decimal.Round(cargoCliente, 2, MidpointRounding.AwayFromZero);
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();
        RegistrarCreacion(usuarioId);
    }
}
