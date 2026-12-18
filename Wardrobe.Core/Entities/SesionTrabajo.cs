using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class SesionTrabajo : BaseEntity
{
    public Guid TareaProduccionId { get; private set; }
    public TareaProduccion TareaProduccion { get; private set; } = null!;
    public DateTimeOffset Inicio { get; private set; }
    public DateTimeOffset? Fin { get; private set; }
    public int? MinutosEfectivos { get; private set; }
    public OrigenRegistroTiempo Origen { get; private set; } = OrigenRegistroTiempo.Automatico;
    public string? RegistradoPorNombre { get; private set; }
    public string? MotivoCorreccion { get; private set; }
    public Guid? CorregidoPor { get; private set; }
    public string? CorregidoPorNombre { get; private set; }
    public DateTimeOffset? FechaCorreccion { get; private set; }

    private SesionTrabajo() { }

    public SesionTrabajo(
        Guid tareaProduccionId,
        DateTimeOffset inicio,
        string? registradoPorNombre = null,
        Guid? usuarioId = null)
    {
        TareaProduccionId = tareaProduccionId;
        Inicio = inicio;
        Origen = OrigenRegistroTiempo.Automatico;
        RegistradoPorNombre = string.IsNullOrWhiteSpace(registradoPorNombre)
            ? null
            : registradoPorNombre.Trim();
        RegistrarCreacion(usuarioId);
    }

    public void Finalizar(DateTimeOffset? fin = null, Guid? usuarioId = null)
    {
        if (Fin.HasValue)
        {
            throw new DomainException("La sesión de trabajo ya fue finalizada.");
        }

        var finEfectivo = fin ?? DateTimeOffset.UtcNow;
        if (finEfectivo < Inicio)
        {
            throw new DomainException("La hora de finalización no puede ser anterior al inicio.");
        }

        Fin = finEfectivo;
        MinutosEfectivos = Math.Max(1, (int)Math.Round((finEfectivo - Inicio).TotalMinutes));
        RegistrarActualizacion(usuarioId);
    }

    public void CorregirTiempo(
        DateTimeOffset nuevoInicio,
        DateTimeOffset nuevoFin,
        string motivo,
        string? corregidoPorNombre = null,
        Guid? usuarioId = null)
    {
        if (nuevoFin <= nuevoInicio)
        {
            throw new DomainException("La hora final debe ser posterior a la hora inicial.");
        }

        if (string.IsNullOrWhiteSpace(motivo))
        {
            throw new DomainException("Debes indicar el motivo de la corrección.");
        }

        Inicio = nuevoInicio;
        Fin = nuevoFin;
        MinutosEfectivos = Math.Max(1, (int)Math.Round((nuevoFin - nuevoInicio).TotalMinutes));
        Origen = OrigenRegistroTiempo.Corregido;
        MotivoCorreccion = motivo.Trim();
        CorregidoPor = usuarioId;
        CorregidoPorNombre = string.IsNullOrWhiteSpace(corregidoPorNombre)
            ? null
            : corregidoPorNombre.Trim();
        FechaCorreccion = DateTimeOffset.UtcNow;
        RegistrarActualizacion(usuarioId);
    }
}
