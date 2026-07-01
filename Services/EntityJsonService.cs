// Services/EntityJsonService.cs
using Kurs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Kurs.Services
{
    // === ЕДИНЫЙ КОНТЕЙНЕР ДЛЯ ВСЕЙ БД ===
    public class DatabaseSnapshot
    {
        public List<Publisher> Publishers { get; set; } = new();
        public List<Book> Books { get; set; } = new();
        public List<Reader> Readers { get; set; } = new();
        public List<Loan> Loans { get; set; } = new();
    }

    public class EntityJsonService
    {
        private readonly JsonSerializerOptions _serializeOptions;
        private readonly JsonSerializerOptions _deserializeOptions;

        public EntityJsonService()
        {
            _serializeOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };

            _deserializeOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            };
        }

        // ============================================
        // ЭКСПОРТ ВСЕЙ БД В ОДИН JSON
        // ============================================

        public async Task ExportDatabaseAsync(string filePath,
            IEnumerable<Publisher> publishers,
            IEnumerable<Book> books,
            IEnumerable<Reader> readers,
            IEnumerable<Loan> loans)
        {
            var snapshot = new DatabaseSnapshot
            {
                Publishers = publishers.ToList(),
                Books = books.ToList(),
                Readers = readers.ToList(),
                Loans = loans.ToList()
            };

            var json = JsonSerializer.Serialize(snapshot, _serializeOptions);
            await File.WriteAllTextAsync(filePath, json);
        }

        // ============================================
        // ИМПОРТ ВСЕЙ БД ИЗ ОДНОГО JSON
        // ============================================

        public async Task<DatabaseSnapshot> ImportDatabaseAsync(string filePath)
        {
            var json = await File.ReadAllTextAsync(filePath);
            return JsonSerializer.Deserialize<DatabaseSnapshot>(json, _deserializeOptions)
                   ?? new DatabaseSnapshot();
        }

        // ============================================
        // ПОЛНАЯ ВАЛИДАЦИЯ СНИМКА
        // ============================================

        public ValidationResult ValidateSnapshot(DatabaseSnapshot snapshot)
        {
            var result = new ValidationResult();
            var publisherIds = snapshot.Publishers.Select(p => p.PublisherId).ToHashSet();
            var bookCiphers = snapshot.Books.Select(b => b.BookCipher).ToHashSet();
            var readerIds = snapshot.Readers.Select(r => r.ReaderId).ToHashSet();
            var loanIds = snapshot.Loans.Select(l => l.LoanId).ToHashSet();

            // Отслеживаем дубли первичных ключей
            var duplicatePublisherIds = snapshot.Publishers
                .GroupBy(p => p.PublisherId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            var duplicateBookCiphers = snapshot.Books
                .GroupBy(b => b.BookCipher)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            var duplicateReaderIds = snapshot.Readers
                .GroupBy(r => r.ReaderId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            var duplicateLoanIds = snapshot.Loans
                .GroupBy(l => l.LoanId)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToHashSet();

            // === ВАЛИДАЦИЯ ИЗДАТЕЛЕЙ ===
            for (int i = 0; i < snapshot.Publishers.Count; i++)
            {
                var publisher = snapshot.Publishers[i];
                var lineRef = $"Publishers[{i}] (ID={publisher.PublisherId})";
                bool isValid = true;

                // Проверка дублирования PK
                if (duplicatePublisherIds.Contains(publisher.PublisherId))
                {
                    result.Errors.Add($"{lineRef}: Дублирование PublisherId={publisher.PublisherId}");
                    isValid = false;
                }

                // Валидация форматов
                if (string.IsNullOrWhiteSpace(publisher.PublisherName))
                {
                    result.Errors.Add($"{lineRef}: Название издателя не может быть пустым");
                    isValid = false;
                }

                if (isValid)
                {
                    result.ValidPublishers.Add(publisher);
                }
                else
                {
                    result.InvalidPublishers.Add(publisher);
                }
            }

            // === ВАЛИДАЦИЯ КНИГ ===
            for (int i = 0; i < snapshot.Books.Count; i++)
            {
                var book = snapshot.Books[i];
                var lineRef = $"Books[{i}] (Cipher={book.BookCipher})";
                bool isValid = true;

                // Проверка дублирования PK
                if (duplicateBookCiphers.Contains(book.BookCipher))
                {
                    result.Errors.Add($"{lineRef}: Дублирование BookCipher='{book.BookCipher}'");
                    isValid = false;
                }

                // Проверка существования внешнего ключа (Publisher)
                if (!publisherIds.Contains(book.PublisherId))
                {
                    result.Errors.Add($"{lineRef}: Издатель ID={book.PublisherId} не найден");
                    isValid = false;
                }

                // Валидация форматов
                if (string.IsNullOrWhiteSpace(book.BookCipher))
                {
                    result.Errors.Add($"{lineRef}: Шифр книги обязателен");
                    isValid = false;
                }

                if (string.IsNullOrWhiteSpace(book.BookName))
                {
                    result.Errors.Add($"{lineRef}: Название книги обязательно");
                    isValid = false;
                }

                // Валидация года издания
                if (book.YearOfPublication.HasValue)
                {
                    int year = book.YearOfPublication.Value;
                    int currentYear = DateTime.Now.Year;
                    if (year < 1000 || year > currentYear + 1)
                    {
                        result.Errors.Add($"{lineRef}: Год издания {year} вне допустимого диапазона (1000-{currentYear + 1})");
                        isValid = false;
                    }
                }

                // Валидация цены
                if (book.BookPrice < 0)
                {
                    result.Errors.Add($"{lineRef}: Цена не может быть отрицательной ({book.BookPrice})");
                    isValid = false;
                }

                // Валидация количества экземпляров
                if (book.NumberOfCopies < 0)
                {
                    result.Errors.Add($"{lineRef}: Количество экземпляров не может быть отрицательным ({book.NumberOfCopies})");
                    isValid = false;
                }

                if (isValid)
                {
                    result.ValidBooks.Add(book);
                }
                else
                {
                    result.InvalidBooks.Add(book);
                }
            }

            // === ВАЛИДАЦИЯ ЧИТАТЕЛЕЙ ===
            for (int i = 0; i < snapshot.Readers.Count; i++)
            {
                var reader = snapshot.Readers[i];
                var lineRef = $"Readers[{i}] (ID={reader.ReaderId})";
                bool isValid = true;

                // Проверка дублирования PK
                if (duplicateReaderIds.Contains(reader.ReaderId))
                {
                    result.Errors.Add($"{lineRef}: Дублирование ReaderId={reader.ReaderId}");
                    isValid = false;
                }

                // Валидация форматов
                if (string.IsNullOrWhiteSpace(reader.ReaderFullName))
                {
                    result.Errors.Add($"{lineRef}: ФИО читателя обязательно");
                    isValid = false;
                }

                if (isValid)
                {
                    result.ValidReaders.Add(reader);
                }
                else
                {
                    result.InvalidReaders.Add(reader);
                }
            }

            // === ВАЛИДАЦИЯ ВЫДАЧ ===
            for (int i = 0; i < snapshot.Loans.Count; i++)
            {
                var loan = snapshot.Loans[i];
                var lineRef = $"Loans[{i}] (ID={loan.LoanId})";
                bool isValid = true;
                var errors = new List<string>();

                // Проверка дублирования PK
                if (duplicateLoanIds.Contains(loan.LoanId))
                {
                    errors.Add($"Дублирование LoanId={loan.LoanId}");
                    isValid = false;
                }

                // Проверка существования внешних ключей
                if (!readerIds.Contains(loan.ReaderId))
                {
                    errors.Add($"Читатель ID={loan.ReaderId} не найден");
                    isValid = false;
                }

                if (!bookCiphers.Contains(loan.BookCipher))
                {
                    errors.Add($"Книга '{loan.BookCipher}' не найдена");
                    isValid = false;
                }

                // Валидация даты выдачи
                if (loan.DateOfIssue == default)
                {
                    errors.Add("Дата выдачи не указана");
                    isValid = false;
                }
                else if (loan.DateOfIssue > DateTime.Now.AddDays(1))
                {
                    errors.Add($"Дата выдачи {loan.DateOfIssue:dd.MM.yyyy} превышает текущую дату");
                    isValid = false;
                }
                else if (loan.DateOfIssue < new DateTime(1900, 1, 1))
                {
                    errors.Add($"Дата выдачи {loan.DateOfIssue:dd.MM.yyyy} слишком ранняя (мин. 01.01.1900)");
                    isValid = false;
                }

                // Валидация подписи
                if (string.IsNullOrWhiteSpace(loan.Signature))
                {
                    errors.Add("Подпись обязательна");
                    isValid = false;
                }

                if (!isValid)
                {
                    result.Errors.Add($"{lineRef}: {string.Join("; ", errors)}");
                    result.InvalidLoans.Add(loan);
                }
                else
                {
                    result.ValidLoans.Add(loan);
                }
            }

            return result;
        }
    }

    // === РЕЗУЛЬТАТ ВАЛИДАЦИИ ===
    public class ValidationResult
    {
        public List<Publisher> ValidPublishers { get; set; } = new();
        public List<Book> ValidBooks { get; set; } = new();
        public List<Reader> ValidReaders { get; set; } = new();
        public List<Loan> ValidLoans { get; set; } = new();

        public List<Publisher> InvalidPublishers { get; set; } = new();
        public List<Book> InvalidBooks { get; set; } = new();
        public List<Reader> InvalidReaders { get; set; } = new();
        public List<Loan> InvalidLoans { get; set; } = new();

        public List<string> Errors { get; set; } = new();

        public bool IsValid => !Errors.Any();
        public int TotalImported => ValidPublishers.Count + ValidBooks.Count + ValidReaders.Count + ValidLoans.Count;
        public int TotalSkipped => InvalidPublishers.Count + InvalidBooks.Count + InvalidReaders.Count + InvalidLoans.Count;
    }
}