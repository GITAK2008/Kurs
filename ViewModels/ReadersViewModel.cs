using Avalonia.Controls;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Services;
using Kurs.Views;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class ReadersViewModel : ViewModelBase
    {
        private readonly ReaderService _readerService;

        [ObservableProperty]
        private ObservableCollection<Reader> _readers = new();

        [ObservableProperty]
        private Reader? _selectedReader;

        [ObservableProperty]
        private string _statusMessage3 = "Загрузка...";

        public ReadersViewModel()
        {
            _readerService = new ReaderService();
            _ = LoadAsync();
        }

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var list = await _readerService.get();
                Readers = new ObservableCollection<Reader>(list);
                StatusMessage3 = $"Загружено: {list.Count} записей";
            }
            catch (Exception ex)
            {
                StatusMessage3 = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Add()
        {
            // Шаг 1: Создаём нового читателя
            var newReader = new Reader();
            var readerDialog = new ReaderEditWindow(newReader);

            var ownerWindow = GetCurrentWindow();
            if (ownerWindow == null) return;

            var readerResult = await readerDialog.ShowDialog<Reader?>(ownerWindow);
            if (readerResult == null) return;

            try
            {
                await _readerService.Add(readerResult);

                // Шаг 2: Открываем ОТДЕЛЬНОЕ окно выдачи (QuickLoanWindow)
                var newLoan = new Loan
                {
                    ReaderId = readerResult.ReaderId
                };

                var quickLoanDialog = new QuickLoanWindow(newLoan, readerResult);
                var loanResult = await quickLoanDialog.ShowDialog<Loan?>(ownerWindow);

                if (loanResult == null)
                {
                    StatusMessage3 = "Ошибка: читатель должен иметь хотя бы одну выдачу! Отмена создания...";

                    // Удаляем созданного читателя
                    await _readerService.Delete(readerResult.ReaderId);
                    await LoadAsync();

                    // Показываем сообщение об ошибке
                    var errorBox = MessageBoxManager.GetMessageBoxStandard(
                        "Ошибка",
                        "Читатель не создан: необходима хотя бы одна выдача.",
                        ButtonEnum.Ok);
                    await errorBox.ShowWindowDialogAsync(ownerWindow);

                    return;
                }

                var loanService = new LoanService();
                await loanService.Add(loanResult);

                await LoadAsync();
                StatusMessage3 = $"Читатель {readerResult.ReaderFullName} добавлен с выдачей";
            }
            catch (Exception ex)
            {
                StatusMessage3 = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        [RelayCommand]
        private async Task Edit()
        {
            if (SelectedReader == null)
            {
                StatusMessage3 = "Выберите читателя для редактирования";
                return;
            }

            var dialog = new ReaderEditWindow(SelectedReader);
            var owner = GetCurrentWindow();

            if (owner != null)
            {
                var result = await dialog.ShowDialog<Reader?>(owner);
                if (result != null)
                {
                    await _readerService.Edit(result);
                    await LoadAsync();
                    StatusMessage3 = "Читатель обновлён";
                }
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedReader == null)
            {
                StatusMessage3 = "Выберите читателя для удаления";
                return;
            }

            var loanService = new LoanService();
            var readerLoans = await loanService.get();
            bool hasLoans = readerLoans.Any(l => l.ReaderId == SelectedReader.ReaderId);

            if (!hasLoans)
            {
                var warnBox = MessageBoxManager.GetMessageBoxStandard(
                    "Предупреждение",
                    $"У читателя \"{SelectedReader.ReaderFullName}\" нет выдач. Читатель без выдач — нарушение правил.\n\nУдалить всё равно?",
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
                    $"Удалить читателя \"{SelectedReader.ReaderFullName}\" и все его выдачи?",
                    ButtonEnum.OkCancel);

                var owner = GetCurrentWindow();
                if (owner == null) return;

                var result = await box.ShowWindowDialogAsync(owner);
                if (result != ButtonResult.Ok) return;
            }

            var loansToDelete = readerLoans.Where(l => l.ReaderId == SelectedReader.ReaderId).ToList();
            foreach (var loan in loansToDelete)
            {
                await loanService.Delete(loan.LoanId);
            }

            await _readerService.Delete(SelectedReader.ReaderId);
            await LoadAsync();
            SelectedReader = null;
            StatusMessage3 = "Читатель удалён";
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