using Kurs.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class PdfExportService
    {
        public PdfExportService()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // Отчёт 1: Сводка по издательствам
        public async Task ExportPublisherSummaryAsync(
            string filePath,
            List<PublisherSummaryReport> data)
        {
            var totalBooks = data.Sum(x => x.BookCount);
            var totalValue = data.Sum(x => x.TotalFundValue);
            var totalLoans = data.Sum(x => x.LoanCount);

            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Element(h => BuildHeader(h, "Отчёт: Сводка по издательствам"));

                        page.Content().Column(col =>
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(40);   // ID
                                    c.RelativeColumn(2);    // Название
                                    c.RelativeColumn(1);    // Город
                                    c.ConstantColumn(60);   // Книг
                                    c.ConstantColumn(100);  // Стоимость
                                    c.ConstantColumn(60);   // Выдач
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("ID").Bold();
                                    h.Cell().Text("Издательство").Bold();
                                    h.Cell().Text("Город").Bold();
                                    h.Cell().Text("Книг").Bold();
                                    h.Cell().Text("Стоимость, руб.").Bold();
                                    h.Cell().Text("Выдач").Bold();
                                });

                                foreach (var item in data)
                                {
                                    table.Cell().Text(item.PublisherId.ToString());
                                    table.Cell().Text(item.PublisherName ?? "-");
                                    table.Cell().Text(item.PublisherCity ?? "-");
                                    table.Cell().Text(item.BookCount.ToString());
                                    table.Cell().Text(item.TotalFundValue.ToString("N0"));
                                    table.Cell().Text(item.LoanCount.ToString());
                                }
                            });

                            // Итоги
                            col.Item().PaddingTop(15).LineHorizontal(2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text("ИТОГО:").Bold().FontSize(11);
                                row.ConstantItem(60).Text(totalBooks.ToString()).Bold();
                                row.ConstantItem(100).Text(totalValue.ToString("N0") + " руб.").Bold();
                                row.ConstantItem(60).Text(totalLoans.ToString()).Bold();
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Сформировано: ").FontSize(8);
                            txt.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(8);
                        });
                    });
                }).GeneratePdf(filePath);
            });
        }

        // Отчёт 2: Рейтинг книг
        public async Task ExportBookRatingAsync(
            string filePath,
            List<BookRatingReport> data)
        {
            var totalLoans = data.Sum(x => x.TotalLoans);

            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Element(h => BuildHeader(h, "Отчёт: Рейтинг книг по выдаваемости"));

                        page.Content().Column(col =>
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(80);   // Шифр
                                    c.RelativeColumn(3);      // Название
                                    c.RelativeColumn(2);      // Автор
                                    c.ConstantColumn(80);   // Выдач
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("Шифр").Bold();
                                    h.Cell().Text("Название книги").Bold();
                                    h.Cell().Text("Автор").Bold();
                                    h.Cell().Text("Всего выдач").Bold();
                                });

                                foreach (var item in data)
                                {
                                    table.Cell().Text(item.BookCipher);
                                    table.Cell().Text(item.BookName);
                                    table.Cell().Text(item.FirstAuthor ?? "-");
                                    table.Cell().Text(item.TotalLoans.ToString());
                                }
                            });

                            col.Item().PaddingTop(15).LineHorizontal(2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text("ВСЕГО ВЫДАЧ ПО ВСЕМ КНИГАМ:").Bold().FontSize(11);
                                row.ConstantItem(80).Text(totalLoans.ToString()).Bold();
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Сформировано: ").FontSize(8);
                            txt.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(8);
                        });
                    });
                }).GeneratePdf(filePath);
            });
        }

        // Отчёт 3: Читательская активность
        public async Task ExportReaderActivityAsync(
            string filePath,
            List<ReaderActivityReport> data)
        {
            var totalBooks = data.Sum(x => x.BooksTaken);

            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Element(h => BuildHeader(h, "Отчёт: Читательская активность"));

                        page.Content().Column(col =>
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(40);   // ID
                                    c.RelativeColumn(3);      // ФИО
                                    c.RelativeColumn(2);      // Телефон
                                    c.ConstantColumn(80);     // Книг
                                    c.ConstantColumn(100);    // Последняя выдача
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("ID").Bold();
                                    h.Cell().Text("Ф.И.О.").Bold();
                                    h.Cell().Text("Телефон").Bold();
                                    h.Cell().Text("Книг взято").Bold();
                                    h.Cell().Text("Последняя выдача").Bold();
                                });

                                foreach (var item in data)
                                {
                                    table.Cell().Text(item.ReaderId.ToString());
                                    table.Cell().Text(item.ReaderFullName ?? "-");
                                    table.Cell().Text(item.ReaderPhone ?? "-");
                                    table.Cell().Text(item.BooksTaken.ToString());
                                    table.Cell().Text(item.LastLoanDate?.ToString("dd.MM.yyyy") ?? "-");
                                }
                            });

                            col.Item().PaddingTop(15).LineHorizontal(2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text("ВСЕГО КНИГ ВЗЯТО:").Bold().FontSize(11);
                                row.ConstantItem(80).Text(totalBooks.ToString()).Bold();
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Сформировано: ").FontSize(8);
                            txt.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(8);
                        });
                    });
                }).GeneratePdf(filePath);
            });
        }

        // Отчёт 4: Невостребованные книги
        public async Task ExportUnclaimedBooksAsync(
            string filePath,
            List<UnclaimedBookReport> data)
        {
            var totalCopies = data.Sum(x => x.NumberOfCopies);

            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Element(h => BuildHeader(h, "Отчёт: Невостребованные книги (без выдач)"));

                        page.Content().Column(col =>
                        {
                            col.Item().Text($"Количество невостребованных книг: {data.Count}")
                                .Bold().FontSize(11).FontColor(Colors.Red.Medium);

                            col.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(80);   // Шифр
                                    c.RelativeColumn(3);      // Название
                                    c.RelativeColumn(2);      // Автор
                                    c.ConstantColumn(60);     // Экз.
                                    c.RelativeColumn(2);      // Издательство
                                    c.ConstantColumn(60);     // Год
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("Шифр").Bold();
                                    h.Cell().Text("Название").Bold();
                                    h.Cell().Text("Автор").Bold();
                                    h.Cell().Text("Экз.").Bold();
                                    h.Cell().Text("Издательство").Bold();
                                    h.Cell().Text("Год").Bold();
                                });

                                foreach (var item in data)
                                {
                                    table.Cell().Text(item.BookCipher);
                                    table.Cell().Text(item.BookName);
                                    table.Cell().Text(item.FirstAuthor ?? "-");
                                    table.Cell().Text(item.NumberOfCopies.ToString());
                                    table.Cell().Text(item.PublisherName ?? "-");
                                    table.Cell().Text(item.YearOfPublication?.ToString() ?? "-");
                                }
                            });

                            col.Item().PaddingTop(15).LineHorizontal(2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text("ВСЕГО ЭКЗЕМПЛЯРОВ:").Bold().FontSize(11);
                                row.ConstantItem(60).Text(totalCopies.ToString()).Bold();
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Сформировано: ").FontSize(8);
                            txt.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(8);
                        });
                    });
                }).GeneratePdf(filePath);
            });
        }

        // Отчёт 5: Должники
        public async Task ExportDebtorsAsync(
            string filePath,
            List<DebtorReport> data)
        {
            var maxOverdue = data.Any() ? data.Max(x => x.DaysOverdue) : 0;
            var avgOverdue = data.Any() ? (int)data.Average(x => x.DaysOverdue) : 0;

            await Task.Run(() =>
            {
                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.DefaultTextStyle(x => x.FontSize(10));

                        page.Header().Element(h => BuildHeader(h, "Отчёт: Должники (просрочка > 30 дней)"));

                        page.Content().Column(col =>
                        {
                            col.Item().Text($"Количество должников: {data.Count}")
                                .Bold().FontSize(11).FontColor(Colors.Red.Medium);

                            col.Item().PaddingTop(10).Table(table =>
                            {
                                table.ColumnsDefinition(c =>
                                {
                                    c.ConstantColumn(40);   // ID
                                    c.RelativeColumn(2f);    // ФИО
                                    c.RelativeColumn(1.5f);  // Телефон
                                    c.ConstantColumn(80);   // Шифр книги
                                    c.RelativeColumn(2f);    // Название
                                    c.ConstantColumn(90);   // Дата выдачи
                                    c.ConstantColumn(90);   // Просрочено
                                });

                                table.Header(h =>
                                {
                                    h.Cell().Text("ID").Bold();
                                    h.Cell().Text("Ф.И.О.").Bold();
                                    h.Cell().Text("Телефон").Bold();
                                    h.Cell().Text("Шифр книги").Bold();
                                    h.Cell().Text("Название книги").Bold();
                                    h.Cell().Text("Дата выдачи").Bold();
                                    h.Cell().Text("Просрочено, дн.").Bold()
                                        .FontColor(Colors.Red.Darken2);
                                });

                                foreach (var item in data)
                                {
                                    var overdueColor = item.DaysOverdue > 60 ? Colors.Red.Medium : Colors.Black;

                                    table.Cell().Text(item.ReaderId.ToString());
                                    table.Cell().Text(item.ReaderFullName ?? "-");
                                    table.Cell().Text(item.ReaderPhone ?? "-");
                                    table.Cell().Text(item.BookCipher);
                                    table.Cell().Text(item.BookName);
                                    table.Cell().Text(item.DateOfIssue.ToString("dd.MM.yyyy"));
                                    table.Cell().Text(item.DaysOverdue.ToString())
                                        .FontColor(overdueColor).Bold();
                                }
                            });

                            col.Item().PaddingTop(15).LineHorizontal(2);
                            col.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text("МАКСИМАЛЬНАЯ ПРОСРОЧКА:").Bold().FontSize(11);
                                row.ConstantItem(90).Text($"{maxOverdue} дн.").Bold().FontColor(Colors.Red.Medium);
                            });
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text("СРЕДНЯЯ ПРОСРОЧКА:").Bold().FontSize(11);
                                row.ConstantItem(90).Text($"{avgOverdue} дн.").Bold();
                            });
                        });

                        page.Footer().AlignCenter().Text(txt =>
                        {
                            txt.Span("Сформировано: ").FontSize(8);
                            txt.Span(DateTime.Now.ToString("dd.MM.yyyy HH:mm")).FontSize(8);
                        });
                    });
                }).GeneratePdf(filePath);
            });
        }

        private static void BuildHeader(IContainer container, string title)
        {
            container.Background(Colors.Blue.Darken2).Padding(10).Row(row =>
            {
                row.RelativeItem().Text(title)
                    .FontSize(14).Bold().FontColor(Colors.White);
            });
        }
    }
}