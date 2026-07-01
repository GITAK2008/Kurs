using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Services;
using Kurs.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class QuickLoanViewModel : ViewModelBase
    {
        private readonly Loan _loan;
        private readonly QuickLoanWindow _window;
        private List<BookLoanInfo> _books = new();

        [ObservableProperty]
        private BookLoanInfo? _selectedBook;

        [ObservableProperty]
        private string _signature = string.Empty;

        [ObservableProperty]
        private DateTimeOffset _dateOfIssue = DateTimeOffset.Now;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private string _availabilityMessage = string.Empty;

        [ObservableProperty]
        private string _readerInfo = string.Empty;

        public QuickLoanViewModel(Loan loan, QuickLoanWindow window, Reader reader)
        {
            _loan = loan;
            _window = window;
            ReaderInfo = $"Читатель: {reader.ReaderFullName}";
            _ = LoadBooksAsync();
        }

        private async Task LoadBooksAsync()
        {
            var bookService = new BookService();
            var books = await bookService.get();
            _books = books.Select(b => BookLoanInfo.FromBook(b)).ToList();
            OnPropertyChanged(nameof(Books));
        }

        public List<BookLoanInfo> Books => _books;

        partial void OnSelectedBookChanged(BookLoanInfo? value)
        {
            if (value == null)
            {
                AvailabilityMessage = string.Empty;
                return;
            }

            if (value.NumberOfCopies == 0)
            {
                AvailabilityMessage = "❌ Нет в наличии! Выдача невозможна.";
            }
            else if (value.NumberOfCopies < 3)
            {
                AvailabilityMessage = $"⚠️ Осталось мало экземпляров: {value.NumberOfCopies}";
            }
            else
            {
                AvailabilityMessage = $"✅ В наличии: {value.NumberOfCopies} шт.";
            }
        }

        [RelayCommand]
        private async Task Save()
        {
            ErrorMessage = string.Empty;

            if (SelectedBook == null)
            {
                ErrorMessage = "Выберите книгу!";
                return;
            }

            // ПРОВЕРКА: нельзя выдать книгу с нулевым остатком
            if (SelectedBook.NumberOfCopies <= 0)
            {
                ErrorMessage = $"Книга \"{SelectedBook.BookName}\" отсутствует в наличии! Выдача невозможна.";
                return;
            }

            if (string.IsNullOrWhiteSpace(Signature))
            {
                ErrorMessage = "Подпись обязательна!";
                return;
            }

            if (DateOfIssue.Date > DateTime.Now.Date)
            {
                ErrorMessage = "Дата выдачи не может превышать текущую!";
                return;
            }

            // Уменьшаем количество экземпляров в базе
            try
            {
                var bookService = new BookService();
                var book = await bookService.getById(SelectedBook.BookCipher);
                if (book != null)
                {
                    book.NumberOfCopies--;
                    await bookService.Edit(book);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка обновления остатка книг: {ex.Message}";
                return;
            }

            _loan.BookCipher = SelectedBook.BookCipher;
            _loan.Signature = Signature.Trim();
            _loan.DateOfIssue = DateOfIssue.Date;

            _window.Close(_loan);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }
    }
}