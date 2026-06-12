using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TallerInyectores.Entities;

namespace TallerInyectores.Web
{
    public static class PdfGenerator
    {
        public static byte[] GenerarRecibo(Recibo r)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A5);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("TALLER DE INYECTORES").Bold().FontSize(14);
                                c.Item().Text("RUC: 10XXXXXXXXX");
                                c.Item().Text("Telf: 987-654-321");
                            });
                            row.ConstantItem(120).Column(c =>
                            {
                                c.Item().Background("#1a1a2e").Padding(8).Column(inner =>
                                {
                                    inner.Item().Text("RECIBO DE PAGO").Bold().FontSize(11).FontColor(Colors.White).AlignCenter();
                                    inner.Item().Text(r.NumeroRecibo).Bold().FontColor(Colors.White).AlignCenter();
                                    inner.Item().Text(r.FechaPago.ToString("dd/MM/yyyy")).FontColor(Colors.White).AlignCenter();
                                });
                            });
                        });
                        col.Item().PaddingTop(4).LineHorizontal(2).LineColor("#1a1a2e");
                    });

                    page.Content().PaddingTop(10).Column(col =>
                    {
                        // Datos cliente y mecánico
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor("#cccccc").Padding(6).Column(c =>
                            {
                                c.Item().Text("CLIENTE").Bold().FontSize(8).FontColor("#666666");
                                c.Item().PaddingTop(3).Text(r.NombreCliente).Bold();
                                c.Item().Text($"DNI: {r.DNICliente}");
                            });
                            row.ConstantItem(8);
                            row.ConstantItem(120).Border(1).BorderColor("#cccccc").Padding(6).Column(c =>
                            {
                                c.Item().Text("TÉCNICO").Bold().FontSize(8).FontColor("#666666");
                                c.Item().PaddingTop(3).Text(r.NombreMecanico).Bold();
                            });
                        });

                        // Inyectores
                        if (r.Inyectores.Any())
                        {
                            col.Item().PaddingTop(10).Text("INYECTORES").Bold().FontSize(10);
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(4);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                });
                                table.Header(h =>
                                {
                                    h.Cell().Background("#1a1a2e").Padding(4).Text("Modelo").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(4).Text("Marca").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(4).Text("Cantidad").Bold().FontColor(Colors.White).AlignCenter();
                                });
                                foreach (var i in r.Inyectores)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text(i.ModeloInyector);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text(i.MarcaInyector);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text(i.Cantidad.ToString()).AlignCenter();
                                }
                            });
                        }

                        // Servicios
                        if (r.Servicios.Any())
                        {
                            col.Item().PaddingTop(10).Text("SERVICIOS REALIZADOS").Bold().FontSize(10);
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(4);
                                    cols.RelativeColumn(1);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                });
                                table.Header(h =>
                                {
                                    h.Cell().Background("#444444").Padding(4).Text("Servicio").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#444444").Padding(4).Text("Cant.").Bold().FontColor(Colors.White).AlignCenter();
                                    h.Cell().Background("#444444").Padding(4).Text("Precio").Bold().FontColor(Colors.White).AlignRight();
                                    h.Cell().Background("#444444").Padding(4).Text("Subtotal").Bold().FontColor(Colors.White).AlignRight();
                                });
                                foreach (var s in r.Servicios)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text(s.NombreServicio);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text(s.Cantidad.ToString()).AlignCenter();
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text($"S/ {s.PrecioUnitario:N2}").AlignRight();
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(4).Text($"S/ {s.Subtotal:N2}").AlignRight();
                                }
                            });
                        }

                        // Pago
                        col.Item().PaddingTop(10).Row(row =>
                        {
                            row.RelativeItem().Border(1).BorderColor("#cccccc").Padding(8).Column(c =>
                            {
                                c.Item().Text("FORMA DE PAGO").Bold().FontSize(8).FontColor("#666666");
                                c.Item().PaddingTop(3).Text(r.MetodoPago).Bold().FontSize(12);
                                if (!string.IsNullOrWhiteSpace(r.NumOperacion))
                                    c.Item().Text($"N° Operación: {r.NumOperacion}");
                            });
                            row.ConstantItem(8);
                            row.ConstantItem(140).Background("#1a1a2e").Padding(8).Column(c =>
                            {
                                c.Item().Text("TOTAL PAGADO").Bold().FontSize(8).FontColor(Colors.White);
                                c.Item().PaddingTop(3).Text($"S/ {r.Monto:N2}").Bold().FontSize(16).FontColor(Colors.White).AlignCenter();
                            });
                        });
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Gracias por su preferencia — Taller de Inyectores").FontSize(8).FontColor("#666666");
                    });
                });
            }).GeneratePdf();
        }

        public static byte[] GenerarReporteMensual(ReporteMensual r)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("TALLER DE INYECTORES").Bold().FontSize(16);
                                c.Item().Text("RUC: 10XXXXXXXXX");
                            });
                            row.ConstantItem(200).Background("#1a1a2e").Padding(10).Column(c =>
                            {
                                c.Item().Text("REPORTE MENSUAL").Bold().FontSize(12).FontColor(Colors.White).AlignCenter();
                                c.Item().Text(r.Titulo.ToUpper()).Bold().FontColor(Colors.White).AlignCenter();
                            });
                        });
                        col.Item().PaddingTop(5).LineHorizontal(2).LineColor("#1a1a2e");
                    });

                    page.Content().PaddingTop(15).Column(col =>
                    {
                        // Resumen
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Background("#2196F3").Padding(10).Column(c =>
                            {
                                c.Item().Text("Total Órdenes").FontSize(9).FontColor(Colors.White);
                                c.Item().Text(r.TotalOrdenes.ToString()).Bold().FontSize(20).FontColor(Colors.White).AlignCenter();
                            });
                            row.ConstantItem(8);
                            row.RelativeItem().Background("#4CAF50").Padding(10).Column(c =>
                            {
                                c.Item().Text("Atendidas").FontSize(9).FontColor(Colors.White);
                                c.Item().Text(r.OrdenesAtendidas.ToString()).Bold().FontSize(20).FontColor(Colors.White).AlignCenter();
                            });
                            row.ConstantItem(8);
                            row.RelativeItem().Background("#FF9800").Padding(10).Column(c =>
                            {
                                c.Item().Text("Ingresos").FontSize(9).FontColor(Colors.White);
                                c.Item().Text($"S/ {r.IngresoTotal:N2}").Bold().FontSize(14).FontColor(Colors.White).AlignCenter();
                            });
                        });

                        // Servicios más usados
                        if (r.ServiciosMasUsados.Any())
                        {
                            col.Item().PaddingTop(20).Text("SERVICIOS MÁS REALIZADOS").Bold().FontSize(11);
                            col.Item().PaddingTop(5).Table(table =>
                            {
                                table.ColumnsDefinition(cols => { cols.RelativeColumn(4); cols.RelativeColumn(1); cols.RelativeColumn(2); });
                                table.Header(h =>
                                {
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Servicio").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Veces").Bold().FontColor(Colors.White).AlignCenter();
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Total S/").Bold().FontColor(Colors.White).AlignRight();
                                });
                                foreach (var i in r.ServiciosMasUsados)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(i.Nombre);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(i.Cantidad.ToString()).AlignCenter();
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text($"S/ {i.Total:N2}").AlignRight();
                                }
                            });
                        }

                        // Inyectores más atendidos
                        if (r.InyectoresMasAtendidos.Any())
                        {
                            col.Item().PaddingTop(20).Text("INYECTORES MÁS ATENDIDOS").Bold().FontSize(11);
                            col.Item().PaddingTop(5).Table(table =>
                            {
                                table.ColumnsDefinition(cols => { cols.RelativeColumn(4); cols.RelativeColumn(2); });
                                table.Header(h =>
                                {
                                    h.Cell().Background("#444444").Padding(5).Text("Modelo").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#444444").Padding(5).Text("Cantidad").Bold().FontColor(Colors.White).AlignCenter();
                                });
                                foreach (var i in r.InyectoresMasAtendidos)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(i.Nombre);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(i.Cantidad.ToString()).AlignCenter();
                                }
                            });
                        }

                        // Recibos del mes
                        if (r.Recibos.Any())
                        {
                            col.Item().PaddingTop(20).Text("RECIBOS DEL MES").Bold().FontSize(11);
                            col.Item().PaddingTop(5).Table(table =>
                            {
                                table.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(3);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                    cols.RelativeColumn(2);
                                });
                                table.Header(h =>
                                {
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("N° Recibo").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Cliente").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Fecha").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Método").Bold().FontColor(Colors.White);
                                    h.Cell().Background("#1a1a2e").Padding(5).Text("Monto").Bold().FontColor(Colors.White).AlignRight();
                                });
                                foreach (var rec in r.Recibos)
                                {
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(rec.NumeroRecibo);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(rec.NombreCliente);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(rec.FechaPago.ToString("dd/MM/yyyy"));
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text(rec.MetodoPago);
                                    table.Cell().BorderBottom(1).BorderColor("#eeeeee").Padding(5).Text($"S/ {rec.Monto:N2}").AlignRight();
                                }
                                table.Cell().ColumnSpan(4).Padding(5).Text("TOTAL INGRESOS:").Bold().AlignRight();
                                table.Cell().Background("#f5f5f5").Padding(5).Text($"S/ {r.IngresoTotal:N2}").Bold().AlignRight();
                            });
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span($"Reporte generado el {DateTime.Now:dd/MM/yyyy HH:mm} - Taller de Inyectores").FontSize(9).FontColor("#666666");
                    });
                });
            }).GeneratePdf();
        }
    }
}
