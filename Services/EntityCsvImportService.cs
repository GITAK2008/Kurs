// Services/EntityCsvImportService.cs
using Kurs.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class EntityCsvImportService
    {
        // === РЕЗУЛЬТАТ ВАЛИДАЦИИ ===
        public class ValidationResult
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; } = string.Empty;
        }

        // === ВАЛИДАЦИЯ ФОРМАТОВ (аналогично JSON) ===

        private static ValidationResult ValidateYearOfPublication(int? year, string lineRef)
        {
            if (!year.HasValue)
                return new ValidationResult { IsValid = true };

            int y = year.Value;
            int currentYear = DateTime.Now.Year;

            if (y < 1000 || y > currentYear + 1)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Год издания {y} вне допустимого диапазона (1000-{currentYear + 1})"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateBookPrice(int price, string lineRef)
        {
            if (price < 0)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Цена не может быть отрицательной ({price})"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateNumberOfCopies(int copies, string lineRef)
        {
            if (copies < 0)
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Количество экземпляров не может быть отрицательным ({copies})"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateDateOfIssue(DateTime date, string lineRef)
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
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: {string.Join("; ", errors)}"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateSignature(string? signature, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(signature))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Подпись обязательна"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidatePublisherName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Название издателя не может быть пустым"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateReaderFullName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: ФИО читателя обязательно"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateBookName(string? name, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Название книги обязательно"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateBookCipher(string? cipher, string lineRef)
        {
            if (string.IsNullOrWhiteSpace(cipher))
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = $"{lineRef}: Шифр книги обязателен"
                };
            }

            return new ValidationResult { IsValid = true };
        }

        // === ПРОВЕРКА ДУБЛИРОВАНИЯ PK ВНУТРИ ФАЙЛА ===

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

        // === ПРОВЕРКА ВНЕШНИХ КЛЮЧЕЙ (с lineRef) ===

        public async Task<ValidationResult> ValidateBookAsync(Book book, string lineRef = "")
        {
            using var db = new AppDbContext();
            var errors = new List<string>();

            // FK проверка — с lineRef
            var publisherExists = await db.Publishers.FindAsync(book.PublisherId);
            if (publisherExists == null)
                errors.Add($"{lineRef}: Издатель с ID={book.PublisherId} не найден в базе");

            // Формат валидация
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
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = string.Join("; ", errors)
                };
            }

            return new ValidationResult { IsValid = true };
        }

        public async Task<ValidationResult> ValidateLoanAsync(Loan loan, string lineRef = "")
        {
            using var db = new AppDbContext();
            var errors = new List<string>();

            // FK проверки — с lineRef
            var readerExists = await db.Readers.FindAsync(loan.ReaderId);
            if (readerExists == null)
                errors.Add($"{lineRef}: Читатель с ID={loan.ReaderId} не найден");

            var bookExists = await db.Books.FindAsync(loan.BookCipher);
            if (bookExists == null)
                errors.Add($"{lineRef}: Книга с шифром '{loan.BookCipher}' не найдена");

            // Формат валидация
            var dateValidation = ValidateDateOfIssue(loan.DateOfIssue, lineRef);
            if (!dateValidation.IsValid) errors.Add(dateValidation.ErrorMessage);

            var signValidation = ValidateSignature(loan.Signature, lineRef);
            if (!signValidation.IsValid) errors.Add(signValidation.ErrorMessage);

            if (errors.Any())
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = string.Join("; ", errors)
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidatePublisher(Publisher publisher, string lineRef)
        {
            var errors = new List<string>();

            var nameValidation = ValidatePublisherName(publisher.PublisherName, lineRef);
            if (!nameValidation.IsValid) errors.Add(nameValidation.ErrorMessage);

            if (errors.Any())
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = string.Join("; ", errors)
                };
            }

            return new ValidationResult { IsValid = true };
        }

        private static ValidationResult ValidateReader(Reader reader, string lineRef)
        {
            var errors = new List<string>();

            var nameValidation = ValidateReaderFullName(reader.ReaderFullName, lineRef);
            if (!nameValidation.IsValid) errors.Add(nameValidation.ErrorMessage);

            if (errors.Any())
            {
                return new ValidationResult
                {
                    IsValid = false,
                    ErrorMessage = string.Join("; ", errors)
                };
            }

            return new ValidationResult { IsValid = true };
        }

        // === ИМПОРТ С ВАЛИДАЦИЕЙ (FK + форматы + дубли PK) ===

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

                var validation = ValidatePublisher(publisher, lineRef);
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

            for (int i = 0; i < allBooks.Count; i++)
            {
                var book = allBooks[i];
                var lineRef = $"Строка {i + 2} (Шифр={book.BookCipher})";

                if (duplicateCipherSet.Contains(book.BookCipher))
                {
                    invalid.Add((book, $"{lineRef}: Дублирование BookCipher='{book.BookCipher}' в файле"));
                    continue;
                }

                var validation = await ValidateBookAsync(book, lineRef);
                if (validation.IsValid)
                    valid.Add(book);
                else
                    invalid.Add((book, validation.ErrorMessage));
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

                var validation = ValidateReader(reader, lineRef);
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

            for (int i = 0; i < allLoans.Count; i++)
            {
                var loan = allLoans[i];
                var lineRef = $"Строка {i + 2} (ID={loan.LoanId})";

                if (duplicateIdSet.Contains(loan.LoanId.ToString()))
                {
                    invalid.Add((loan, $"{lineRef}: Дублирование LoanId={loan.LoanId} в файле"));
                    continue;
                }

                var validation = await ValidateLoanAsync(loan, lineRef);
                if (validation.IsValid)
                    valid.Add(loan);
                else
                    invalid.Add((loan, validation.ErrorMessage));
            }

            return (valid, invalid);
        }

        // === БАЗОВЫЙ ИМПОРТ ===

        public async Task<List<Publisher>> ImportPublishersAsync(string filePath)
        {
            var result = new List<Publisher>();
            var lines = await File.ReadAllLinesAsync(filePath);

            if (lines.Length < 2) return result;

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = ParseLine(lines[i]);
                if (parts.Length < 3) continue;

                if (int.TryParse(parts[0], out int id))
                {
                    result.Add(new Publisher
                    {
                        PublisherId = id,
                        PublisherName = Unescape(parts[1]),
                        PublisherCity = Unescape(parts[2])
                    });
                }
            }
            return result;
        }

        public async Task<List<Book>> ImportBooksAsync(string filePath)
        {
            var result = new List<Book>();
            var lines = await File.ReadAllLinesAsync(filePath);

            if (lines.Length < 2) return result;

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = ParseLine(lines[i]);
                if (parts.Length < 7) continue;

                result.Add(new Book
                {
                    BookCipher = Unescape(parts[0]),
                    FirstAuthor = string.IsNullOrEmpty(parts[1]) ? null : Unescape(parts[1]),
                    BookName = Unescape(parts[2]),
                    YearOfPublication = int.TryParse(parts[3], out int year) ? year : null,
                    BookPrice = int.TryParse(parts[4], out int price) ? price : 0,
                    NumberOfCopies = int.TryParse(parts[5], out int copies) ? copies : 0,
                    PublisherId = int.TryParse(parts[6], out int pubId) ? pubId : 0
                });
            }
            return result;
        }

        public async Task<List<Reader>> ImportReadersAsync(string filePath)
        {
            var result = new List<Reader>();
            var lines = await File.ReadAllLinesAsync(filePath);

            if (lines.Length < 2) return result;

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = ParseLine(lines[i]);
                if (parts.Length < 4) continue;

                if (int.TryParse(parts[0], out int id))
                {
                    result.Add(new Reader
                    {
                        ReaderId = id,
                        ReaderFullName = string.IsNullOrEmpty(parts[1]) ? null : Unescape(parts[1]),
                        ReaderAddress = string.IsNullOrEmpty(parts[2]) ? null : Unescape(parts[2]),
                        ReaderPhone = string.IsNullOrEmpty(parts[3]) ? null : Unescape(parts[3])
                    });
                }
            }
            return result;
        }

        public async Task<List<Loan>> ImportLoansAsync(string filePath)
        {
            var result = new List<Loan>();
            var lines = await File.ReadAllLinesAsync(filePath);

            if (lines.Length < 2) return result;

            for (int i = 1; i < lines.Length; i++)
            {
                var parts = ParseLine(lines[i]);
                if (parts.Length < 5) continue;

                if (int.TryParse(parts[0], out int loanId) &&
                    int.TryParse(parts[1], out int readerId) &&
                    DateTime.TryParseExact(parts[3], "dd.MM.yyyy",
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out DateTime date))
                {
                    result.Add(new Loan
                    {
                        LoanId = loanId,
                        ReaderId = readerId,
                        BookCipher = Unescape(parts[2]),
                        DateOfIssue = date,
                        Signature = Unescape(parts[4])
                    });
                }
            }
            return result;
        }

        // === ПАРСИНГ CSV ===

        private string[] ParseLine(string line)
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ';' && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }
            result.Add(current.ToString());
            return result.ToArray();
        }

        private string Unescape(string value)
        {
            return value.Trim();
        }
    }
}