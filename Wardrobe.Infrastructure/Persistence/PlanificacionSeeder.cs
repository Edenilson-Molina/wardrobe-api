using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Infrastructure.Persistence;

/// <summary>
/// Inicializador idempotente de capacidad semanal y disponibilidad base por actividad.
/// </summary>
public static class PlanificacionSeeder
{
    public static async Task SeedAsync(
        WardrobeDbContext context,
        CancellationToken cancellationToken = default)
    {
        if (!await context.ConfiguracionesCapacidad.AnyAsync(cancellationToken))
        {
            context.ConfiguracionesCapacidad.Add(new ConfiguracionCapacidad());
        }

        var existentes = await context.DisponibilidadesEtapa
            .Select(d => new { d.Actividad, d.DiaSemana })
            .ToListAsync(cancellationToken);

        var setExistentes = existentes
            .Select(x => (x.Actividad, x.DiaSemana))
            .ToHashSet();

        var nuevas = new List<DisponibilidadEtapa>();
        var actividades = Enum.GetValues<ActividadProduccion>();
        var dias = Enum.GetValues<DayOfWeek>();

        foreach (var actividad in actividades)
        {
            foreach (var dia in dias)
            {
                if (setExistentes.Contains((actividad, dia)))
                {
                    continue;
                }

                var (activa, minutos) = ObtenerDisponibilidadPorDefecto(actividad, dia);
                nuevas.Add(new DisponibilidadEtapa(actividad, dia, minutos, activa));
            }
        }

        if (nuevas.Count > 0)
        {
            context.DisponibilidadesEtapa.AddRange(nuevas);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private static (bool Activa, int Minutos) ObtenerDisponibilidadPorDefecto(
        ActividadProduccion actividad,
        DayOfWeek dia)
    {
        if (dia == DayOfWeek.Sunday)
        {
            return (false, 0);
        }

        return actividad switch
        {
            ActividadProduccion.Corte => dia is DayOfWeek.Monday or DayOfWeek.Wednesday or DayOfWeek.Friday
                ? (true, 180)
                : (false, 0),
            ActividadProduccion.Costura => dia != DayOfWeek.Saturday
                ? (true, 240)
                : (true, 120),
            ActividadProduccion.Prueba => dia is DayOfWeek.Tuesday or DayOfWeek.Thursday or DayOfWeek.Saturday
                ? (true, 120)
                : (false, 0),
            ActividadProduccion.Ajustes => (true, 120),
            ActividadProduccion.RevisionFinal => (true, 90),
            _ => (false, 0)
        };
    }
}
