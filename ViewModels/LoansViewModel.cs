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
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class LoansViewModel : ViewModelBase
    {
        private readonly LoanService _loanService;

        [ObservableProperty]
        private ObservableCollection<Loan> _loans = new();

        [ObservableProperty]
        private Loan? _selectedLoan;

        [ObservableProperty]
        private string _statusMessage = "Загрузка...";

        public LoansViewModel()
        {
            _loanService = new LoanService();
            _ = LoadAsync();
        }

        [RelayCommand]
        private async Task LoadAsync()
        {
            try
            {
                var list = await _loanService.get();
                Loans = new ObservableCollection<Loan>(list);
                StatusMessage = $"Загружено: {list.Count} записей";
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
            var newLoan = new Loan();
            var dialog = new LoanEditWindow(newLoan);

            var ownerWindow = GetCurrentWindow();
            if (ownerWindow == null) return;

            var result = await dialog.ShowDialog<Loan?>(ownerWindow);
            if (result == null) return;

            try
            {
                await _loanService.Add(result);
                await LoadAsync();
                StatusMessage = "Выдача добавлена";
            }
            catch (Exception ex)
            {
                var detail = ex.InnerException?.Message ?? ex.Message;
                StatusMessage = $"Ошибка: {detail}";
                Debug.WriteLine($"ERROR: {ex}");
                Debug.WriteLine($"INNER: {ex.InnerException?.Message}");
            }
        }

        [RelayCommand]
        private async Task Edit()
        {
            if (SelectedLoan == null)
            {
                StatusMessage = "Выберите выдачу для редактирования";
                return;
            }

            var dialog = new LoanEditWindow(SelectedLoan);
            var owner = GetCurrentWindow();

            if (owner != null)
            {
                var result = await dialog.ShowDialog<Loan?>(owner);
                if (result != null)
                {
                    await _loanService.Edit(result);
                    await LoadAsync();
                    StatusMessage = "Выдача обновлена";
                }
            }
        }

        [RelayCommand]
        private async Task Delete()
        {
            if (SelectedLoan == null)
            {
                StatusMessage = "Выберите выдачу для удаления";
                return;
            }

            var box = MessageBoxManager.GetMessageBoxStandard(
                "Внимание",
                $"Удалить выдачу книги \"{SelectedLoan.BookCipherNavigation?.BookName}\"?",
                ButtonEnum.OkCancel);

            var owner = GetCurrentWindow();
            if (owner == null) return;

            var result = await box.ShowWindowDialogAsync(owner);
            if (result != ButtonResult.Ok) return;

            try
            {
                // ВОЗВРАТ КНИГИ: увеличиваем количество экземпляров
                var bookService = new BookService();
                var book = await bookService.getById(SelectedLoan.BookCipher);
                if (book != null)
                {
                    book.NumberOfCopies++;
                    await bookService.Edit(book);
                }

                await _loanService.Delete(SelectedLoan.LoanId);
                await LoadAsync();
                SelectedLoan = null;
                StatusMessage = "Выдача удалена, книга возвращена в фонд";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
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