using Kurs.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class ReportService
    {
        // Отчёт 1: Сводка по издательствам
        public async Task<List<PublisherSummaryReport>> GetPublisherSummaryAsync()
        {
            using var db = new AppDbContext();

            var publishers = await db.Publishers
                .Include(p => p.Books)
                .ThenInclude(b => b.Loans)
                .ToListAsync();

            return publishers.Select(p => new PublisherSummaryReport
            {
                PublisherId = p.PublisherId,
                PublisherName = p.PublisherName,
                PublisherCity = p.PublisherCity,
                BookCount = p.Books.Count,
                TotalFundValue = p.Books.Sum(b => (long)b.BookPrice * b.NumberOfCopies),
                LoanCount = p.Books.Sum(b => b.Loans.Count)
            }).ToList();
        }

        // Отчёт 2: Рейтинг книг по выдаваемости
        public async Task<List<BookRatingReport>> GetBookRatingAsync()
        {
            using var db = new AppDbContext();

            var books = await db.Books
                .Include(b => b.Loans)
                .OrderByDescending(b => b.Loans.Count)
                .ToListAsync();

            return books.Select(b => new BookRatingReport
            {
                BookCipher = b.BookCipher,
                BookName = b.BookName,
                FirstAuthor = b.FirstAuthor,
                TotalLoans = b.Loans.Count
            }).ToList();
        }

        // Отчёт 3: Читательская активность
        public async Task<List<ReaderActivityReport>> GetReaderActivityAsync()
        {
            using var db = new AppDbContext();

            var readers = await db.Readers
                .Include(r => r.Loans)
                .ToListAsync();

            return readers.Select(r => new ReaderActivityReport
            {
                ReaderId = r.ReaderId,
                ReaderFullName = r.ReaderFullName,
                ReaderPhone = r.ReaderPhone,
                BooksTaken = r.Loans.Count,
                LastLoanDate = r.Loans.Any() ? r.Loans.Max(l => l.DateOfIssue) : null
            })
            .OrderByDescending(r => r.BooksTaken)
            .ToList();
        }

        // Отчёт 4: Невостребованные книги (нет ни одной выдачи)
        public async Task<List<UnclaimedBookReport>> GetUnclaimedBooksAsync()
        {
            using var db = new AppDbContext();

            var books = await db.Books
                .Include(b => b.Publisher)
                .Where(b => !b.Loans.Any())
                .ToListAsync();

            return books.Select(b => new UnclaimedBookReport
            {
                BookCipher = b.BookCipher,
                BookName = b.BookName,
                FirstAuthor = b.FirstAuthor,
                NumberOfCopies = b.NumberOfCopies,
                PublisherName = b.Publisher?.PublisherName,
                YearOfPublication = b.YearOfPublication
            }).ToList();
        }

        // Отчёт 5: Должники (выдачи старше 30 дней)
        public async Task<List<DebtorReport>> GetDebtorsAsync()
        {
            using var db = new AppDbContext();

            var thresholdDate = DateTime.Now.AddDays(-30);

            var loans = await db.Loans
                .Include(l => l.Reader)
                .Include(l => l.BookCipherNavigation)
                .Where(l => l.DateOfIssue < thresholdDate)
                .ToListAsync();

            return loans.Select(l => new DebtorReport
            {
                ReaderId = l.ReaderId,
                ReaderFullName = l.Reader?.ReaderFullName,
                ReaderPhone = l.Reader?.ReaderPhone,
                BookCipher = l.BookCipher,
                BookName = l.BookCipherNavigation?.BookName ?? "Неизвестно",
                DateOfIssue = l.DateOfIssue,
                DaysOverdue = (int)(DateTime.Now - l.DateOfIssue).TotalDays
            })
            .OrderByDescending(d => d.DaysOverdue)
            .ToList();
        }

        // Добавить в ReportService.cs, после существующих методов:

        // Отчёт для линейного графика: динамика выдач по месяцам
        public async Task<List<MonthlyLoanReport>> GetMonthlyLoanDynamicsAsync()
        {
            using var db = new AppDbContext();

            var loans = await db.Loans.ToListAsync();

            // Группировка по году-месяцу
            var monthlyData = loans
                .GroupBy(l => new { l.DateOfIssue.Year, l.DateOfIssue.Month })
                .Select(g => new MonthlyLoanReport
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    MonthName = $"{g.Key.Month:D2}.{g.Key.Year}",
                    LoanCount = g.Count()
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToList();

            return monthlyData;
        }

        // Добавить в ReportService.cs:

        // Для гистограммы: распределение книг по году издания
        public async Task<List<BookYearDistributionReport>> GetBookYearDistributionAsync()
        {
            using var db = new AppDbContext();

            var books = await db.Books
                .Where(b => b.YearOfPublication.HasValue)
                .ToListAsync();

            var distribution = books
                .GroupBy(b => b.YearOfPublication.Value)
                .Select(g => new BookYearDistributionReport
                {
                    Year = g.Key,
                    BookCount = g.Count(),
                    TotalCopies = g.Sum(b => b.NumberOfCopies)
                })
                .OrderBy(x => x.Year)
                .ToList();

            return distribution;
        }
    }
}