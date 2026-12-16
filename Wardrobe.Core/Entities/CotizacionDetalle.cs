using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class CotizacionDetalle : BaseEntity
{
    public Guid CotizacionId { get; private set; }
    public Guid DestinatarioId { get; private set; }
    public Destinatario Destinatario { get; private set; } = null!;
    public Guid TipoPrendaId { get; private set; }
    public TipoPrenda TipoPrenda { get; private set; } = null!;

    public int Cantidad { get; private set; }
    public decimal PrecioBaseUnitario { get; private set; }
    public TipoAjustePrecio TipoAjuste { get; private set; }
    public decimal ValorAjuste { get; private set; }
    public decimal PrecioUnitarioManoObra { get; private set; }
    public ComplejidadDiseno Complejidad { get; private set; }
    public bool TelaPorCliente { get; private set; }
    public decimal CostoMaterialesReal { get; private set; }
    public decimal CargoMaterialesCliente { get; private set; }
    public decimal Subtotal { get; private set; }
    public string? Notas { get; private set; }

    private CotizacionDetalle() { }

    public CotizacionDetalle(
        Guid cotizacionId,
        Guid destinatarioId,
        Guid tipoPrendaId,
        int cantidad,
        decimal precioBaseUnitario,
        TipoAjustePrecio tipoAjuste,
        decimal valorAjuste,
        ComplejidadDiseno complejidad,
        bool telaPorCliente,
        decimal costoMaterialesReal,
        decimal margenMaterialesPorcentaje,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (cantidad <= 0)
        {
            throw new DomainException("La cantidad de prendas debe ser mayor a cero.");
        }

        if (precioBaseUnitario < 0 || costoMaterialesReal < 0)
        {
            throw new DomainException("Los precios y costos no pueden ser negativos.");
        }

        CotizacionId = cotizacionId;
        DestinatarioId = destinatarioId;
        TipoPrendaId = tipoPrendaId;
        Cantidad = cantidad;
        PrecioBaseUnitario = decimal.Round(precioBaseUnitario, 2, MidpointRounding.AwayFromZero);
        TipoAjuste = tipoAjuste;
        ValorAjuste = decimal.Round(valorAjuste, 2, MidpointRounding.AwayFromZero);
        Complejidad = complejidad;
        TelaPorCliente = telaPorCliente;
        CostoMaterialesReal = decimal.Round(costoMaterialesReal, 2, MidpointRounding.AwayFromZero);
        Notas = string.IsNullOrWhiteSpace(notas) ? null : notas.Trim();

        PrecioUnitarioManoObra = CalcularManoObraUnitaria(PrecioBaseUnitario, TipoAjuste, ValorAjuste);
        CargoMaterialesCliente = decimal.Round(
            CostoMaterialesReal * (1m + (margenMaterialesPorcentaje / 100m)),
            2,
            MidpointRounding.AwayFromZero);
        Subtotal = decimal.Round(
            (PrecioUnitarioManoObra * Cantidad) + CargoMaterialesCliente,
            2,
            MidpointRounding.AwayFromZero);

        RegistrarCreacion(usuarioId);
    }

    private static decimal CalcularManoObraUnitaria(
        decimal precioBase,
        TipoAjustePrecio tipoAjuste,
        decimal valorAjuste)
    {
        var resultado = tipoAjuste switch
        {
            TipoAjustePrecio.Fijo => precioBase + valorAjuste,
            TipoAjustePrecio.Porcentual => precioBase * (1m + (valorAjuste / 100m)),
            _ => precioBase
        };

        if (resultado < 0)
        {
            throw new DomainException("El precio ajustado de mano de obra no puede ser negativo.");
        }

        return decimal.Round(resultado, 2, MidpointRounding.AwayFromZero);
    }
}
