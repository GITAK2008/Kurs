// Services/EntityExcelService.cs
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
    // === ЛОКАЛЬНЫЙ РЕЗУЛЬТАТ ВАЛИДАЦИИ ===
    public class ExcelValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
    }

    public class EntityExcelService
    {
        static EntityExcelService()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Kurs");
        }

        // ============================================
        // ЭКСПОРТ
        // ============================================

        public async Task ExportPublishersAsync(string filePath, IEnumerable<Publisher> data)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Издатели");

            ws.Cells[1, 1].Value = "ID";
            ws.Cells[1, 2].Value = "Название";
            ws.Cells[1, 3].Value = "Город";
            FormatHeader(ws.Cells[1, 1, 1, 3]);

            int row = 2;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.PublisherId;
                ws.Cells[row, 2].Value = item.PublisherName;
                ws.Cells[row, 3].Value = item.PublisherCity;
                row++;
            }

            AutoFitColumns(ws, 3);
            await package.SaveAsAsync(new FileInfo(filePath));
        }

        public async Task ExportBooksAsync(string filePath, IEnumerable<Book> data)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Книги");

            ws.Cells[1, 1].Value = "Шифр";
            ws.Cells[1, 2].Value = "Автор";
            ws.Cells[1, 3].Value = "Название";
            ws.Cells[1, 4].Value = "Год";
            ws.Cells[1, 5].Value = "Цена";
            ws.Cells[1, 6].Value = "Экз.";
            ws.Cells[1, 7].Value = "Издатель ID";
            FormatHeader(ws.Cells[1, 1, 1, 7]);

            int row = 2;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.BookCipher;
                ws.Cells[row, 2].Value = item.FirstAuthor;
                ws.Cells[row, 3].Value = item.BookName;
                ws.Cells[row, 4].Value = item.YearOfPublication;
                ws.Cells[row, 5].Value = item.BookPrice;
                ws.Cells[row, 6].Value = item.NumberOfCopies;
                ws.Cells[row, 7].Value = item.PublisherId;
                row++;
            }

            AutoFitColumns(ws, 7);
            await package.SaveAsAsync(new FileInfo(filePath));
        }

        public async Task ExportReadersAsync(string filePath, IEnumerable<Reader> data)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Читатели");

            ws.Cells[1, 1].Value = "ID";
            ws.Cells[1, 2].Value = "Ф.И.О.";
            ws.Cells[1, 3].Value = "Адрес";
            ws.Cells[1, 4].Value = "Телефон";
            FormatHeader(ws.Cells[1, 1, 1, 4]);

            int row = 2;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.ReaderId;
                ws.Cells[row, 2].Value = item.ReaderFullName;
                ws.Cells[row, 3].Value = item.ReaderAddress;
                ws.Cells[row, 4].Value = item.ReaderPhone;
                row++;
            }

            AutoFitColumns(ws, 4);
            await package.SaveAsAsync(new FileInfo(filePath));
        }

        public async Task ExportLoansAsync(string filePath, IEnumerable<Loan> data)
        {
            using var package = new ExcelPackage();
            var ws = package.Workbook.Worksheets.Add("Выдачи");

            ws.Cells[1, 1].Value = "ID";
            ws.Cells[1, 2].Value = "Читатель ID";
            ws.Cells[1, 3].Value = "Шифр книги";
            ws.Cells[1, 4].Value = "Дата выдачи";
            ws.Cells[1, 5].Value = "Подпись";
            FormatHeader(ws.Cells[1, 1, 1, 5]);

            int row = 2;
            foreach (var item in data)
            {
                ws.Cells[row, 1].Value = item.LoanId;
                ws.Cells[row, 2].Value = item.ReaderId;
                ws.Cells[row, 3].Value = item.BookCipher;
                ws.Cells[row, 4].Value = item.DateOfIssue;
                ws.Cells[row, 4].Style.Numberformat.Format = "dd.MM.yyyy";
                ws.Cells[row, 5].Value = item.Signature;
                row++;
            }

            AutoFitColumns(ws, 5);
            await package.SaveAsAsync(new FileInfo(filePath));
        }

        // ============================================
        // ВАЛИДАЦИЯ ФОРМАТОВ (локальные методы)
        // ============================================

        private static ExcelValidationResult ValidateYearOfPublication(int? year, string lineRef)
        {
            if (!year.HasValue)
                return new ExcelValidationResult { IsValid = true };

            int y = year.Value;
            int currentYear = DateTime.Now.Year;

            if (y < 1000 || y > currentYear + 1)
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Год издания {y} вне допустимого диапазона (1000-{currentYear + 1})"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateBookPrice(int price, string lineRef)
        {
            if (price < 0)
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Цена не может быть отрицательной ({price})"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateNumberOfCopies(int copies, string lineRef)
        {
            if (copies < 0)
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Количество экземпляров не может быть отрицательным ({copies})"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateDateOfIssue(DateTime date, string lineRef)
        {
            var errors = new List<string>();

            if (date == default)
            {
                errors.Add("Дата выдачи не указана");
            }
            else
            {
                if (date > DateTime.Now.AddDays(1))
                    errors.Add($"Дата выдачи {date:dd.MM.yyyy} превышает текущую дату");

                if (date < new DateTime(1900, 1, 1))
                    errors.Add($"Дата выдачи {date:dd.MM.yyyy} слишком ранняя (мин. 01.01.1900)");
            }

            if (errors.Any())
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: {string.Join("; ", errors)}"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateSignature(string? signature, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(signature))
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Подпись обязательна"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidatePublisherName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Название издателя не может быть пустым"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateReaderFullName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: ФИО читателя обязательно"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateBookName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Название книги обязательно"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        private static ExcelValidationResult ValidateBookCipher(string? cipher, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(cipher))
            {
                return new ExcelValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Шифр книги обязателен"
                };
            }

            return new ExcelValidationResult { IsValid = true };
        }

        // ============================================
        // ПРОВЕРКА ДУБЛИРОВАНИЯ PK ВНУТРИ ФАЙЛА
        // ============================================

        private static List<string> FindDuplicatePublisherIds(List<Publisher> publishers)
        {
            return publishers
                .GroupBy(p => p.PublisherId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key.ToString())
                .ToList();
        }

        private static List<string> FindDuplicateBookCiphers(List<Book> books)
        {
            return books
                .GroupBy(b => b.BookCipher)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();
        }

        private static List<string> FindDuplicateReaderIds(List<Reader> readers)
        {
            return readers
                .GroupBy(r => r.ReaderId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key.ToString())
                .ToList();
        }

        private static List<string> FindDuplicateLoanIds(List<Loan> loans)
        {
            return loans
                .GroupBy(l => l.LoanId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key.ToString())
                .ToList();
        }

        // ============================================
        // ИМПОРТ (базовый)
        // ============================================

        public async Task<List<Publisher>> ImportPublishersAsync(string filePath)
        {
            var result = new List<Publisher>();
            using var package = new ExcelPackage(new FileInfo(filePath));
            var ws = package.Workbook.Worksheets[0];

            if (ws == null || ws.Dimension == null) return result;

            for (int row = 2; row <= ws.Dimension.End.Row; row++)
            {
                if (int.TryParse(ws.Cells[row, 1].Text, out int id))
                {
                    result.Add(new Publisher
                    {
                        PublisherId = id,
                        PublisherName = ws.Cells[row, 2].Text,
                        PublisherCity = ws.Cells[row, 3].Text
                    });
                }
            }
            return await Task.FromResult(result);
        }

        public async Task<List<Book>> ImportBooksAsync(string filePath)
        {
            var result = new List<Book>();
            using var package = new ExcelPackage(new FileInfo(filePath));
            var ws = package.Workbook.Worksheets[0];

            if (ws == null || ws.Dimension == null) return result;

            for (int row = 2; row <= ws.Dimension.End.Row; row++)
            {
                result.Add(new Book
                {
                    BookCipher = ws.Cells[row, 1].Text,
                    FirstAuthor = string.IsNullOrWhiteSpace(ws.Cells[row, 2].Text) ? null : ws.Cells[row, 2].Text,
                    BookName = ws.Cells[row, 3].Text,
                    YearOfPublication = int.TryParse(ws.Cells[row, 4].Text, out int year) ? year : null,
                    BookPrice = int.TryParse(ws.Cells[row, 5].Text, out int price) ? price : 0,
                    NumberOfCopies = int.TryParse(ws.Cells[row, 6].Text, out int copies) ? copies : 0,
                    PublisherId = int.TryParse(ws.Cells[row, 7].Text, out int pubId) ? pubId : 0
                });
            }
            return await Task.FromResult(result);
        }

        public async Task<List<Reader>> ImportReadersAsync(string filePath)
        {
            var result = new List<Reader>();
            using var package = new ExcelPackage(new FileInfo(filePath));
            var ws = package.Workbook.Worksheets[0];

            if (ws == null || ws.Dimension == null) return result;

            for (int row = 2; row <= ws.Dimension.End.Row; row++)
            {
                if (int.TryParse(ws.Cells[row, 1].Text, out int id))
                {
                    result.Add(new Reader
                    {
                        ReaderId = id,
                        ReaderFullName = string.IsNullOrWhiteSpace(ws.Cells[row, 2].Text) ? null : ws.Cells[row, 2].Text,
                        ReaderAddress = string.IsNullOrWhiteSpace(ws.Cells[row, 3].Text) ? null : ws.Cells[row, 3].Text,
                        ReaderPhone = string.IsNullOrWhiteSpace(ws.Cells[row, 4].Text) ? null : ws.Cells[row, 4].Text
                    });
                }
            }
            return await Task.FromResult(result);
        }

        public async Task<List<Loan>> ImportLoansAsync(string filePath)
        {
            var result = new List<Loan>();
            using var package = new ExcelPackage(new FileInfo(filePath));
            var ws = package.Workbook.Worksheets[0];

            if (ws == null || ws.Dimension == null) return result;

            for (int row = 2; row <= ws.Dimension.End.Row; row++)
            {
                if (int.TryParse(ws.Cells[row, 1].Text, out int loanId) &&
                    int.TryParse(ws.Cells[row, 2].Text, out int readerId))
                {
                    DateTime? date = null;
                    if (DateTime.TryParse(ws.Cells[row, 4].Text, out var parsedDate))
                        date = parsedDate;

                    result.Add(new Loan
                    {
                        LoanId = loanId,
                        ReaderId = readerId,
                        BookCipher = ws.Cells[row, 3].Text,
                        DateOfIssue = date ?? DateTime.Now,
                        Signature = ws.Cells[row, 5].Text
                    });
                }
            }
            return await Task.FromResult(result);
        }

        // ============================================
        // ИМПОРТ С ВАЛИДАЦИЕЙ (FK + форматы + дубли PK)
        // ============================================

        public async Task<(List<Publisher> Valid, List<(Publisher Publisher, string Error)> Invalid)> ImportPublishersWithValidationAsync(string filePath)
        {
            var allPublishers = await ImportPublishersAsync(filePath);
            var valid = new List<Publisher>();
            var invalid = new List<(Publisher, string)>();

            var duplicateIds = FindDuplicatePublisherIds(allPublishers);
            var duplicateIdSet = new HashSet<string>(duplicateIds);

            for (int i = 0; i < allPublishers.Count; i++)
            {
                var publisher = allPublishers[i];
                var lineRef = $"Строка {i + 2} (ID={publisher.PublisherId})";

                if (duplicateIdSet.Contains(publisher.PublisherId.ToString()))
                {
                    invalid.Add((publisher, $"{lineRef}: Дублирование PublisherId={publisher.PublisherId} в файле"));
                    continue;
                }

                var validation = ValidatePublisherName(publisher.PublisherName, lineRef);
                if (validation.IsValid)
                    valid.Add(publisher);
                else
                    invalid.Add((publisher, validation.ErrorMessage));
            }

            return (valid, invalid);
        }

        public async Task<(List<Book> Valid, List<(Book Book, string Error)> Invalid)> ImportBooksWithValidationAsync(string filePath)
        {
            var allBooks = await ImportBooksAsync(filePath);
            var valid = new List<Book>();
            var invalid = new List<(Book, string)>();

            var duplicateCiphers = FindDuplicateBookCiphers(allBooks);
            var duplicateCipherSet = new HashSet<string>(duplicateCiphers);

            using var db = new AppDbContext();

            for (int i = 0; i < allBooks.Count; i++)
            {
                var book = allBooks[i];
                var lineRef = $"Строка {i + 2} (Шифр={book.BookCipher})";

                if (duplicateCipherSet.Contains(book.BookCipher))
                {
                    invalid.Add((book, $"{lineRef}: Дублирование BookCipher='{book.BookCipher}' в файле"));
                    continue;
                }

                var errors = new List<string>();

                // FK проверка — с lineRef
                var publisherExists = await db.Publishers.FindAsync(book.PublisherId);
                if (publisherExists == null)
                    errors.Add($"{lineRef}: Издатель ID={book.PublisherId} не найден");

                var cipherValidation = ValidateBookCipher(book.BookCipher, lineRef);
                if (!cipherValidation.IsValid) errors.Add(cipherValidation.ErrorMessage);

                var nameValidation = ValidateBookName(book.BookName, lineRef);
                if (!nameValidation.IsValid) errors.Add(nameValidation.ErrorMessage);

                var yearValidation = ValidateYearOfPublication(book.YearOfPublication, lineRef);
                if (!yearValidation.IsValid) errors.Add(yearValidation.ErrorMessage);

                var priceValidation = ValidateBookPrice(book.BookPrice, lineRef);
                if (!priceValidation.IsValid) errors.Add(priceValidation.ErrorMessage);

                var copiesValidation = ValidateNumberOfCopies(book.NumberOfCopies, lineRef);
                if (!copiesValidation.IsValid) errors.Add(copiesValidation.ErrorMessage);

                if (errors.Any())
                    invalid.Add((book, string.Join("; ", errors)));
                else
                    valid.Add(book);
            }

            return (valid, invalid);
        }

        public async Task<(List<Reader> Valid, List<(Reader Reader, string Error)> Invalid)> ImportReadersWithValidationAsync(string filePath)
        {
            var allReaders = await ImportReadersAsync(filePath);
            var valid = new List<Reader>();
            var invalid = new List<(Reader, string)>();

            var duplicateIds = FindDuplicateReaderIds(allReaders);
            var duplicateIdSet = new HashSet<string>(duplicateIds);

            for (int i = 0; i < allReaders.Count; i++)
            {
                var reader = allReaders[i];
                var lineRef = $"Строка {i + 2} (ID={reader.ReaderId})";

                if (duplicateIdSet.Contains(reader.ReaderId.ToString()))
                {
                    invalid.Add((reader, $"{lineRef}: Дублирование ReaderId={reader.ReaderId} в файле"));
                    continue;
                }

                var validation = ValidateReaderFullName(reader.ReaderFullName, lineRef);
                if (validation.IsValid)
                    valid.Add(reader);
                else
                    invalid.Add((reader, validation.ErrorMessage));
            }

            return (valid, invalid);
        }

        public async Task<(List<Loan> Valid, List<(Loan Loan, string Error)> Invalid)> ImportLoansWithValidationAsync(string filePath)
        {
            var allLoans = await ImportLoansAsync(filePath);
            var valid = new List<Loan>();
            var invalid = new List<(Loan, string)>();

            var duplicateIds = FindDuplicateLoanIds(allLoans);
            var duplicateIdSet = new HashSet<string>(duplicateIds);

            using var db = new AppDbContext();

            for (int i = 0; i < allLoans.Count; i++)
            {
                var loan = allLoans[i];
                var lineRef = $"Строка {i + 2} (ID={loan.LoanId})";

                if (duplicateIdSet.Contains(loan.LoanId.ToString()))
                {
                    invalid.Add((loan, $"{lineRef}: Дублирование LoanId={loan.LoanId} в файле"));
                    continue;
                }

                var errors = new List<string>();

                // FK проверки — с lineRef
                var readerExists = await db.Readers.FindAsync(loan.ReaderId);
                if (readerExists == null)
                    errors.Add($"{lineRef}: Читатель ID={loan.ReaderId} не найден");

                var bookExists = await db.Books.FindAsync(loan.BookCipher);
                if (bookExists == null)
                    errors.Add($"{lineRef}: Книга '{loan.BookCipher}' не найдена");

                var dateValidation = ValidateDateOfIssue(loan.DateOfIssue, lineRef);
                if (!dateValidation.IsValid) errors.Add(dateValidation.ErrorMessage);

                var signValidation = ValidateSignature(loan.Signature, lineRef);
                if (!signValidation.IsValid) errors.Add(signValidation.ErrorMessage);

                if (errors.Any())
                    invalid.Add((loan, string.Join("; ", errors)));
                else
                    valid.Add(loan);
            }

            return (valid, invalid);
        }

        // ============================================
        // ФОРМАТИРОВАНИЕ
        // ============================================

        private static void FormatHeader(ExcelRange range)
        {
            range.Style.Font.Bold = true;
            range.Style.Font.Color.SetColor(Color.White);
            range.Style.Fill.PatternType = ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(33, 150, 243));
            range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
        }

        private static void AutoFitColumns(ExcelWorksheet ws, int count)
        {
            for (int i = 1; i <= count; i++)
            {
                ws.Column(i).AutoFit();
                if (ws.Column(i).Width < 10) ws.Column(i).Width = 10;
            }
        }
    }
}