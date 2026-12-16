using Wardrobe.Application.Dtos.Catalogo;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class CatalogoService : ICatalogoService
{
    private readonly ITipoPrendaRepository _tipoPrendaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CatalogoService(
        ITipoPrendaRepository tipoPrendaRepository,
        IUnitOfWork unitOfWork)
    {
        _tipoPrendaRepository = tipoPrendaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<TipoPrendaResponse>> GetTiposPrendaActivosAsync(
        CancellationToken cancellationToken = default)
    {
        var tipos = await _tipoPrendaRepository.GetAllActivosWithEsquemaAsync(cancellationToken);
        return tipos.Select(MapearTipoPrenda).ToList();
    }

    public async Task<TipoPrendaResponse> GetTipoPrendaByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var tipo = await _tipoPrendaRepository.GetByIdWithEsquemasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El tipo de prenda solicitado no existe.");

        return MapearTipoPrenda(tipo);
    }

    public async Task<TipoPrendaResponse> ActualizarPrecioBaseAsync(
        Guid id,
        ActualizarPrecioBaseRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tipo = await _tipoPrendaRepository.GetByIdWithEsquemasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El tipo de prenda solicitado no existe.");

        tipo.ActualizarPrecioBase(request.PrecioBase, usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapearTipoPrenda(tipo);
    }

    public async Task<TipoPrendaResponse> ActualizarEsquemaAsync(
        Guid id,
        ActualizarEsquemaMedidaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var tipo = await _tipoPrendaRepository.GetByIdWithEsquemasAsync(id, cancellationToken)
            ?? throw new NotFoundException("El tipo de prenda solicitado no existe.");

        var siguienteVersion = tipo.Esquemas.Count == 0
            ? 1
            : tipo.Esquemas.Max(e => e.Version) + 1;

        tipo.AgregarEsquema(
            siguienteVersion,
            request.CamposRequeridos,
            request.Unidad,
            usuarioId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapearTipoPrenda(tipo);
    }

    private static TipoPrendaResponse MapearTipoPrenda(TipoPrenda tipo)
    {
        var esquema = tipo.Esquemas.FirstOrDefault(e => e.Activo);

        return new TipoPrendaResponse(
            tipo.Id,
            tipo.Nombre,
            tipo.Codigo,
            tipo.Genero,
            tipo.PrecioBase,
            tipo.Activo,
            esquema is null
                ? null
                : new EsquemaMedidaResponse(
                    esquema.Id,
                    esquema.Version,
                    esquema.Unidad,
                    esquema.CamposRequeridos,
                    esquema.Activo));
    }
}
