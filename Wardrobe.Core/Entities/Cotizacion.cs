using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class Cotizacion : BaseEntity
{
    public string Correlativo { get; private set; } = string.Empty;
    public Guid ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public EstadoCotizacion Estado { get; private set; } = EstadoCotizacion.Borrador;
    public DateTimeOffset? FechaVencimiento { get; private set; }
    public decimal MargenMaterialesPorcentaje { get; private set; }
    public decimal TotalManoObra { get; private set; }
    public decimal TotalMaterialesCliente { get; private set; }
    public decimal TotalCotizado { get; private set; }
    public string? Observaciones { get; private set; }
    public Guid? PedidoConvertidoId { get; private set; }

    public IReadOnlyCollection<CotizacionDetalle> Detalles => _detalles.AsReadOnly();
    private readonly List<CotizacionDetalle> _detalles = new();

    private Cotizacion() { }

    public Cotizacion(
        string correlativo,
        Guid clienteId,
        decimal margenMaterialesPorcentaje,
        DateTimeOffset? fechaVencimiento = null,
        string? observaciones = null,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(correlativo))
        {
            throw new DomainException("El correlativo de la cotización es obligatorio.");
        }

        if (margenMaterialesPorcentaje < 0)
        {
            throw new DomainException("El margen sobre materiales no puede ser negativo.");
        }

        Correlativo = correlativo.Trim().ToUpperInvariant();
        ClienteId = clienteId;
        MargenMaterialesPorcentaje = decimal.Round(margenMaterialesPorcentaje, 2, MidpointRounding.AwayFromZero);
        FechaVencimiento = fechaVencimiento;
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        Estado = EstadoCotizacion.Borrador;
        RegistrarCreacion(usuarioId);
    }

    public CotizacionDetalle AgregarDetalle(
        Guid destinatarioId,
        Guid tipoPrendaId,
        int cantidad,
        decimal precioBaseUnitario,
        TipoAjustePrecio tipoAjuste,
        decimal valorAjuste,
        ComplejidadDiseno complejidad,
        bool telaPorCliente,
        decimal costoMaterialesReal,
        string? notas = null,
        Guid? usuarioId = null)
    {
        if (Estado is EstadoCotizacion.Aceptada or EstadoCotizacion.Rechazada or EstadoCotizacion.Vencida)
        {
            throw new DomainException("No se pueden agregar prendas a una cotización cerrada.");
        }

        var detalle = new CotizacionDetalle(
            Id,
            destinatarioId,
            tipoPrendaId,
            cantidad,
            precioBaseUnitario,
            tipoAjuste,
            valorAjuste,
            complejidad,
            telaPorCliente,
            costoMaterialesReal,
            MargenMaterialesPorcentaje,
            notas,
            usuarioId);

        _detalles.Add(detalle);
        RecalcularTotales(usuarioId);
        return detalle;
    }

    public void CambiarEstado(EstadoCotizacion nuevoEstado, Guid? usuarioId = null)
    {
        if (PedidoConvertidoId.HasValue)
        {
            throw new DomainException("La cotización ya fue convertida en pedido y no puede cambiar de estado.");
        }

        if (Estado == nuevoEstado)
        {
            return;
        }

        Estado = nuevoEstado;
        RegistrarActualizacion(usuarioId);
    }

    public void MarcarConvertidaAPedido(Guid pedidoId, Guid? usuarioId = null)
    {
        if (Estado != EstadoCotizacion.Aceptada)
        {
            throw new DomainException("Solo una cotización aceptada puede convertirse en pedido.");
        }

        if (PedidoConvertidoId.HasValue)
        {
            throw new DomainException("Esta cotización ya fue convertida en pedido.");
        }

        PedidoConvertidoId = pedidoId;
        RegistrarActualizacion(usuarioId);
    }

    public void RecalcularTotales(Guid? usuarioId = null)
    {
        TotalManoObra = decimal.Round(
            _detalles.Sum(d => d.PrecioUnitarioManoObra * d.Cantidad),
            2,
            MidpointRounding.AwayFromZero);

        TotalMaterialesCliente = decimal.Round(
            _detalles.Sum(d => d.CargoMaterialesCliente),
            2,
            MidpointRounding.AwayFromZero);

        TotalCotizado = decimal.Round(
            TotalManoObra + TotalMaterialesCliente,
            2,
            MidpointRounding.AwayFromZero);

        RegistrarActualizacion(usuarioId);
    }
}
