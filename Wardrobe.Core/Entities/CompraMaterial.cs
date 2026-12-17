using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class CompraMaterial : BaseEntity
{
    public string Proveedor { get; private set; } = string.Empty;
    public string? NumeroComprobante { get; private set; }
    public DateTimeOffset FechaCompra { get; private set; }
    public decimal TotalReal { get; private set; }
    public string? Observaciones { get; private set; }

    public IReadOnlyCollection<CompraMaterialDetalle> Detalles => _detalles.AsReadOnly();
    private readonly List<CompraMaterialDetalle> _detalles = new();

    private CompraMaterial() { }

    public CompraMaterial(
        string proveedor,
        DateTimeOffset? fechaCompra = null,
        string? numeroComprobante = null,
        string? observaciones = null,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(proveedor))
        {
            throw new DomainException("El proveedor de la compra es obligatorio.");
        }

        Proveedor = proveedor.Trim();
        FechaCompra = fechaCompra ?? DateTimeOffset.UtcNow;
        NumeroComprobante = string.IsNullOrWhiteSpace(numeroComprobante)
            ? null
            : numeroComprobante.Trim();
        Observaciones = string.IsNullOrWhiteSpace(observaciones)
            ? null
            : observaciones.Trim();
        RegistrarCreacion(usuarioId);
    }

    public CompraMaterialDetalle AgregarDetalle(
        string nombreMaterial,
        string unidad,
        decimal cantidad,
        decimal costoUnitarioReal,
        Guid? usuarioId = null)
    {
        var detalle = new CompraMaterialDetalle(
            Id,
            nombreMaterial,
            unidad,
            cantidad,
            costoUnitarioReal,
            usuarioId);

        _detalles.Add(detalle);
        TotalReal = decimal.Round(
            _detalles.Sum(d => d.SubtotalReal),
            2,
            MidpointRounding.AwayFromZero);

        RegistrarActualizacion(usuarioId);
        return detalle;
    }
}
