using Kurs.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class ExcelExportService
    {
        static ExcelExportService()
        {
            // EPPlus 8+: лицензия устанавливается один раз в статическом конструкторе
            // или в Program.cs / App.axaml.cs при старте приложения
            ExcelPackage.License.SetNonCommercialPersonal("Your Name");
        }

        public ExcelExportService()
        {
        }

        // ... (все методы экспорта без изменений) ...

        // Отчёт 1: Сводка по издательствам
        public async Task ExportPublisherSummaryAsync(
            string filePath,
            List<PublisherSummaryReport> data)
        {
            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Сводка по издательствам");

            // Заголовки
            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Издательство";
            worksheet.Cells[1, 3].Value = "Город";
            worksheet.Cells[1, 4].Value = "Книг";
            worksheet.Cells[1, 5].Value = "Суммарная стоимость, руб.";
            worksheet.Cells[1, 6].Value = "Выдач";

            FormatHeader(worksheet.Cells[1, 1, 1, 6]);

            // Данные
            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.PublisherId;
                worksheet.Cells[row, 2].Value = item.PublisherName;
                worksheet.Cells[row, 3].Value = item.PublisherCity;
                worksheet.Cells[row, 4].Value = item.BookCount;
                worksheet.Cells[row, 5].Value = item.TotalFundValue;
                worksheet.Cells[row, 6].Value = item.LoanCount;

                // Денежный формат
                worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0";

                row++;
            }

            // Итоги
            row++;
            worksheet.Cells[row, 1].Value = "ИТОГО:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 4].Value = data.Sum(x => x.BookCount);
            worksheet.Cells[row, 4].Style.Font.Bold = true;
            worksheet.Cells[row, 5].Value = data.Sum(x => x.TotalFundValue);
            worksheet.Cells[row, 5].Style.Font.Bold = true;
            worksheet.Cells[row, 5].Style.Numberformat.Format = "#,##0";
            worksheet.Cells[row, 6].Value = data.Sum(x => x.LoanCount);
            worksheet.Cells[row, 6].Style.Font.Bold = true;

            AutoFitColumns(worksheet, 6);

            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // Отчёт 2: Рейтинг книг
        public async Task ExportBookRatingAsync(
            string filePath,
            List<BookRatingReport> data)
        {
            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Рейтинг книг");

            worksheet.Cells[1, 1].Value = "Шифр";
            worksheet.Cells[1, 2].Value = "Название книги";
            worksheet.Cells[1, 3].Value = "Автор";
            worksheet.Cells[1, 4].Value = "Всего выдач";

            FormatHeader(worksheet.Cells[1, 1, 1, 4]);

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.BookCipher;
                worksheet.Cells[row, 2].Value = item.BookName;
                worksheet.Cells[row, 3].Value = item.FirstAuthor;
                worksheet.Cells[row, 4].Value = item.TotalLoans;

                row++;
            }

            // Итоги
            row++;
            worksheet.Cells[row, 1].Value = "ВСЕГО ВЫДАЧ:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 4].Value = data.Sum(x => x.TotalLoans);
            worksheet.Cells[row, 4].Style.Font.Bold = true;

            AutoFitColumns(worksheet, 4);

            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // Отчёт 3: Читательская активность
        public async Task ExportReaderActivityAsync(
            string filePath,
            List<ReaderActivityReport> data)
        {
            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Читательская активность");

            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Ф.И.О. читателя";
            worksheet.Cells[1, 3].Value = "Телефон";
            worksheet.Cells[1, 4].Value = "Книг взято";
            worksheet.Cells[1, 5].Value = "Последняя дата выдачи";

            FormatHeader(worksheet.Cells[1, 1, 1, 5]);

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.ReaderId;
                worksheet.Cells[row, 2].Value = item.ReaderFullName;
                worksheet.Cells[row, 3].Value = item.ReaderPhone;
                worksheet.Cells[row, 4].Value = item.BooksTaken;
                worksheet.Cells[row, 5].Value = item.LastLoanDate;
                worksheet.Cells[row, 5].Style.Numberformat.Format = "dd.MM.yyyy";

                row++;
            }

            // Итоги
            row++;
            worksheet.Cells[row, 1].Value = "ВСЕГО КНИГ ВЗЯТО:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 4].Value = data.Sum(x => x.BooksTaken);
            worksheet.Cells[row, 4].Style.Font.Bold = true;

            AutoFitColumns(worksheet, 5);

            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // Отчёт 4: Невостребованные книги
        public async Task ExportUnclaimedBooksAsync(
            string filePath,
            List<UnclaimedBookReport> data)
        {
            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Невостребованные книги");

            worksheet.Cells[1, 1].Value = "Шифр";
            worksheet.Cells[1, 2].Value = "Название книги";
            worksheet.Cells[1, 3].Value = "Автор";
            worksheet.Cells[1, 4].Value = "Экз.";
            worksheet.Cells[1, 5].Value = "Издательство";
            worksheet.Cells[1, 6].Value = "Год изд.";

            FormatHeader(worksheet.Cells[1, 1, 1, 6]);

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.BookCipher;
                worksheet.Cells[row, 2].Value = item.BookName;
                worksheet.Cells[row, 3].Value = item.FirstAuthor;
                worksheet.Cells[row, 4].Value = item.NumberOfCopies;
                worksheet.Cells[row, 5].Value = item.PublisherName;
                worksheet.Cells[row, 6].Value = item.YearOfPublication;

                row++;
            }

            // Итоги
            row++;
            worksheet.Cells[row, 1].Value = "ВСЕГО ЭКЗЕМПЛЯРОВ:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 4].Value = data.Sum(x => x.NumberOfCopies);
            worksheet.Cells[row, 4].Style.Font.Bold = true;

            AutoFitColumns(worksheet, 6);

            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // Отчёт 5: Должники
        public async Task ExportDebtorsAsync(
            string filePath,
            List<DebtorReport> data)
        {
            using var package = new ExcelPackage();

            var worksheet = package.Workbook.Worksheets.Add("Должники");

            worksheet.Cells[1, 1].Value = "ID";
            worksheet.Cells[1, 2].Value = "Ф.И.О. должника";
            worksheet.Cells[1, 3].Value = "Телефон";
            worksheet.Cells[1, 4].Value = "Шифр книги";
            worksheet.Cells[1, 5].Value = "Название книги";
            worksheet.Cells[1, 6].Value = "Дата выдачи";
            worksheet.Cells[1, 7].Value = "Просрочено, дней";

            FormatHeader(worksheet.Cells[1, 1, 1, 7]);

            int row = 2;
            foreach (var item in data)
            {
                worksheet.Cells[row, 1].Value = item.ReaderId;
                worksheet.Cells[row, 2].Value = item.ReaderFullName;
                worksheet.Cells[row, 3].Value = item.ReaderPhone;
                worksheet.Cells[row, 4].Value = item.BookCipher;
                worksheet.Cells[row, 5].Value = item.BookName;
                worksheet.Cells[row, 6].Value = item.DateOfIssue;
                worksheet.Cells[row, 6].Style.Numberformat.Format = "dd.MM.yyyy";
                worksheet.Cells[row, 7].Value = item.DaysOverdue;

                // Красный цвет для сильной просрочки
                if (item.DaysOverdue > 60)
                {
                    worksheet.Cells[row, 7].Style.Font.Color.SetColor(Color.Red);
                    worksheet.Cells[row, 7].Style.Font.Bold = true;
                }

                row++;
            }

            // Итоги
            row++;
            worksheet.Cells[row, 1].Value = "МАКС. ПРОСРОЧКА:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 7].Value = data.Any() ? data.Max(x => x.DaysOverdue) : 0;
            worksheet.Cells[row, 7].Style.Font.Bold = true;
            worksheet.Cells[row, 7].Style.Font.Color.SetColor(Color.Red);

            row++;
            worksheet.Cells[row, 1].Value = "СРЕДНЯЯ ПРОСРОЧКА:";
            worksheet.Cells[row, 1].Style.Font.Bold = true;
            worksheet.Cells[row, 7].Value = data.Any() ? (int)data.Average(x => x.DaysOverdue) : 0;
            worksheet.Cells[row, 7].Style.Font.Bold = true;

            AutoFitColumns(worksheet, 7);

            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // Форматирование заголовков
        private static void FormatHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(33, 150, 243)); // #2196F3
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
        }

        // Автоподбор ширины колонок
        private static void AutoFitColumns(ExcelWorksheet worksheet, int columnCount)
        {
            for (int i = 1; i <= columnCount; i++)
            {
                worksheet.Column(i).AutoFit();
                // Минимальная ширина
                if (worksheet.Column(i).Width < 10)
                    worksheet.Column(i).Width = 10;
            }
        }
    }
}