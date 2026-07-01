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
    public partial class LoanEditViewModel : ViewModelBase
    {
        private readonly Loan _loan;
        private readonly LoanEditWindow _window;
        private List<BookLoanInfo> _books = new();
        private List<Reader> _readers = new();

        [ObservableProperty]
        private BookLoanInfo? _selectedBook;

        [ObservableProperty]
        private Reader? _selectedReader;

        [ObservableProperty]
        private string _signature = string.Empty;

        [ObservableProperty]
        private DateTimeOffset _dateOfIssue = DateTimeOffset.Now;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        // Сообщение о доступности книги
        [ObservableProperty]
        private string _availabilityMessage = string.Empty;

        public LoanEditViewModel(Loan loan, LoanEditWindow window)
        {
            _loan = loan;
            _window = window;
            _ = LoadDataAsync();

            if (loan.LoanId > 0)
            {
                Signature = loan.Signature;
                DateOfIssue = new DateTimeOffset(loan.DateOfIssue);
            }
        }

        private async Task LoadDataAsync()
        {
            var bookService = new BookService();
            var books = await bookService.get();
            _books = books.Select(b => BookLoanInfo.FromBook(b)).ToList();

            var readerService = new ReaderService();
            _readers = await readerService.get();

            if (_loan.BookCipher != null)
                SelectedBook = _books.FirstOrDefault(b => b.BookCipher == _loan.BookCipher);

            if (_loan.ReaderId > 0)
                SelectedReader = _readers.FirstOrDefault(r => r.ReaderId == _loan.ReaderId);
        }

        public List<BookLoanInfo> Books => _books;
        public List<Reader> Readers => _readers;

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
        private async Task CreateNewReader()
        {
            var newReader = new Reader();
            var dialog = new ReaderEditWindow(newReader);

            var owner = GetCurrentWindow();
            if (owner == null) return;

            var result = await dialog.ShowDialog<Reader?>(owner);
            if (result == null) return;

            try
            {
                var readerService = new ReaderService();
                await readerService.Add(result);

                _readers = await readerService.get();
                OnPropertyChanged(nameof(Readers));

                SelectedReader = _readers.FirstOrDefault(r => r.ReaderId == result.ReaderId);

                ErrorMessage = $"Читатель {result.ReaderFullName} создан и выбран";
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка создания читателя: {ex.Message}";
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

            if (SelectedReader == null)
            {
                ErrorMessage = "Выберите читателя!";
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
            _loan.ReaderId = SelectedReader.ReaderId;
            _loan.Signature = Signature.Trim();
            _loan.DateOfIssue = DateOfIssue.Date;

            _window.Close(_loan);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }

        private static Window? GetCurrentWindow()
        {
            if (Avalonia.Application.Current?.ApplicationLifetime
                is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.MainWindow;
            }
            return null;
        }
    }
}