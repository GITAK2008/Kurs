// Services/EntityCsvExportService.cs
using Kurs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class EntityCsvExportService
    {
        // === ИЗДАТЕЛИ ===
        public async Task ExportPublishersAsync(string filePath, IEnumerable<Publisher> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID;Название;Город");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.PublisherId};" +
                    $"{Escape(item.PublisherName)};" +
                    $"{Escape(item.PublisherCity)}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        // === КНИГИ ===
        public async Task ExportBooksAsync(string filePath, IEnumerable<Book> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Шифр;Автор;Название;Год издания;Цена;Экземпляров;ID издателя");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{Escape(item.BookCipher)};" +
                    $"{Escape(item.FirstAuthor)};" +
                    $"{Escape(item.BookName)};" +
                    $"{item.YearOfPublication};" +
                    $"{item.BookPrice};" +
                    $"{item.NumberOfCopies};" +
                    $"{item.PublisherId}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        // === ЧИТАТЕЛИ ===
        public async Task ExportReadersAsync(string filePath, IEnumerable<Reader> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID;Ф.И.О.;Адрес;Телефон");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.ReaderId};" +
                    $"{Escape(item.ReaderFullName)};" +
                    $"{Escape(item.ReaderAddress)};" +
                    $"{Escape(item.ReaderPhone)}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

        // === ВЫДАЧИ ===
        public async Task ExportLoansAsync(string filePath, IEnumerable<Loan> data)
        {
            var csv = new StringBuilder();
            csv.AppendLine("ID выдачи;ID читателя;Шифр книги;Дата выдачи;Подпись");

            foreach (var item in data)
            {
                csv.AppendLine(
                    $"{item.LoanId};" +
                    $"{item.ReaderId};" +
                    $"{Escape(item.BookCipher)};" +
                    $"{item.DateOfIssue:dd.MM.yyyy};" +
                    $"{Escape(item.Signature)}");
            }

            await File.WriteAllTextAsync(filePath, csv.ToString(), Encoding.UTF8);
        }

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