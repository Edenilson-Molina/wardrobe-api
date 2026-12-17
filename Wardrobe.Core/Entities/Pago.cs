using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class Pago : BaseEntity
{
    public Guid PedidoId { get; private set; }
    public Pedido Pedido { get; private set; } = null!;
    public decimal Monto { get; private set; }
    public TipoPago Tipo { get; private set; }
    public MetodoPago Metodo { get; private set; }
    public EstadoPago Estado { get; private set; } = EstadoPago.Confirmado;
    public DateTimeOffset FechaPago { get; private set; }
    public string? Referencia { get; private set; }
    public string? Observaciones { get; private set; }
    public string? RegistradoPorNombre { get; private set; }

    public DateTimeOffset? FechaAnulacion { get; private set; }
    public Guid? AnuladoPor { get; private set; }
    public string? AnuladoPorNombre { get; private set; }
    public string? MotivoAnulacion { get; private set; }

    private Pago() { }

    public Pago(
        Guid pedidoId,
        decimal monto,
        TipoPago tipo,
        MetodoPago metodo,
        DateTimeOffset? fechaPago = null,
        string? referencia = null,
        string? observaciones = null,
        string? registradoPorNombre = null,
        Guid? usuarioId = null)
    {
        if (monto <= 0)
        {
            throw new DomainException("El monto del pago debe ser mayor a cero.");
        }

        PedidoId = pedidoId;
        Monto = decimal.Round(monto, 2, MidpointRounding.AwayFromZero);
        Tipo = tipo;
        Metodo = metodo;
        Estado = EstadoPago.Confirmado;
        FechaPago = fechaPago ?? DateTimeOffset.UtcNow;
        Referencia = string.IsNullOrWhiteSpace(referencia) ? null : referencia.Trim();
        Observaciones = string.IsNullOrWhiteSpace(observaciones) ? null : observaciones.Trim();
        RegistradoPorNombre = string.IsNullOrWhiteSpace(registradoPorNombre)
            ? null
            : registradoPorNombre.Trim();
        RegistrarCreacion(usuarioId);
    }

    public void Anular(string motivo, string? anuladoPorNombre = null, Guid? usuarioId = null)
    {
        if (Estado == EstadoPago.Anulado)
        {
            throw new DomainException("El pago ya se encuentra anulado.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new DomainException("Debes indicar el motivo de la anulación.");
        }

        Estado = EstadoPago.Anulado;
        MotivoAnulacion = motivo.Trim();
        FechaAnulacion = DateTimeOffset.UtcNow;
        AnuladoPor = usuarioId;
        AnuladoPorNombre = string.IsNullOrWhiteSpace(anuladoPorNombre)
            ? null
            : anuladoPorNombre.Trim();
        RegistrarActualizacion(usuarioId);
    }
}
