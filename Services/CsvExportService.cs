using Kurs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class CsvExportService
    {
        public async Task ExportPublisherSummaryAsync(
            string filePath,
            IEnumerable<PublisherSummaryReport> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID;Название;Город;Книг;Суммарная стоимость, руб.;Выдач");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.PublisherId};" +
                    $"{Escape(item.PublisherName)};" +
                    $"{Escape(item.PublisherCity)};" +
                    $"{item.BookCount};" +
                    $"{item.TotalFundValue};" +
                    $"{item.LoanCount}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        public async Task ExportBookRatingAsync(
            string filePath,
            IEnumerable<BookRatingReport> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Шифр;Название книги;Автор;Всего выдач");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{Escape(item.BookCipher)};" +
                    $"{Escape(item.BookName)};" +
                    $"{Escape(item.FirstAuthor)};" +
                    $"{item.TotalLoans}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        public async Task ExportReaderActivityAsync(
            string filePath,
            IEnumerable<ReaderActivityReport> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID;Ф.И.О. читателя;Телефон;Книг взято;Последняя дата выдачи");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.ReaderId};" +
                    $"{Escape(item.ReaderFullName)};" +
                    $"{Escape(item.ReaderPhone)};" +
                    $"{item.BooksTaken};" +
                    $"{item.LastLoanDate:dd.MM.yyyy}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        public async Task ExportUnclaimedBooksAsync(
            string filePath,
            IEnumerable<UnclaimedBookReport> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Шифр;Название книги;Автор;Экземпляров;Издательство;Год издания");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{Escape(item.BookCipher)};" +
                    $"{Escape(item.BookName)};" +
                    $"{Escape(item.FirstAuthor)};" +
                    $"{item.NumberOfCopies};" +
                    $"{Escape(item.PublisherName)};" +
                    $"{item.YearOfPublication}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        public async Task ExportDebtorsAsync(
            string filePath,
            IEnumerable<DebtorReport> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID читателя;Ф.И.О. должника;Телефон;Шифр книги;Название книги;Дата выдачи;Просрочено, дней");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.ReaderId};" +
                    $"{Escape(item.ReaderFullName)};" +
                    $"{Escape(item.ReaderPhone)};" +
                    $"{Escape(item.BookCipher)};" +
                    $"{Escape(item.BookName)};" +
                    $"{item.DateOfIssue:dd.MM.yyyy};" +
                    $"{item.DaysOverdue}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        // Экранирование значений с разделителями и кавычками
        private static string Escape(string? value)
        {
            if (string.IsNullOrEmpty(value))
                return string.Empty;

            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
            {
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            }

            return value;
        }
    }
}