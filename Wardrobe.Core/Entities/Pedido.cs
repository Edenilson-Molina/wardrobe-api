using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class Pedido : BaseEntity
{
    public string Correlativo { get; private set; } = string.Empty;
    public Guid? CotizacionId { get; private set; }
    public Guid ClienteId { get; private set; }
    public Cliente Cliente { get; private set; } = null!;
    public EstadoPedido Estado { get; private set; } = EstadoPedido.Confirmado;
    public DateTimeOffset FechaPrometida { get; private set; }
    public DateTimeOffset? FechaEstimada { get; private set; }
    public decimal AnticipoAcordado { get; private set; }
    public decimal TotalAcordado { get; private set; }
    public string? Observaciones { get; private set; }

    public IReadOnlyCollection<PedidoPrenda> Prendas => _prendas.AsReadOnly();
    private readonly List<PedidoPrenda> _prendas = new();

    public IReadOnlyCollection<PedidoObservacion> NotasSeguimiento => _notasSeguimiento.AsReadOnly();
    private readonly List<PedidoObservacion> _notasSeguimiento = new();

    private Pedido() { }

    public Pedido(
        string correlativo,
        Guid clienteId,
        DateTimeOffset fechaPrometida,
        DateTimeOffset? fechaEstimada = null,
        decimal anticipoAcordado = 0m,
        Guid? cotizacionId = null,
        string? observaciones = null,
        Guid? usuarioId = null)
    {
        if (string.IsNullOrWhiteSpace(correlativo))
        {
            throw new DomainException("El correlativo del pedido es obligatorio.");
        }

        if (anticipoAcordado < 0)
        {
            throw new DomainException("El anticipo acordado no puede ser negativo.");
        }

        Correlativo = correlativo.Trim().ToUpperInvariant();
        ClienteId = clienteId;
        CotizacionId = cotizacionId;
        FechaPrometida = fechaPrometida;
        FechaEstimada = fechaEstimada;
        AnticipoAcordado = decimal.Round(anticipoAcordado, 2, MidpointRounding.AwayFromZero);
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        Estado = EstadoPedido.Confirmado;
        RegistrarCreacion(usuarioId);
    }

    public PedidoPrenda AgregarPrendaSnapshot(
        Guid destinatarioId,
        Guid tipoPrendaId,
        string nombreTipoPrendaSnapshot,
        string nombreDestinatarioSnapshot,
        ComplejidadDiseno complejidad,
        bool telaPorCliente,
        decimal precioManoObraAcordado,
        decimal cargoMaterialesAcordado,
        string? medidasSnapshotJson,
        string? notas = null,
        Guid? usuarioId = null)
    {
        var prenda = new PedidoPrenda(
            Id,
            destinatarioId,
            tipoPrendaId,
            nombreTipoPrendaSnapshot,
            nombreDestinatarioSnapshot,
            complejidad,
            telaPorCliente,
            precioManoObraAcordado,
            cargoMaterialesAcordado,
            medidasSnapshotJson,
            notas,
            usuarioId);

        _prendas.Add(prenda);
        TotalAcordado = decimal.Round(
            _prendas.Sum(p => p.PrecioTotalAcordado),
            2,
            MidpointRounding.AwayFromZero);

        if (AnticipoAcordado > TotalAcordado)
        {
            throw new DomainException("El anticipo acordado no puede superar el total del pedido.");
        }

        RegistrarActualizacion(usuarioId);
        return prenda;
    }

    public PedidoObservacion AgregarObservacionSeguimiento(
        string contenido,
        string? autorNombre = null,
        Guid? usuarioId = null)
    {
        var nota = new PedidoObservacion(Id, contenido, autorNombre, usuarioId);
        _notasSeguimiento.Add(nota);
        RegistrarActualizacion(usuarioId);
        return nota;
    }

    public static DateTimeOffset CalcularFechaMinimaEntrega(DateTimeOffset desdeUtc, int diasHabilesMinimos = 3)
    {
        var cursor = desdeUtc;
        var contados = 0;

        while (contados < diasHabilesMinimos)
        {
            cursor = cursor.AddDays(1);
            if (cursor.DayOfWeek != DayOfWeek.Sunday)
            {
                contados++;
            }
        }

        return cursor;
    }
}
