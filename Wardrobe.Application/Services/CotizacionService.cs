using System.Text.Json;
using Wardrobe.Application.Dtos.Cotizaciones;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class CotizacionService : ICotizacionService
{
    private readonly ICotizacionRepository _cotizacionRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ITipoPrendaRepository _tipoPrendaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CotizacionService(
        ICotizacionRepository cotizacionRepository,
        IPedidoRepository pedidoRepository,
        IClienteRepository clienteRepository,
        ITipoPrendaRepository tipoPrendaRepository,
        IUnitOfWork unitOfWork)
    {
        _cotizacionRepository = cotizacionRepository;
        _pedidoRepository = pedidoRepository;
        _clienteRepository = clienteRepository;
        _tipoPrendaRepository = tipoPrendaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CotizacionResumenResponse>> ListAsync(
        EstadoCotizacion? estado,
        string? query,
        CancellationToken cancellationToken = default)
    {
        var cotizaciones = await _cotizacionRepository.ListAsync(estado, query, cancellationToken);
        return cotizaciones.Select(c => new CotizacionResumenResponse(
            c.Id,
            c.Correlativo,
            c.ClienteId,
            c.Cliente.Nombre,
            c.Estado,
            c.TotalManoObra,
            c.TotalMaterialesCliente,
            c.TotalCotizado,
            c.Detalles.Count,
            c.PedidoConvertidoId,
            c.FechaCreacion,
            c.FechaVencimiento
        )).ToList();
    }

    public async Task<CotizacionCompletaResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cotizacion = await _cotizacionRepository.GetByIdWithDetallesAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cotización solicitada no existe.");

        return MapCompleta(cotizacion);
    }

    public async Task<CotizacionCompletaResponse> CreateAsync(
        CrearCotizacionRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(request.ClienteId, cancellationToken)
            ?? throw new NotFoundException("El cliente indicado no existe.");

        var destinatariosIds = cliente.Destinatarios.Select(d => d.Id).ToHashSet();
        var tiposActivos = (await _tipoPrendaRepository.GetAllActivosWithEsquemaAsync(cancellationToken))
            .ToDictionary(t => t.Id);

        var correlativo = await _cotizacionRepository.GenerateNextCorrelativoAsync(
            DateTimeOffset.UtcNow.Year,
            cancellationToken);

        var cotizacion = new Cotizacion(
            correlativo,
            cliente.Id,
            request.MargenMaterialesPorcentaje,
            request.FechaVencimiento,
            request.Observaciones,
            usuarioId);

        foreach (var item in request.Detalles)
        {
            if (!destinatariosIds.Contains(item.DestinatarioId))
            {
                throw new DomainException("Uno de los destinatarios indicados no pertenece al cliente.");
            }

            if (!tiposActivos.TryGetValue(item.TipoPrendaId, out var tipoPrenda))
            {
                throw new NotFoundException("Uno de los tipos de prenda indicados no está disponible.");
            }

            cotizacion.AgregarDetalle(
                item.DestinatarioId,
                tipoPrenda.Id,
                item.Cantidad,
                tipoPrenda.PrecioBase,
                item.TipoAjuste,
                item.ValorAjuste,
                item.Complejidad,
                item.TelaPorCliente,
                item.CostoMaterialesReal,
                item.Notas,
                usuarioId);
        }

        await _cotizacionRepository.AddAsync(cotizacion, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var creada = await _cotizacionRepository.GetByIdWithDetallesAsync(cotizacion.Id, cancellationToken)
            ?? cotizacion;

        return MapCompleta(creada);
    }

    public async Task<CotizacionCompletaResponse> CambiarEstadoAsync(
        Guid id,
        CambiarEstadoCotizacionRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cotizacion = await _cotizacionRepository.GetByIdWithDetallesAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cotización solicitada no existe.");

        cotizacion.CambiarEstado(request.Estado, usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapCompleta(cotizacion);
    }

    public async Task<PedidoDetalleResponse> ConvertirAPedidoAsync(
        Guid id,
        ConvertirCotizacionAPedidoRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cotizacion = await _cotizacionRepository.GetByIdWithDetallesAsync(id, cancellationToken)
            ?? throw new NotFoundException("La cotización solicitada no existe.");

        if (cotizacion.Estado != EstadoCotizacion.Aceptada)
        {
            throw new DomainException("Solo se pueden convertir cotizaciones en estado Aceptada.");
        }

        if (cotizacion.PedidoConvertidoId.HasValue)
        {
            throw new DomainException("Esta cotización ya fue convertida en un pedido.");
        }

        var fechaMinima = Pedido.CalcularFechaMinimaEntrega(DateTimeOffset.UtcNow, 3).Date;
        if (request.FechaPrometida.Date < fechaMinima)
        {
            throw new DomainException(
                $"La fecha prometida debe respetar un margen mínimo de 3 días hábiles (desde {fechaMinima:yyyy-MM-dd}).");
        }

        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(cotizacion.ClienteId, cancellationToken)
            ?? throw new NotFoundException("El cliente asociado no existe.");

        if (!cliente.AutorizadoSinAnticipo && request.AnticipoAcordado <= 0)
        {
            throw new DomainException(
                "El cliente no está autorizado sin anticipo; debe registrar un anticipo acordado mayor a cero.");
        }

        var correlativoPedido = await _pedidoRepository.GenerateNextCorrelativoAsync(
            DateTimeOffset.UtcNow.Year,
            cancellationToken);

        var pedido = new Pedido(
            correlativoPedido,
            cotizacion.ClienteId,
            request.FechaPrometida,
            request.FechaEstimada ?? request.FechaPrometida,
            request.AnticipoAcordado,
            cotizacion.Id,
            request.Observaciones ?? cotizacion.Observaciones,
            usuarioId);

        var destinatariosMap = cliente.Destinatarios.ToDictionary(d => d.Id);

        foreach (var detalle in cotizacion.Detalles)
        {
            destinatariosMap.TryGetValue(detalle.DestinatarioId, out var destinatario);
            var ultimaMedida = destinatario?.Medidas
                .Where(m => m.TipoPrendaId == detalle.TipoPrendaId)
                .OrderByDescending(m => m.FechaToma)
                .FirstOrDefault()
                ?? throw new DomainException(
                    $"Faltan medidas registradas para {detalle.Destinatario.Nombre} en {detalle.TipoPrenda.Nombre}. Registra sus medidas antes de confirmar el pedido.");

            var cargoMaterialPorUnidad = decimal.Round(
                detalle.CargoMaterialesCliente / detalle.Cantidad,
                2,
                MidpointRounding.AwayFromZero);

            var medidasJson = JsonSerializer.Serialize(ultimaMedida.Valores);

            for (var i = 0; i < detalle.Cantidad; i++)
            {
                var cargoMaterial = i == detalle.Cantidad - 1
                    ? detalle.CargoMaterialesCliente - (cargoMaterialPorUnidad * (detalle.Cantidad - 1))
                    : cargoMaterialPorUnidad;

                pedido.AgregarPrendaSnapshot(
                    detalle.DestinatarioId,
                    detalle.TipoPrendaId,
                    detalle.TipoPrenda.Nombre,
                    detalle.Destinatario.Nombre,
                    detalle.Complejidad,
                    detalle.TelaPorCliente,
                    detalle.PrecioUnitarioManoObra,
                    cargoMaterial,
                    medidasJson,
                    detalle.Notas,
                    usuarioId);
            }
        }

        pedido.ValidarAnticipoAcordado();
        cotizacion.MarcarConvertidaAPedido(pedido.Id, usuarioId);
        await _pedidoRepository.AddAsync(pedido, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var creado = await _pedidoRepository.GetByIdWithPrendasAsync(pedido.Id, cancellationToken)
            ?? pedido;

        return MapPedidoDetalle(creado, cliente.Nombre);
    }

    private static CotizacionCompletaResponse MapCompleta(Cotizacion c) =>
        new(
            c.Id,
            c.Correlativo,
            c.ClienteId,
            c.Cliente?.Nombre ?? string.Empty,
            c.Cliente?.AutorizadoSinAnticipo ?? false,
            c.Estado,
            c.MargenMaterialesPorcentaje,
            c.TotalManoObra,
            c.TotalMaterialesCliente,
            c.TotalCotizado,
            c.FechaVencimiento,
            c.Observaciones,
            c.PedidoConvertidoId,
            c.FechaCreacion,
            c.Detalles.Select(d => new CotizacionDetalleItemResponse(
                d.Id,
                d.DestinatarioId,
                d.Destinatario?.Nombre ?? string.Empty,
                d.TipoPrendaId,
                d.TipoPrenda?.Nombre ?? string.Empty,
                d.Cantidad,
                d.PrecioBaseUnitario,
                d.TipoAjuste,
                d.ValorAjuste,
                d.PrecioUnitarioManoObra,
                d.Complejidad,
                d.TelaPorCliente,
                d.CostoMaterialesReal,
                d.CargoMaterialesCliente,
                d.Subtotal,
                d.Notas
            )).ToList()
        );

    internal static PedidoDetalleResponse MapPedidoDetalle(Pedido p, string? clienteNombreFallback = null) =>
        new(
            p.Id,
            p.Correlativo,
            p.CotizacionId,
            p.ClienteId,
            p.Cliente?.Nombre ?? clienteNombreFallback ?? string.Empty,
            p.Estado,
            p.FechaPrometida,
            p.FechaEstimada,
            p.AnticipoAcordado,
            p.TotalAcordado,
            p.Observaciones,
            p.FechaCreacion,
            p.Prendas.Select(pp => new PedidoPrendaResponse(
                pp.Id,
                pp.DestinatarioId,
                pp.NombreDestinatarioSnapshot,
                pp.TipoPrendaId,
                pp.NombreTipoPrendaSnapshot,
                pp.Estado,
                pp.Complejidad,
                pp.TelaPorCliente,
                pp.PrecioManoObraAcordado,
                pp.CargoMaterialesAcordado,
                pp.PrecioTotalAcordado,
                string.IsNullOrWhiteSpace(pp.MedidasSnapshotJson)
                    ? null
                    : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(pp.MedidasSnapshotJson),
                pp.Notas
            )).ToList(),
            p.NotasSeguimiento
                .OrderByDescending(n => n.FechaCreacion)
                .Select(n => new PedidoObservacionResponse(
                    n.Id,
                    n.Contenido,
                    n.AutorNombre,
                    n.FechaCreacion
                ))
                .ToList(),
            p.CalcularTotalPagado(),
            p.CalcularSaldoPendiente(),
            p.Cliente?.AutorizadoSinAnticipo ?? false,
            p.PuedeIniciarProduccion(p.Cliente?.AutorizadoSinAnticipo ?? false),
            p.PuedeEntregarse(),
            p.FechaEntregaReal,
            p.EntregadoPorNombre,
            p.RecibidoPorNombre,
            p.NotasEntrega,
            p.Cliente?.Telefono
        );
}
