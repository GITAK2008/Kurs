// ViewModels/QuickBookViewModel.cs
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Views;
using System;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class QuickBookViewModel : ViewModelBase
    {
        private readonly Book _book;
        private readonly QuickBookWindow _window;
        private readonly Publisher _publisher;

        // === Свойства формы ===
        [ObservableProperty]
        private string _bookCipher = string.Empty;

        [ObservableProperty]
        private string? _firstAuthor;

        [ObservableProperty]
        private string _bookName = string.Empty;

        [ObservableProperty]
        private int? _yearOfPublication = DateTime.Now.Year;

        [ObservableProperty]
        private int _bookPrice = 500;

        [ObservableProperty]
        private int _numberOfCopies = 1;

        [ObservableProperty]
        private string _publisherInfo = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public QuickBookViewModel(Book book, QuickBookWindow window, Publisher publisher)
        {
            _book = book;
            _window = window;
            _publisher = publisher;
            PublisherInfo = $"Издатель: {publisher.PublisherName} (ID: {publisher.PublisherId})";
        }

        [RelayCommand]
        private void Save()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(BookCipher))
            {
                ErrorMessage = "Шифр книги обязателен!";
                return;
            }
            if (string.IsNullOrWhiteSpace(BookName))
            {
                ErrorMessage = "Наименование книги обязательно!";
                return;
            }
            if (BookPrice <= 0)
            {
                ErrorMessage = "Цена должна быть больше 0!";
                return;
            }
            if (NumberOfCopies <= 0)
            {
                ErrorMessage = "Количество копий должно быть больше 0!";
                return;
            }

            _book.BookCipher = BookCipher.Trim();
            _book.FirstAuthor = string.IsNullOrWhiteSpace(FirstAuthor) ? null : FirstAuthor.Trim();
            _book.BookName = BookName.Trim();
            _book.YearOfPublication = YearOfPublication == 0 ? null : YearOfPublication;
            _book.BookPrice = BookPrice;
            _book.NumberOfCopies = NumberOfCopies;
            _book.PublisherId = _publisher.PublisherId;

            _window.Close(_book);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }
    }
}