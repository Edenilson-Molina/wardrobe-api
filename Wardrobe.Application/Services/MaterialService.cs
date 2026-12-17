using Wardrobe.Application.Dtos.Materiales;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class MaterialService : IMaterialService
{
    private readonly IMaterialRepository _materialRepository;
    private readonly IPedidoRepository _pedidoRepository;
    private readonly IUnitOfWork _unitOfWork;

    public MaterialService(
        IMaterialRepository materialRepository,
        IPedidoRepository pedidoRepository,
        IUnitOfWork unitOfWork)
    {
        _materialRepository = materialRepository;
        _pedidoRepository = pedidoRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CompraMaterialResponse>> ListComprasAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        var compras = await _materialRepository.ListComprasAsync(query, cancellationToken);
        return compras.Select(MapCompra).ToList();
    }

    public async Task<CompraMaterialResponse> GetCompraByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var compra = await _materialRepository.GetCompraByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("La compra de materiales solicitada no existe.");

        return MapCompra(compra);
    }

    public async Task<CompraMaterialResponse> RegistrarCompraAsync(
        RegistrarCompraMaterialRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var compra = new CompraMaterial(
            request.Proveedor,
            request.FechaCompra,
            request.NumeroComprobante,
            request.Observaciones,
            usuarioId);

        foreach (var item in request.Detalles)
        {
            compra.AgregarDetalle(
                item.NombreMaterial,
                item.Unidad,
                item.Cantidad,
                item.CostoUnitarioReal,
                usuarioId);
        }

        await _materialRepository.AddCompraAsync(compra, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapCompra(compra);
    }

    public async Task<IReadOnlyList<AsignacionMaterialResponse>> ListAsignacionesByPedidoAsync(
        Guid pedidoId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var asignaciones = await _materialRepository.ListAsignacionesByPedidoIdAsync(pedido.Id, cancellationToken);
        return asignaciones.Select(a => MapAsignacion(
            a,
            a.CompraMaterialDetalle.NombreMaterial,
            a.CompraMaterialDetalle.Unidad,
            a.CompraMaterialDetalle.CompraMaterial.Proveedor,
            a.PedidoPrenda.NombreTipoPrendaSnapshot,
            a.PedidoPrenda.NombreDestinatarioSnapshot)).ToList();
    }

    public async Task<AsignacionMaterialResponse> AsignarAPrendaAsync(
        Guid pedidoId,
        AsignarMaterialPrendaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var pedido = await _pedidoRepository.GetByIdWithPrendasAsync(pedidoId, cancellationToken)
            ?? throw new NotFoundException("El pedido solicitado no existe.");

        var prenda = pedido.Prendas.FirstOrDefault(p => p.Id == request.PedidoPrendaId)
            ?? throw new NotFoundException("La prenda indicada no pertenece a este pedido.");

        var detalle = await _materialRepository.GetDetalleByIdAsync(request.CompraMaterialDetalleId, cancellationToken)
            ?? throw new NotFoundException("El material de compra seleccionado no existe.");

        var disponible = detalle.ObtenerCantidadDisponible();
        if (request.CantidadAsignada > disponible)
        {
            throw new DomainException(
                $"La cantidad asignada ({request.CantidadAsignada:F2} {detalle.Unidad}) supera el disponible ({disponible:F2} {detalle.Unidad}).");
        }

        var costoRealAsignado = decimal.Round(
            detalle.CostoUnitarioReal * request.CantidadAsignada,
            2,
            MidpointRounding.AwayFromZero);

        var asignacion = new AsignacionMaterial(
            detalle.Id,
            prenda.Id,
            request.CantidadAsignada,
            costoRealAsignado,
            request.CargoCliente,
            request.Notas,
            usuarioId);

        await _materialRepository.AddAsignacionAsync(asignacion, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapAsignacion(
            asignacion,
            detalle.NombreMaterial,
            detalle.Unidad,
            detalle.CompraMaterial.Proveedor,
            prenda.NombreTipoPrendaSnapshot,
            prenda.NombreDestinatarioSnapshot);
    }

    private static CompraMaterialResponse MapCompra(CompraMaterial c) =>
        new(
            c.Id,
            c.Proveedor,
            c.NumeroComprobante,
            c.FechaCompra,
            c.TotalReal,
            c.Observaciones,
            c.FechaCreacion,
            c.Detalles.Select(d => new CompraMaterialDetalleResponse(
                d.Id,
                d.NombreMaterial,
                d.Unidad,
                d.Cantidad,
                d.CostoUnitarioReal,
                d.SubtotalReal,
                d.ObtenerCantidadAsignada(),
                d.ObtenerCantidadDisponible()
            )).ToList());

    private static AsignacionMaterialResponse MapAsignacion(
        AsignacionMaterial a,
        string nombreMaterial,
        string unidad,
        string proveedor,
        string nombrePrendaSnapshot,
        string nombreDestinatarioSnapshot) =>
        new(
            a.Id,
            a.CompraMaterialDetalleId,
            nombreMaterial,
            unidad,
            proveedor,
            a.PedidoPrendaId,
            nombrePrendaSnapshot,
            nombreDestinatarioSnapshot,
            a.CantidadAsignada,
            a.CostoRealAsignado,
            a.CargoCliente,
            a.Notas,
            a.FechaCreacion);
}
