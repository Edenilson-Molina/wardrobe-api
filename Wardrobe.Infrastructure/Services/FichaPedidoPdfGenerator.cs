using System.Globalization;
using System.Text.Json;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Wardrobe.Application.Dtos.Pedidos;
using Wardrobe.Application.Interfaces;
using Wardrobe.Core.Enums;

namespace Wardrobe.Infrastructure.Services;

public class FichaPedidoPdfGenerator : IFichaPedidoPdfGenerator
{
    private const string ColorNavy = "#142334";
    private const string ColorNavyMuted = "#3B4A5B";
    private const string ColorBrass = "#7C5730";
    private const string ColorCream = "#FBF3E6";
    private const string ColorCreamAlt = "#F5EDE1";
    private const string ColorBorder = "#CDC6BA";
    private const string ColorSuccess = "#1F6E43";

    private static readonly CultureInfo UsCulture = CultureInfo.GetCultureInfo("en-US");

    static FichaPedidoPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerarFichaPedido(PedidoDetalleResponse pedido)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(28);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontSize(9.5f).FontColor(ColorNavy));

                page.Header().Element(c => ComposeHeader(c, pedido));
                page.Content().PaddingTop(12).Element(c => ComposeContent(c, pedido));
                page.Footer().Element(c => ComposeFooter(c, pedido));
            });
        });

        return document.GeneratePdf();
    }

    private static void ComposeHeader(IContainer container, PedidoDetalleResponse pedido)
    {
        container.Column(col =>
        {
            col.Item().Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    left.Item().Text("ATELIER ELMER")
                        .FontSize(16)
                        .Bold()
                        .FontColor(ColorNavy);
                    left.Item().Text("Ficha técnica y resumen de pedido")
                        .FontSize(9.5f)
                        .FontColor(ColorBrass);
                });

                row.ConstantItem(200).AlignRight().Column(right =>
                {
                    right.Item().AlignRight().Text(pedido.Correlativo)
                        .FontSize(14)
                        .Bold()
                        .FontColor(ColorNavy);
                    right.Item().AlignRight().Text($"Estado: {FormatEstadoPedido(pedido.Estado)}")
                        .FontSize(9.5f)
                        .SemiBold()
                        .FontColor(ColorBrass);
                    right.Item().AlignRight().Text($"Emitido: {DateTimeOffset.Now:dd/MM/yyyy HH:mm}")
                        .FontSize(8)
                        .FontColor(ColorNavyMuted);
                });
            });

            col.Item().PaddingTop(8).LineHorizontal(1.2f).LineColor(ColorBrass);
        });
    }

    private static void ComposeContent(IContainer container, PedidoDetalleResponse pedido)
    {
        container.Column(col =>
        {
            col.Spacing(12);

            // Cliente y fechas + Resumen financiero
            col.Item().Row(row =>
            {
                row.RelativeItem(3).Border(1).BorderColor(ColorBorder).Background(ColorCream).Padding(10).Column(info =>
                {
                    info.Spacing(4);
                    info.Item().Text("DATOS DEL CLIENTE Y FECHAS")
                        .FontSize(8)
                        .Bold()
                        .FontColor(ColorBrass);

                    info.Item().Text(pedido.ClienteNombre)
                        .FontSize(11.5f)
                        .Bold()
                        .FontColor(ColorNavy);

                    if (!string.IsNullOrWhiteSpace(pedido.ClienteTelefono))
                    {
                        info.Item().Text($"Teléfono / WhatsApp: {pedido.ClienteTelefono}")
                            .FontSize(9)
                            .FontColor(ColorNavyMuted);
                    }

                    info.Item().PaddingTop(2).Row(dates =>
                    {
                        dates.RelativeItem().Column(d1 =>
                        {
                            d1.Item().Text("Fecha de registro").FontSize(8).FontColor(ColorNavyMuted);
                            d1.Item().Text(pedido.FechaCreacion.ToString("dd/MM/yyyy")).SemiBold();
                        });
                        dates.RelativeItem().Column(d2 =>
                        {
                            d2.Item().Text("Fecha prometida").FontSize(8).FontColor(ColorNavyMuted);
                            d2.Item().Text(pedido.FechaPrometida.ToString("dd/MM/yyyy")).SemiBold();
                        });
                    });

                    if (pedido.FechaEstimada.HasValue)
                    {
                        info.Item().Text($"Fecha estimada de taller: {pedido.FechaEstimada.Value:dd/MM/yyyy}")
                            .FontSize(8.5f)
                            .FontColor(ColorNavyMuted);
                    }
                });

                row.ConstantItem(10);

                row.RelativeItem(2).Border(1).BorderColor(ColorBorder).Background(ColorCreamAlt).Padding(10).Column(fin =>
                {
                    fin.Spacing(4);
                    fin.Item().Text("RESUMEN FINANCIERO")
                        .FontSize(8)
                        .Bold()
                        .FontColor(ColorBrass);

                    ComposeMoneyRow(fin, "Total acordado", pedido.TotalAcordado, isBold: true);
                    ComposeMoneyRow(fin, "Anticipo acordado", pedido.AnticipoAcordado);
                    ComposeMoneyRow(fin, "Total pagado", pedido.TotalPagado, valueColor: ColorSuccess);
                    ComposeMoneyRow(fin, "Saldo pendiente", pedido.SaldoPendiente,
                        isBold: true,
                        valueColor: pedido.SaldoPendiente > 0 ? ColorBrass : ColorSuccess);

                    if (pedido.ClienteAutorizadoSinAnticipo)
                    {
                        fin.Item().PaddingTop(2).Text("Cliente autorizado sin anticipo")
                            .FontSize(8)
                            .Italic()
                            .FontColor(ColorNavyMuted);
                    }
                });
            });

            // Observaciones generales del pedido
            if (!string.IsNullOrWhiteSpace(pedido.Observaciones))
            {
                col.Item().Border(1).BorderColor(ColorBorder).Padding(8).Column(obs =>
                {
                    obs.Spacing(2);
                    obs.Item().Text("OBSERVACIONES GENERALES").FontSize(8).Bold().FontColor(ColorBrass);
                    obs.Item().Text(pedido.Observaciones).FontSize(9);
                });
            }

            // Entrega (si ya fue entregado)
            if (pedido.Estado == EstadoPedido.Entregado || pedido.FechaEntregaReal.HasValue)
            {
                col.Item().Border(1).BorderColor(ColorSuccess).Background("#F2FAF5").Padding(8).Column(ent =>
                {
                    ent.Spacing(3);
                    ent.Item().Text("CONSTANCIA DE ENTREGA").FontSize(8).Bold().FontColor(ColorSuccess);
                    ent.Item().Row(r =>
                    {
                        r.RelativeItem().Text($"Fecha de entrega: {pedido.FechaEntregaReal?.ToString("dd/MM/yyyy HH:mm") ?? "—"}");
                        r.RelativeItem().Text($"Entregado por: {pedido.EntregadoPorNombre ?? "—"}");
                        r.RelativeItem().Text($"Recibido por: {pedido.RecibidoPorNombre ?? "—"}");
                    });
                    if (!string.IsNullOrWhiteSpace(pedido.NotasEntrega))
                    {
                        ent.Item().Text($"Notas de entrega: {pedido.NotasEntrega}").FontSize(8.5f);
                    }
                });
            }

            // Prendas y medidas
            col.Item().Text($"PRENDAS DEL PEDIDO ({pedido.Prendas.Count})")
                .FontSize(10)
                .Bold()
                .FontColor(ColorNavy);

            for (var i = 0; i < pedido.Prendas.Count; i++)
            {
                var prenda = pedido.Prendas[i];
                var index = i + 1;
                col.Item().ShowEntire().Element(c => ComposePrendaCard(c, prenda, index));
            }

            // Notas de seguimiento
            if (pedido.NotasSeguimiento.Count > 0)
            {
                col.Item().ShowEntire().Column(seg =>
                {
                    seg.Spacing(4);
                    seg.Item().Text($"NOTAS DE SEGUIMIENTO ({pedido.NotasSeguimiento.Count})")
                        .FontSize(9.5f)
                        .Bold()
                        .FontColor(ColorNavy);

                    foreach (var nota in pedido.NotasSeguimiento)
                    {
                        seg.Item().Border(1).BorderColor(ColorBorder).Padding(7).Column(n =>
                        {
                            n.Item().Row(r =>
                            {
                                r.RelativeItem().Text(nota.AutorNombre ?? "Taller")
                                    .FontSize(8.5f)
                                    .Bold()
                                    .FontColor(ColorBrass);
                                r.ConstantItem(110).AlignRight().Text(nota.FechaCreacion.ToString("dd/MM/yyyy HH:mm"))
                                    .FontSize(8)
                                    .FontColor(ColorNavyMuted);
                            });
                            n.Item().PaddingTop(2).Text(nota.Contenido).FontSize(9);
                        });
                    }
                });
            }
        });
    }

    private static void ComposePrendaCard(IContainer container, PedidoPrendaResponse prenda, int index)
    {
        container.Border(1).BorderColor(ColorBorder).Column(card =>
        {
            // Card Header
            card.Item().Background(ColorCream).PaddingHorizontal(10).PaddingVertical(6).Row(header =>
            {
                header.RelativeItem().Column(left =>
                {
                    left.Item().Text($"#{index} · {prenda.NombreTipoPrendaSnapshot}")
                        .FontSize(10.5f)
                        .Bold()
                        .FontColor(ColorNavy);
                    left.Item().Text($"Destinatario: {prenda.NombreDestinatarioSnapshot}")
                        .FontSize(8.5f)
                        .FontColor(ColorNavyMuted);
                });

                header.ConstantItem(190).AlignRight().Column(right =>
                {
                    right.Item().AlignRight().Text($"Total: {FormatMoney(prenda.PrecioTotalAcordado)}")
                        .FontSize(10)
                        .Bold()
                        .FontColor(ColorNavy);
                    right.Item().AlignRight().Text(
                        $"Complejidad: {FormatComplejidad(prenda.Complejidad)} · {FormatEstadoPrenda(prenda.Estado)}")
                        .FontSize(8)
                        .FontColor(ColorBrass);
                });
            });

            // Card Body
            card.Item().Padding(10).Column(body =>
            {
                body.Spacing(6);

                body.Item().Row(meta =>
                {
                    meta.RelativeItem().Text($"Mano de obra: {FormatMoney(prenda.PrecioManoObraAcordado)}").FontSize(8.5f);
                    meta.RelativeItem().Text($"Materiales: {FormatMoney(prenda.CargoMaterialesAcordado)}").FontSize(8.5f);
                    meta.RelativeItem().Text(prenda.TelaPorCliente ? "Tela: Aportada por cliente" : "Tela: Provista por taller")
                        .FontSize(8.5f)
                        .FontColor(ColorNavyMuted);
                });

                if (prenda.MedidasSnapshot is { Count: > 0 })
                {
                    body.Item().PaddingTop(2).Column(medidasCol =>
                    {
                        medidasCol.Spacing(4);
                        medidasCol.Item().Text("MEDIDAS REGISTRADAS").FontSize(7.5f).Bold().FontColor(ColorBrass);

                        medidasCol.Item().Table(table =>
                        {
                            table.ColumnsDefinition(cols =>
                            {
                                cols.RelativeColumn();
                                cols.RelativeColumn();
                                cols.RelativeColumn();
                                cols.RelativeColumn();
                            });

                            var entries = prenda.MedidasSnapshot.ToList();
                            foreach (var entry in entries)
                            {
                                table.Cell().Border(0.5f).BorderColor(ColorBorder).Background("#FDFBF7").Padding(4).Column(cell =>
                                {
                                    cell.Item().Text(FormatMeasureKey(entry.Key))
                                        .FontSize(7.5f)
                                        .FontColor(ColorNavyMuted);
                                    cell.Item().Text(FormatJsonValue(entry.Value))
                                        .FontSize(9)
                                        .Bold()
                                        .FontColor(ColorNavy);
                                });
                            }
                        });
                    });
                }
                else
                {
                    body.Item().Text("Sin medidas registradas en esta prenda.")
                        .FontSize(8.5f)
                        .Italic()
                        .FontColor(ColorNavyMuted);
                }

                if (!string.IsNullOrWhiteSpace(prenda.Notas))
                {
                    body.Item().Background(ColorCreamAlt).Padding(6).Text($"Notas: {prenda.Notas}")
                        .FontSize(8.5f);
                }
            });
        });
    }

    private static void ComposeFooter(IContainer container, PedidoDetalleResponse pedido)
    {
        container.Column(col =>
        {
            col.Item().LineHorizontal(0.8f).LineColor(ColorBorder);
            col.Item().PaddingTop(4).Row(row =>
            {
                row.RelativeItem().Text($"Atelier Elmer · {pedido.Correlativo} · {pedido.ClienteNombre}")
                    .FontSize(8)
                    .FontColor(ColorNavyMuted);

                row.ConstantItem(120).AlignRight().Text(x =>
                {
                    x.DefaultTextStyle(s => s.FontSize(8).FontColor(ColorNavyMuted));
                    x.Span("Página ");
                    x.CurrentPageNumber();
                    x.Span(" de ");
                    x.TotalPages();
                });
            });
        });
    }

    private static void ComposeMoneyRow(
        ColumnDescriptor col,
        string label,
        decimal amount,
        bool isBold = false,
        string? valueColor = null)
    {
        col.Item().Row(r =>
        {
            r.RelativeItem().Text(label).FontSize(8.5f).FontColor(ColorNavyMuted);
            var val = r.ConstantItem(80).AlignRight().Text(FormatMoney(amount))
                .FontSize(9)
                .FontColor(valueColor ?? ColorNavy);
            if (isBold)
            {
                val.Bold();
            }
        });
    }

    private static string FormatMoney(decimal value) => value.ToString("C2", UsCulture);

    private static string FormatMeasureKey(string key)
    {
        var clean = key.Replace('_', ' ').Trim();
        if (string.IsNullOrEmpty(clean)) return key;
        return char.ToUpper(clean[0]) + clean[1..];
    }

    private static string FormatJsonValue(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.Number => element.TryGetDecimal(out var dec)
            ? $"{dec.ToString("0.##", CultureInfo.InvariantCulture)} cm"
            : element.GetRawText(),
        JsonValueKind.String => element.GetString() ?? "—",
        JsonValueKind.True => "Sí",
        JsonValueKind.False => "No",
        JsonValueKind.Null or JsonValueKind.Undefined => "—",
        _ => element.GetRawText()
    };

    private static string FormatEstadoPedido(EstadoPedido estado) => estado switch
    {
        EstadoPedido.Confirmado => "Confirmado",
        EstadoPedido.EnProduccion => "En producción",
        EstadoPedido.Terminado => "Terminado",
        EstadoPedido.Entregado => "Entregado",
        EstadoPedido.Cancelado => "Cancelado",
        _ => estado.ToString()
    };

    private static string FormatEstadoPrenda(EstadoPrendaPedido estado) => estado switch
    {
        EstadoPrendaPedido.Pendiente => "Pendiente",
        EstadoPrendaPedido.EnProduccion => "En producción",
        EstadoPrendaPedido.Terminada => "Terminada",
        EstadoPrendaPedido.Entregada => "Entregada",
        _ => estado.ToString()
    };

    private static string FormatComplejidad(ComplejidadDiseno complejidad) => complejidad switch
    {
        ComplejidadDiseno.Basica => "Básica",
        ComplejidadDiseno.Media => "Media",
        ComplejidadDiseno.Alta => "Alta",
        _ => complejidad.ToString()
    };
}
