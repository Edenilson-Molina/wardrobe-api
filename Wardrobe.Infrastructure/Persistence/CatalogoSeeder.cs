using Microsoft.EntityFrameworkCore;
using Wardrobe.Core.Entities;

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

        if (!existentes.ContainsKey("PANTALON_HOMBRE"))
        {
            var pantalon = new TipoPrenda("Pantalón (hombre)", "PANTALON_HOMBRE", 10.00m);
            pantalon.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cintura", "cadera", "tiro", "largo_pierna", "ruedo"],
                unidad: "cm");

            context.TiposPrenda.Add(pantalon);
        }

        if (!existentes.ContainsKey("CAMISA_HOMBRE"))
        {
            var camisa = new TipoPrenda("Camisa (hombre)", "CAMISA_HOMBRE", 7.00m);
            camisa.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cuello", "pecho", "cintura", "hombros", "largo_manga", "largo_total", "sisa"],
                unidad: "cm");

            context.TiposPrenda.Add(camisa);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
