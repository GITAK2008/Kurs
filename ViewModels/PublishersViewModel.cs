// ViewModels/PublishersViewModel.cs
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
    public partial class PublishersViewModel : ViewModelBase
    {

        private readonly PublisherService _publisherService;

        [ObservableProperty]
        private ObservableCollection<Publisher> _publishers = new();

        [ObservableProperty]
        private Publisher? _selectedPublisher;

        [ObservableProperty]
        private string _statusMessage = "Загрузка...";

        public PublishersViewModel()
        {
            _publisherService = new PublisherService();
            _ = LoadAsync();
        }



        //Блок проверки подключения к базе с выводом количества записей
        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var list = await _publisherService.get();
                Publishers = new ObservableCollection<Publisher>(list);
                StatusMessage = $"Загружено: {list.Count} записей";
                Debug.WriteLine($"Publishers loaded: {list.Count}");
                foreach (var p in list)
                {
                    Debug.WriteLine($"  {p.PublisherId}: {p.PublisherName}");
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Add()
        {
            // Шаг 1: Диалог издателя
            var newPublisher = new Publisher();
            var pubDialog = new PublisherEditWindow(newPublisher);

            var ownerWindow = GetCurrentWindow();
            if (ownerWindow == null) return;

            var pubResult = await pubDialog.ShowDialog<Publisher?>(ownerWindow);
            if (pubResult == null) return;

            // Шаг 2: ОТДЕЛЬНОЕ окно книги с привязкой к новому издателю (QuickBookWindow)
            var newBook = new Book();
            var quickBookDialog = new QuickBookWindow(newBook, pubResult);
            var bookResult = await quickBookDialog.ShowDialog<Book?>(ownerWindow);

            if (bookResult == null)
            {
                StatusMessage = "Ошибка: издатель должен иметь хотя бы одну книгу! Отмена создания...";

                // Удаляем созданного издателя
                await _publisherService.Delete(pubResult.PublisherId);
                await LoadAsync();

                var errorBox = MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка",
                    "Издатель не создан: необходима хотя бы одна книга.",
                    ButtonEnum.Ok);
                await errorBox.ShowWindowDialogAsync(ownerWindow);

                return;
            }

            try
            {
                await _publisherService.AddWithBook(pubResult, bookResult);
                await LoadAsync();
                StatusMessage = $"Издатель {pubResult.PublisherName} добавлен с книгой {bookResult.BookName}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Edit()
        {
            if (SelectedPublisher == null)
            {
                StatusMessage = "Выберите издателя для редактирования";
                return;
            }

            var editPublisher = new Publisher
            {
                PublisherId = SelectedPublisher.PublisherId,
                PublisherName = SelectedPublisher.PublisherName,
                PublisherCity = SelectedPublisher.PublisherCity
            };

            var dialog = new PublisherEditWindow(editPublisher);
            var owner = GetCurrentWindow();

            if (owner != null)
            {
                var result = await dialog.ShowDialog<Publisher?>(owner);
                if (result != null)
                {
                    await _publisherService.Edit(result);
                    await LoadAsync();
                    StatusMessage = "Издатель обновлён";
                }
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedPublisher == null)
            {
                StatusMessage = "Выберите издателя для удаления";
                return;
            }

            // Проверка: у издателя есть книги?
            bool hasBooks = await _publisherService.HasBooks(SelectedPublisher.PublisherId);
            if (!hasBooks)
            {
                var warnBox = MessageBoxManager.GetMessageBoxStandard(
                    "Предупреждение",
                    $"У издателя \"{SelectedPublisher.PublisherName}\" нет книг в базе. Издательство без книг — нарушение правил.\n\nУдалить всё равно?",
                    ButtonEnum.YesNo);

                var owner = GetCurrentWindow();
                if (owner == null) return;

                var warnResult = await warnBox.ShowWindowDialogAsync(owner);
                if (warnResult != ButtonResult.Yes) return;
            }
            else
            {
                var box = MessageBoxManager.GetMessageBoxStandard(
                    "Внимание",
                    $"Удалить издателя \"{SelectedPublisher.PublisherName}\" и все его книги?",
                    ButtonEnum.OkCancel);

                var owner = GetCurrentWindow();
                if (owner == null) return;

                var result = await box.ShowWindowDialogAsync(owner);
                if (result != ButtonResult.Ok) return;
            }

            await _publisherService.Delete(SelectedPublisher.PublisherId);
            await LoadAsync();
            SelectedPublisher = null;
            StatusMessage = "Издатель удалён";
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