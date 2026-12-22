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
    public DateTimeOffset? FechaEntregaReal { get; private set; }
    public Guid? EntregadoPorUsuarioId { get; private set; }
    public string? EntregadoPorNombre { get; private set; }
    public string? RecibidoPorNombre { get; private set; }
    public string? NotasEntrega { get; private set; }

    public IReadOnlyCollection<PedidoPrenda> Prendas => _prendas.AsReadOnly();
    private readonly List<PedidoPrenda> _prendas = new();

    public IReadOnlyCollection<PedidoObservacion> NotasSeguimiento => _notasSeguimiento.AsReadOnly();
    private readonly List<PedidoObservacion> _notasSeguimiento = new();

    public IReadOnlyCollection<Pago> Pagos => _pagos.AsReadOnly();
    private readonly List<Pago> _pagos = new();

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

        RegistrarActualizacion(usuarioId);
        return prenda;
    }

    public void ValidarAnticipoAcordado()
    {
        if (AnticipoAcordado > TotalAcordado)
        {
            throw new DomainException("El anticipo acordado no puede superar el total del pedido.");
        }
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

    public decimal CalcularTotalPagado() =>
        decimal.Round(
            _pagos.Where(p => p.Estado == EstadoPago.Confirmado).Sum(p => p.Monto),
            2,
            MidpointRounding.AwayFromZero);

    public decimal CalcularSaldoPendiente()
    {
        var pendiente = TotalAcordado - CalcularTotalPagado();
        return pendiente > 0m ? decimal.Round(pendiente, 2, MidpointRounding.AwayFromZero) : 0m;
    }

    public bool PuedeIniciarProduccion(bool clientePermitirSinAnticipo)
    {
        if (Estado != EstadoPedido.Confirmado)
        {
            return false;
        }

        if (clientePermitirSinAnticipo)
        {
            return true;
        }

        var totalPagado = CalcularTotalPagado();
        if (AnticipoAcordado > 0m)
        {
            return totalPagado >= AnticipoAcordado;
        }

        return totalPagado > 0m;
    }

    public void HabilitarProduccion(bool clientePermitirSinAnticipo, Guid? usuarioId = null)
    {
        if (Estado != EstadoPedido.Confirmado)
        {
            throw new DomainException("Solo los pedidos confirmados pueden habilitarse a producción.");
        }

        if (!PuedeIniciarProduccion(clientePermitirSinAnticipo))
        {
            throw new DomainException(
                "El pedido requiere cubrir el anticipo acordado o contar con autorización para iniciar sin anticipo.");
        }

        Estado = EstadoPedido.EnProduccion;
        RegistrarActualizacion(usuarioId);
    }

    public void RecalcularEstadoDesdePrendas(Guid? usuarioId = null)
    {
        if (Estado != EstadoPedido.EnProduccion && Estado != EstadoPedido.Terminado)
        {
            return;
        }

        if (_prendas.Count > 0 && _prendas.All(p => p.Estado == EstadoPrendaPedido.Terminada))
        {
            Estado = EstadoPedido.Terminado;
        }
        else
        {
            Estado = EstadoPedido.EnProduccion;
        }

        RegistrarActualizacion(usuarioId);
    }

    public bool PuedeEntregarse() =>
        Estado == EstadoPedido.Terminado &&
        _prendas.Count > 0 &&
        _prendas.All(p => p.Estado == EstadoPrendaPedido.Terminada) &&
        CalcularSaldoPendiente() <= 0m;

    public void RegistrarEntrega(
        string? recibidoPorNombre = null,
        string? notasEntrega = null,
        string? entregadoPorNombre = null,
        Guid? usuarioId = null)
    {
        if (Estado == EstadoPedido.Entregado)
        {
            throw new DomainException("El pedido ya fue entregado anteriormente.");
        }

        if (Estado != EstadoPedido.Terminado)
        {
            throw new DomainException("Solo los pedidos terminados pueden entregarse.");
        }

        if (_prendas.Count == 0 || _prendas.Any(p => p.Estado != EstadoPrendaPedido.Terminada))
        {
            throw new DomainException("Todas las prendas del pedido deben estar terminadas antes de registrar la entrega.");
        }

        if (CalcularSaldoPendiente() > 0m)
        {
            throw new DomainException("El pedido tiene saldo pendiente por pagar; liquida el total antes de entregar.");
        }

        Estado = EstadoPedido.Entregado;
        FechaEntregaReal = DateTimeOffset.UtcNow;
        EntregadoPorUsuarioId = usuarioId;
        EntregadoPorNombre = string.IsNullOrWhiteSpace(entregadoPorNombre) ? null : entregadoPorNombre.Trim();
        RecibidoPorNombre = string.IsNullOrWhiteSpace(recibidoPorNombre) ? null : recibidoPorNombre.Trim();
        NotasEntrega = string.IsNullOrWhiteSpace(notasEntrega) ? null : notasEntrega.Trim();
        RegistrarActualizacion(usuarioId);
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
