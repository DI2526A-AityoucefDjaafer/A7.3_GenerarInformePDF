using AitYouefDjaafer.Models;
using Microsoft.Win32;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.ObjectModel;
using System.Windows;

namespace AitYouefDjaafer.Services
{
    public class ReporteServicio
    {
        public void GenerateInvoice(ObservableCollection<Libro> listaLibros)
        { 

            var dialog = new SaveFileDialog
            {
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = $"Informe Biblioteca.pdf"
            };

            if (dialog.ShowDialog() != true) return;

            try
            {
                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(2, Unit.Centimetre);
                        page.Header().Text("Biblioteca").FontSize(18).Bold().AlignCenter();

                        page.Content().Element(content =>
                        {
                            content.Column(column =>
                            {
                                column.Item().Text($"Libros (total: {listaLibros.Count})").FontSize(14).Bold();

                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(40);
                                        columns.RelativeColumn();
                                        columns.RelativeColumn();
                                        columns.ConstantColumn(50);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Id").Bold();
                                        header.Cell().Element(CellStyle).Text("Título").Bold();
                                        header.Cell().Element(CellStyle).Text("Autor").Bold();
                                        header.Cell().Element(CellStyle).Text("Baja").Bold().AlignCenter();
                                    });

                                    foreach (var libro in listaLibros)
                                    {
                                        table.Cell().Element(CellStyle).Text(libro.Id.ToString());
                                        table.Cell().Element(CellStyle).Text(libro.Titulo ?? string.Empty);
                                        table.Cell().Element(CellStyle).Text(libro.Autor ?? string.Empty);
                                        table.Cell().Element(CellStyle).AlignCenter().Text(libro.Baja ? "Sí" : "No");
                                    }
                                });
                            });
                        });

                        page.Footer().AlignCenter().Text(x =>
                        {
                            x.Span("Página ");
                            x.CurrentPageNumber();
                        });
                    });
                });

                document.GeneratePdf(dialog.FileName);

                MessageBox.Show("PDF generado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generando PDF:\n\n{ex}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static IContainer CellStyle(IContainer container)
        {
            return container.Padding(5).Border(1).BorderColor(Colors.Black);
        }
    }
}
