namespace Kurs.Models
{
    // Класс для отображения книги в списке выдачи с остатком экземпляров
    public class BookLoanInfo
    {
        public string BookCipher { get; set; } = null!;
        public string BookName { get; set; } = null!;
        public string? FirstAuthor { get; set; }
        public int NumberOfCopies { get; set; }
        public int PublisherId { get; set; }

        // Отображаемое имя: "Название (Автор) — Остаток: N шт."
        public string DisplayName => $"{BookName}" +
            (string.IsNullOrEmpty(FirstAuthor) ? "" : $" ({FirstAuthor})") +
            $" — Остаток: {NumberOfCopies} шт.";

        // Признак доступности для выдачи
        public bool IsAvailable => NumberOfCopies > 0;

        // Конвертация из Book
        public static BookLoanInfo FromBook(Book book)
        {
            return new BookLoanInfo
            {
                BookCipher = book.BookCipher,
                BookName = book.BookName,
                FirstAuthor = book.FirstAuthor,
                NumberOfCopies = book.NumberOfCopies,
                PublisherId = book.PublisherId
            };
        }

        // Конвертация обратно в Book
        public Book ToBook()
        {
            return new Book
            {
                BookCipher = BookCipher,
                BookName = BookName,
                FirstAuthor = FirstAuthor,
                NumberOfCopies = NumberOfCopies,
                PublisherId = PublisherId
            };
        }
    }
}
