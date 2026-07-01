using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Services;
using Kurs.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Tmds.DBus.Protocol;

namespace Kurs.ViewModels
{
    public partial class BooksViewModel : ViewModelBase
    {

        private readonly BookService _bookService;

        //Коллекция для хранения списка книг
        //Атрибут [ObservableProperty] «за кулисами» создаст публичное свойство Books (с большой буквы) с геттером и сеттером.
        [ObservableProperty]
        private ObservableCollection<Book> _books = new();

        //Выбранная книга, может быть null
        [ObservableProperty]
        private Book? _selectedBook;

        [ObservableProperty]
        private string _statusMessage2 = "Загрузка...";

        public BooksViewModel()
        {
            _bookService = new BookService();
            _ = LoadAsync();
        }

        //Блок проверки подключения к базе с выводом количества записей
        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var list = await _bookService.get();
                Books = new ObservableCollection<Book>(list);
                StatusMessage2 = $"Загружено: {list.Count} записей";
                Debug.WriteLine($"Books loaded: {list.Count}");
                foreach (var p in list)
                {
                    Debug.WriteLine($"  {p.BookCipher}: {p.BookName}");
                }
            }
            catch (Exception ex)
            {
                StatusMessage2 = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Add()
        {
            var newBook = new Book();
            var dialog = new BookEditWindow(newBook);

            var ownerWindow = GetCurrentWindow();
            if (ownerWindow == null) return;

            var result = await dialog.ShowDialog<Book?>(ownerWindow);
            if (result == null) return;

            try
            {
                await _bookService.Add(result);
                await LoadAsync();
                StatusMessage2 = "Книга добавлена";
            }
            catch (Exception ex)
            {
                StatusMessage2 = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Edit()
        {
            if (SelectedBook == null)
            {
                StatusMessage2 = "Выберите книгу для редактирования";
                return;
            }

            var editBook = new Book
            {
                BookCipher = SelectedBook.BookCipher,
                FirstAuthor = SelectedBook.FirstAuthor,
                BookName = SelectedBook.BookName,
                YearOfPublication = SelectedBook.YearOfPublication,
                BookPrice = SelectedBook.BookPrice,
                NumberOfCopies = SelectedBook.NumberOfCopies,
                PublisherId = SelectedBook.PublisherId
            };

            var dialog = new BookEditWindow(editBook);
            var owner = GetCurrentWindow();

            if (owner != null)
            {
                var result = await dialog.ShowDialog<Book?>(owner);
                if (result != null)
                {
                    await _bookService.Edit(result);
                    await LoadAsync();
                    StatusMessage2 = "Книга обновлена";
                }
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedBook == null)
            {
                StatusMessage2 = "Выберите книгу для удаления";
                return;
            }

            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание",
                $"Удалить книгу \"{SelectedBook.BookName}\"?",
                ButtonEnum.OkCancel);

            var owner = GetCurrentWindow();
            if (owner == null) return;

            var result = await box.ShowWindowDialogAsync(owner);
            if (result != ButtonResult.Ok) return;

            await _bookService.Delete(SelectedBook.BookCipher);
            await LoadAsync();
            SelectedBook = null;
            StatusMessage2 = "Книга удалена";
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
