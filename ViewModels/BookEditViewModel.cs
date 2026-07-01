// ViewModels/BookEditViewModel.cs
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
    public partial class BookEditViewModel : ViewModelBase
    {
        private readonly Book _book;
        private readonly BookEditWindow _window;
        private List<Publisher> _publishers = new();
        private Publisher? _preSelectedPublisher;

        // === Свойства формы ===
        [ObservableProperty]
        private string _bookCipher = string.Empty;

        [ObservableProperty]
        private string? _firstAuthor;

        [ObservableProperty]
        private string _bookName = string.Empty;

        [ObservableProperty]
        private int? _yearOfPublication = 2024;

        [ObservableProperty]
        private int _bookPrice = 500;

        [ObservableProperty]
        private int _numberOfCopies = 1;

        [ObservableProperty]
        private List<Publisher> _publishersList = new();

        [ObservableProperty]
        private Publisher? _selectedPublisher;

        [ObservableProperty]
        private bool _isPublisherComboEnabled = true;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        // === Конструктор для новой книги ===
        public BookEditViewModel(BookEditWindow window)
        {
            _book = new Book();
            _window = window;
            _ = LoadPublishersAsync();
        }

        // === Конструктор с предвыбранным издателем (из PublishersViewModel) ===
        public BookEditViewModel(BookEditWindow window, Publisher publisher) : this(window)
        {
            _preSelectedPublisher = publisher;
        }

        // === Конструктор для редактирования существующей книги ===
        public BookEditViewModel(BookEditWindow window, Book book) : this(window)
        {
            _book = book;
            BookCipher = book.BookCipher;
            FirstAuthor = book.FirstAuthor ?? "";
            BookName = book.BookName;
            YearOfPublication = book.YearOfPublication ?? 2024;
            BookPrice = book.BookPrice;
            NumberOfCopies = book.NumberOfCopies;

            _ = SelectPublisherAsync(book.PublisherId);
        }

        private async Task LoadPublishersAsync()
        {
            var service = new PublisherService();
            _publishers = await service.get();

            // Если есть предвыбранный издатель (новый), добавляем его в список
            if (_preSelectedPublisher != null && !_publishers.Any(p => p.PublisherId == _preSelectedPublisher.PublisherId))
            {
                _publishers.Add(_preSelectedPublisher);
            }

            PublishersList = new List<Publisher>(_publishers);

            if (_preSelectedPublisher != null)
            {
                SelectedPublisher = _preSelectedPublisher;
                IsPublisherComboEnabled = false; // Блокируем изменение, если издатель предопределён
            }
            else if (_publishers.Count > 0)
            {
                SelectedPublisher = _publishers[0];
            }
        }

        private async Task SelectPublisherAsync(int publisherId)
        {
            while (_publishers.Count == 0)
                await Task.Delay(100);

            SelectedPublisher = _publishers.FirstOrDefault(p => p.PublisherId == publisherId);
        }

        [RelayCommand]
        private void Save()
        {
            ErrorMessage = string.Empty;

            // Валидация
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
            if (SelectedPublisher == null)
            {
                ErrorMessage = "Выберите издателя!";
                return;
            }

            _book.BookCipher = BookCipher.Trim();
            _book.FirstAuthor = string.IsNullOrWhiteSpace(FirstAuthor) ? null : FirstAuthor.Trim();
            _book.BookName = BookName.Trim();
            _book.YearOfPublication = YearOfPublication == 0 ? null : YearOfPublication;
            _book.BookPrice = BookPrice;
            _book.NumberOfCopies = NumberOfCopies;
            _book.PublisherId = SelectedPublisher.PublisherId;

            _window.Close(_book);
        }

        [RelayCommand]
        private void Cancel()
        {
            _window.Close(null);
        }
    }
}