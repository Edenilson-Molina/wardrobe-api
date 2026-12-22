using Wardrobe.Core.Common;
using Wardrobe.Core.Enums;
using Wardrobe.Core.Exceptions;

namespace Wardrobe.Core.Entities;

public class ConfiguracionCapacidad : BaseEntity
{
    public int CapacidadPuntosSemanal { get; private set; } = 20;
    public int MetaPrendasSemanal { get; private set; } = 6;
    public int PuntosBasica { get; private set; } = 1;
    public int PuntosMedia { get; private set; } = 2;
    public int PuntosAlta { get; private set; } = 3;
    public int MinutosBasica { get; private set; } = 90;
    public int MinutosMedia { get; private set; } = 150;
    public int MinutosAlta { get; private set; } = 240;

    private ConfiguracionCapacidad() { }

    public ConfiguracionCapacidad(
        int capacidadPuntosSemanal = 20,
        int metaPrendasSemanal = 6,
        int puntosBasica = 1,
        int puntosMedia = 2,
        int puntosAlta = 3,
        int minutosBasica = 90,
        int minutosMedia = 150,
        int minutosAlta = 240,
        Guid? usuarioId = null)
    {
        Actualizar(
            capacidadPuntosSemanal,
            metaPrendasSemanal,
            puntosBasica,
            puntosMedia,
            puntosAlta,
            minutosBasica,
            minutosMedia,
            minutosAlta,
            usuarioId);
        RegistrarCreacion(usuarioId);
    }

    public void Actualizar(
        int capacidadPuntosSemanal,
        int metaPrendasSemanal,
        int puntosBasica,
        int puntosMedia,
        int puntosAlta,
        int minutosBasica,
        int minutosMedia,
        int minutosAlta,
        Guid? usuarioId = null)
    {
        if (capacidadPuntosSemanal <= 0 || metaPrendasSemanal <= 0)
        {
            throw new DomainException("La capacidad de puntos y la meta semanal de prendas deben ser mayores a 0.");
        }

        if (puntosBasica <= 0 || puntosMedia <= 0 || puntosAlta <= 0)
        {
            throw new DomainException("Los puntos por complejidad deben ser mayores a 0.");
        }

        if (minutosBasica <= 0 || minutosMedia <= 0 || minutosAlta <= 0)
        {
            throw new DomainException("Los minutos estimados por complejidad deben ser mayores a 0.");
        }

        CapacidadPuntosSemanal = capacidadPuntosSemanal;
        MetaPrendasSemanal = metaPrendasSemanal;
        PuntosBasica = puntosBasica;
        PuntosMedia = puntosMedia;
        PuntosAlta = puntosAlta;
        MinutosBasica = minutosBasica;
        MinutosMedia = minutosMedia;
        MinutosAlta = minutosAlta;
        RegistrarActualizacion(usuarioId);
    }

    public int ObtenerPuntos(ComplejidadDiseno complejidad) => complejidad switch
    {
        ComplejidadDiseno.Basica => PuntosBasica,
        ComplejidadDiseno.Media => PuntosMedia,
        ComplejidadDiseno.Alta => PuntosAlta,
        _ => PuntosBasica
    };

    public int ObtenerMinutosEstimados(ComplejidadDiseno complejidad) => complejidad switch
    {
        ComplejidadDiseno.Basica => MinutosBasica,
        ComplejidadDiseno.Media => MinutosMedia,
        ComplejidadDiseno.Alta => MinutosAlta,
        _ => MinutosBasica
    };
}
