using Wardrobe.Application.Dtos.Clientes;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Common;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Exceptions;
using Wardrobe.Core.Interfaces;

namespace Wardrobe.Application.Services;

public class ClienteService : IClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly ITipoPrendaRepository _tipoPrendaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ClienteService(
        IClienteRepository clienteRepository,
        ITipoPrendaRepository tipoPrendaRepository,
        IUnitOfWork unitOfWork)
    {
        _clienteRepository = clienteRepository;
        _tipoPrendaRepository = tipoPrendaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ClienteResumenResponse>> SearchAsync(
        string? query,
        CancellationToken cancellationToken = default)
    {
        var clientes = await _clienteRepository.SearchAsync(query, cancellationToken);
        return clientes
            .Select(c => new ClienteResumenResponse(
                c.Id,
                c.Nombre,
                c.Telefono,
                c.Email,
                c.AutorizadoSinAnticipo,
                c.Destinatarios.Count,
                c.Genero))
            .ToList();
    }

    public async Task<ClienteDetalleResponse> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(id, cancellationToken)
            ?? throw new NotFoundException("El cliente solicitado no existe.");

        return MapearDetalle(cliente);
    }

    public async Task<ClienteDetalleResponse> CreateAsync(
        CrearClienteRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = new Cliente(
            request.Nombre,
            request.Telefono,
            request.Email,
            request.Notas,
            usuarioId,
            request.Genero);

        cliente.AgregarDestinatario(
            cliente.Nombre,
            "Titular",
            null,
            usuarioId,
            cliente.Genero);

        await _clienteRepository.AddAsync(cliente, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapearDetalle(cliente);
    }

    public async Task<ClienteDetalleResponse> UpdateAsync(
        Guid id,
        ActualizarClienteRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(id, cancellationToken)
            ?? throw new NotFoundException("El cliente solicitado no existe.");

        cliente.Actualizar(
            request.Nombre,
            request.Telefono,
            request.Email,
            request.Notas,
            usuarioId,
            request.Genero);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapearDetalle(cliente);
    }

    public async Task<ClienteDetalleResponse> SetAutorizacionSinAnticipoAsync(
        Guid id,
        bool autorizado,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(id, cancellationToken)
            ?? throw new NotFoundException("El cliente solicitado no existe.");

        cliente.ConfigurarExcepcionAnticipo(autorizado, usuarioId);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapearDetalle(cliente);
    }

    public async Task<DestinatarioDetalleResponse> AddDestinatarioAsync(
        Guid clienteId,
        CrearDestinatarioRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(clienteId, cancellationToken)
            ?? throw new NotFoundException("El cliente solicitado no existe.");

        var destinatario = cliente.AgregarDestinatario(
            request.Nombre,
            request.Relacion,
            request.Notas,
            usuarioId,
            request.Genero);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return MapearDestinatario(destinatario);
    }

    public async Task<MedidaDestinatarioResponse> RegistrarMedidaAsync(
        Guid clienteId,
        Guid destinatarioId,
        RegistrarMedidaRequest request,
        Guid? usuarioId,
        CancellationToken cancellationToken = default)
    {
        var cliente = await _clienteRepository.GetByIdWithDestinatariosAsync(clienteId, cancellationToken)
            ?? throw new NotFoundException("El cliente solicitado no existe.");

        var destinatario = cliente.Destinatarios.FirstOrDefault(d => d.Id == destinatarioId)
            ?? throw new NotFoundException("El destinatario indicado no pertenece al cliente.");

        var tipoPrenda = await _tipoPrendaRepository.GetByIdWithEsquemasAsync(request.TipoPrendaId, cancellationToken)
            ?? throw new NotFoundException("El tipo de prenda seleccionado no existe.");

        var esquemaActivo = tipoPrenda.Esquemas.FirstOrDefault(e => e.Activo)
            ?? throw new DomainException("El tipo de prenda no tiene un esquema de medidas activo.");

        var medida = destinatario.RegistrarMedida(
            esquemaActivo,
            request.Valores,
            request.LugarToma,
            usuarioId,
            notas: request.Notas);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new MedidaDestinatarioResponse(
            medida.Id,
            tipoPrenda.Id,
            tipoPrenda.Nombre,
            medida.VersionEsquema,
            medida.Unidad,
            medida.Valores,
            medida.FechaToma,
            medida.LugarToma,
            medida.Notas);
    }

    private static ClienteDetalleResponse MapearDetalle(Cliente cliente) =>
        new(
            cliente.Id,
            cliente.Nombre,
            cliente.Telefono,
            cliente.Email,
            cliente.Notas,
            cliente.AutorizadoSinAnticipo,
            cliente.Destinatarios
                .Where(d => d.Activo)
                .OrderBy(d => d.Nombre)
                .Select(MapearDestinatario)
                .ToList(),
            cliente.Genero);

    private static DestinatarioDetalleResponse MapearDestinatario(Destinatario destinatario) =>
        new(
            destinatario.Id,
            destinatario.Nombre,
            destinatario.Relacion,
            destinatario.Notas,
            destinatario.Medidas
                .OrderByDescending(m => m.FechaToma)
                .Select(m => new MedidaDestinatarioResponse(
                    m.Id,
                    m.TipoPrendaId,
                    m.TipoPrenda?.Nombre ?? string.Empty,
                    m.VersionEsquema,
                    m.Unidad,
                    m.Valores,
                    m.FechaToma,
                    m.LugarToma,
                    m.Notas))
                .ToList(),
            destinatario.Genero);
}
