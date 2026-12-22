using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;

namespace Wardrobe.Infrastructure.Persistence;

/// <summary>
/// Inicializador idempotente de plantillas base de comunicación con el cliente.
/// </summary>
public static class NotificacionSeeder
{
    public static async Task SeedAsync(
        WardrobeDbContext context,
        CancellationToken cancellationToken = default)
    {
        var existentes = (await context.PlantillasMensaje
                .Select(p => p.Codigo)
                .ToListAsync(cancellationToken))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var basePlantillas = new[]
        {
            new PlantillaMensaje(
                "PRENDA_LISTA_PRUEBA",
                "Cita para prueba de prenda",
                "Hola {Cliente}, te saludamos de Atelier Elmer. Tu pedido {Correlativo} ya está listo para prueba de entalle. ¿En qué horario te queda mejor pasar por el taller?"),
            new PlantillaMensaje(
                "PEDIDO_LISTO_ENTREGA",
                "Pedido terminado listo para entrega",
                "Hola {Cliente}, ¡buenas noticias! Tu pedido {Correlativo} ya está terminado y listo para entrega. Saldo pendiente: {Saldo}. Te esperamos en Atelier Elmer."),
            new PlantillaMensaje(
                "PEDIDO_ENTREGADO",
                "Confirmación de entrega",
                "Hola {Cliente}, confirmamos la entrega completa de tu pedido {Correlativo}. ¡Gracias por confiar en Atelier Elmer!")
        };

        var nuevas = basePlantillas
            .Where(p => !existentes.Contains(p.Codigo))
            .ToList();

        if (nuevas.Count > 0)
        {
            context.PlantillasMensaje.AddRange(nuevas);
            await context.SaveChangesAsync(cancellationToken);
        }
    }
}
