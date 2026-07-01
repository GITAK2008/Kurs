using System;

namespace Kurs.Models
{
    // Отчёт 1: Сводка по издательствам
    public class PublisherSummaryReport
    {
        public int PublisherId { get; set; }
        public string? PublisherName { get; set; }
        public string? PublisherCity { get; set; }
        public int BookCount { get; set; }
        public long TotalFundValue { get; set; }  // суммарная стоимость = BookPrice * NumberOfCopies
        public int LoanCount { get; set; }
    }

    // Отчёт 2: Рейтинг книг по выдаваемости
    public class BookRatingReport
    {
        public string BookCipher { get; set; } = null!;
        public string BookName { get; set; } = null!;
        public string? FirstAuthor { get; set; }
        public int TotalLoans { get; set; }
    }

    // Отчёт 3: Читательская активность
    public class ReaderActivityReport
    {
        public int ReaderId { get; set; }
        public string? ReaderFullName { get; set; }
        public string? ReaderPhone { get; set; }
        public int BooksTaken { get; set; }
        public DateTime? LastLoanDate { get; set; }
    }

    // Отчёт 4: Невостребованные книги
    public class UnclaimedBookReport
    {
        public string BookCipher { get; set; } = null!;
        public string BookName { get; set; } = null!;
        public string? FirstAuthor { get; set; }
        public int NumberOfCopies { get; set; }
        public string? PublisherName { get; set; }
        public int? YearOfPublication { get; set; }
    }

    // Отчёт 5: Должники
    public class DebtorReport
    {
        public int ReaderId { get; set; }
        public string? ReaderFullName { get; set; }
        public string? ReaderPhone { get; set; }
        public string BookCipher { get; set; } = null!;
        public string BookName { get; set; } = null!;
        public DateTime DateOfIssue { get; set; }
        public int DaysOverdue { get; set; }
    }

    public class MonthlyLoanReport
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName { get; set; } = null!;  // "01.2024", "02.2024" и т.д.
        public int LoanCount { get; set; }
    }

    // Добавить в ReportModels.cs:

    // Для гистограммы: распределение книг по году издания
    public class BookYearDistributionReport
    {
        public int Year { get; set; }
        public int BookCount { get; set; }      // Количество наименований
        public int TotalCopies { get; set; }    // Общее количество экземпляров
    }
}