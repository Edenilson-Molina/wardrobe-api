using Wardrobe.Core.Common;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class CompraMaterialDetalle : BaseEntity
{
    public Guid CompraMaterialId { get; private set; }
    public CompraMaterial CompraMaterial { get; private set; } = null!;
    public string NombreMaterial { get; private set; } = string.Empty;
    public string Unidad { get; private set; } = string.Empty;
    public decimal Cantidad { get; private set; }
    public decimal CostoUnitarioReal { get; private set; }
    public decimal SubtotalReal { get; private set; }

    public IReadOnlyCollection<AsignacionMaterial> Asignaciones => _asignaciones.AsReadOnly();
    private readonly List<AsignacionMaterial> _asignaciones = new();

    private CompraMaterialDetalle() { }

    public CompraMaterialDetalle(
        Guid compraMaterialId,
        string nombreMaterial,
        string unidad,
        decimal cantidad,
        decimal costoUnitarioReal,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(nombreMaterial))
        {
            throw new DomainException("El nombre del material es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(unidad))
        {
            throw new DomainException("La unidad de medida del material es obligatoria.");
        }

        if (cantidad <= 0)
        {
            throw new DomainException("La cantidad adquirida debe ser mayor a cero.");
        }

        if (costoUnitarioReal < 0)
        {
            throw new DomainException("El costo unitario real no puede ser negativo.");
        }

        CompraMaterialId = compraMaterialId;
        NombreMaterial = nombreMaterial.Trim();
        Unidad = unidad.Trim();
        Cantidad = decimal.Round(cantidad, 2, MidpointRounding.AwayFromZero);
        CostoUnitarioReal = decimal.Round(costoUnitarioReal, 2, MidpointRounding.AwayFromZero);
        SubtotalReal = decimal.Round(Cantidad * CostoUnitarioReal, 2, MidpointRounding.AwayFromZero);
        RegistrarCreacion(usuarioId);
    }

    public decimal ObtenerCantidadAsignada() => _asignaciones.Sum(a => a.CantidadAsignada);

    public decimal ObtenerCantidadDisponible() => Cantidad - ObtenerCantidadAsignada();
}
