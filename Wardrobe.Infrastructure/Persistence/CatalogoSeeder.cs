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

        if (!existentes.TryGetValue("VESTIDO_MUJER", out var vestido))
        {
            vestido = new TipoPrenda("Vestido", "VESTIDO_MUJER", 15.00m, GeneroPrenda.Mujer);
            vestido.AgregarEsquema(
                version: 1,
                camposRequeridos: ["busto", "cintura", "cadera", "hombros", "largo_manga", "largo_vestido", "talle_delantero", "talle_espalda"],
                unidad: "cm");

            context.TiposPrenda.Add(vestido);
        }
        else if (vestido.Nombre != "Vestido" || vestido.Genero != GeneroPrenda.Mujer)
        {
            vestido.ActualizarPresentacion("Vestido", GeneroPrenda.Mujer);
        }

        if (!existentes.TryGetValue("BLUSA_MUJER", out var blusa))
        {
            blusa = new TipoPrenda("Blusa", "BLUSA_MUJER", 7.50m, GeneroPrenda.Mujer);
            blusa.AgregarEsquema(
                version: 1,
                camposRequeridos: ["busto", "cintura", "hombros", "largo_manga", "largo_total", "sisa"],
                unidad: "cm");

            context.TiposPrenda.Add(blusa);
        }
        else if (blusa.Nombre != "Blusa" || blusa.Genero != GeneroPrenda.Mujer)
        {
            blusa.ActualizarPresentacion("Blusa", GeneroPrenda.Mujer);
        }

        if (!existentes.TryGetValue("FALDA_MUJER", out var falda))
        {
            falda = new TipoPrenda("Falda", "FALDA_MUJER", 8.00m, GeneroPrenda.Mujer);
            falda.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cintura", "cadera", "largo_falda"],
                unidad: "cm");

            context.TiposPrenda.Add(falda);
        }
        else if (falda.Nombre != "Falda" || falda.Genero != GeneroPrenda.Mujer)
        {
            falda.ActualizarPresentacion("Falda", GeneroPrenda.Mujer);
        }

        if (!existentes.TryGetValue("PANTALON_MUJER", out var pantalonMujer))
        {
            pantalonMujer = new TipoPrenda("Pantalón", "PANTALON_MUJER", 10.00m, GeneroPrenda.Mujer);
            pantalonMujer.AgregarEsquema(
                version: 1,
                camposRequeridos: ["cintura", "cadera", "tiro", "largo_pierna", "ruedo"],
                unidad: "cm");

            context.TiposPrenda.Add(pantalonMujer);
        }
        else if (pantalonMujer.Nombre != "Pantalón" || pantalonMujer.Genero != GeneroPrenda.Mujer)
        {
            pantalonMujer.ActualizarPresentacion("Pantalón", GeneroPrenda.Mujer);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
