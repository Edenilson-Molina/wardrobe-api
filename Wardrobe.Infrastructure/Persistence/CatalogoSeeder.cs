using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;
using Wardrobe.Core.Enums;

namespace Wardrobe.Infrastructure.Persistence;

/// <summary>
/// Inicializador idempotente del catálogo inicial de prendas y esquemas de medidas.
/// </summary>
public static class CatalogoSeeder
{
    public static async Task SeedAsync(
        WardrobeDbContext context,
        CancellationToken cancellationToken = default)
    {
        var existentes = await context.TiposPrenda
            .Include(t => t.Esquemas)
            .ToDictionaryAsync(t => t.Codigo, StringComparer.OrdinalIgnoreCase, cancellationToken);

        if (!existentes.TryGetValue("PANTALON_HOMBRE", out var pantalon))
        {
            pantalon = new TipoPrenda("Pantalón", "PANTALON_HOMBRE", 10.00m, GeneroPrenda.Hombre);
            pantalon.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cintura", "cadera", "tiro", "largo_pierna", "ruedo"],
                unidad: "cm");

            context.TiposPrenda.Add(pantalon);
        }
        else if (pantalon.Nombre != "Pantalón" || pantalon.Genero != GeneroPrenda.Hombre)
        {
            pantalon.ActualizarPresentacion("Pantalón", GeneroPrenda.Hombre);
        }

        if (!existentes.TryGetValue("CAMISA_HOMBRE", out var camisa))
        {
            camisa = new TipoPrenda("Camisa", "CAMISA_HOMBRE", 7.00m, GeneroPrenda.Hombre);
            camisa.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cuello", "pecho", "cintura", "hombros", "largo_manga", "largo_total", "sisa"],
                unidad: "cm");

            context.TiposPrenda.Add(camisa);
        }
        else if (camisa.Nombre != "Camisa" || camisa.Genero != GeneroPrenda.Hombre)
        {
            camisa.ActualizarPresentacion("Camisa", GeneroPrenda.Hombre);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
