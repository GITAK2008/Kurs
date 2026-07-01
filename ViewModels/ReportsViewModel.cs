using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Services;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class ReportsViewModel : ViewModelBase
    {
        private readonly ReportService _reportService;
        private readonly CsvExportService _csvExportService;
        private readonly PdfExportService _pdfExportService;
        private readonly ExcelExportService _excelExportService;

        // ... (все ObservableProperty остаются без изменений) ...

        [ObservableProperty]
        private ObservableCollection<PublisherSummaryReport> _publisherSummary = new();

        [ObservableProperty]
        private ObservableCollection<BookRatingReport> _bookRating = new();

        [ObservableProperty]
        private ObservableCollection<ReaderActivityReport> _readerActivity = new();

        [ObservableProperty]
        private ObservableCollection<UnclaimedBookReport> _unclaimedBooks = new();

        [ObservableProperty]
        private ObservableCollection<DebtorReport> _debtors = new();

        [ObservableProperty]
        private string _statusMessage = "Нажмите 'Сформировать отчёты'";

        [ObservableProperty]
        private int _selectedReportIndex = 0;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredPublisherSummary))]
        private string _publisherFilter = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredBookRating))]
        private string _bookRatingFilter = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredReaderActivity))]
        private string _readerActivityFilter = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredUnclaimedBooks))]
        private string _unclaimedFilter = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(FilteredDebtors))]
        private string _debtorFilter = string.Empty;

        public ReportsViewModel()
        {
            _reportService = new ReportService();
            _csvExportService = new CsvExportService();
            _pdfExportService = new PdfExportService();
            _excelExportService = new ExcelExportService();
        }

        // ... (GenerateAllReports и Filtered-свойства без изменений) ...

        [RelayCommand]
        private async Task GenerateAllReports()
        {
            StatusMessage = "Формирование отчётов...";

            try
            {
                var pubSummary = await _reportService.GetPublisherSummaryAsync();
                PublisherSummary = new ObservableCollection<PublisherSummaryReport>(pubSummary);

                var bookRat = await _reportService.GetBookRatingAsync();
                BookRating = new ObservableCollection<BookRatingReport>(bookRat);

                var readerAct = await _reportService.GetReaderActivityAsync();
                ReaderActivity = new ObservableCollection<ReaderActivityReport>(readerAct);

                var unclaimed = await _reportService.GetUnclaimedBooksAsync();
                UnclaimedBooks = new ObservableCollection<UnclaimedBookReport>(unclaimed);

                var debtorsList = await _reportService.GetDebtorsAsync();
                Debtors = new ObservableCollection<DebtorReport>(debtorsList);

                OnPropertyChanged(nameof(FilteredPublisherSummary));
                OnPropertyChanged(nameof(FilteredBookRating));
                OnPropertyChanged(nameof(FilteredReaderActivity));
                OnPropertyChanged(nameof(FilteredUnclaimedBooks));
                OnPropertyChanged(nameof(FilteredDebtors));

                StatusMessage = $"Отчёты сформированы: " +
                    $"Издательства {pubSummary.Count}, " +
                    $"Рейтинг книг {bookRat.Count}, " +
                    $"Активность {readerAct.Count}, " +
                    $"Невостребованные {unclaimed.Count}, " +
                    $"Должники {debtorsList.Count}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка формирования отчётов: {ex.Message}";
                Debug.WriteLine($"ERROR: {ex}");
            }
        }

        public List<PublisherSummaryReport> FilteredPublisherSummary =>
            string.IsNullOrWhiteSpace(PublisherFilter)
                ? PublisherSummary.ToList()
                : PublisherSummary
                    .Where(p => (p.PublisherName?.Contains(PublisherFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (p.PublisherCity?.Contains(PublisherFilter, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();

        public List<BookRatingReport> FilteredBookRating =>
            string.IsNullOrWhiteSpace(BookRatingFilter)
                ? BookRating.ToList()
                : BookRating
                    .Where(b => (b.BookName?.Contains(BookRatingFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (b.FirstAuthor?.Contains(BookRatingFilter, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();

        public List<ReaderActivityReport> FilteredReaderActivity =>
            string.IsNullOrWhiteSpace(ReaderActivityFilter)
                ? ReaderActivity.ToList()
                : ReaderActivity
                    .Where(r => r.ReaderFullName?.Contains(ReaderActivityFilter, StringComparison.OrdinalIgnoreCase) ?? false)
                    .ToList();

        public List<UnclaimedBookReport> FilteredUnclaimedBooks =>
            string.IsNullOrWhiteSpace(UnclaimedFilter)
                ? UnclaimedBooks.ToList()
                : UnclaimedBooks
                    .Where(b => (b.BookName?.Contains(UnclaimedFilter, StringComparison.OrdinalIgnoreCase) ?? false) ||
                                (b.FirstAuthor?.Contains(UnclaimedFilter, StringComparison.OrdinalIgnoreCase) ?? false))
                    .ToList();

        public List<DebtorReport> FilteredDebtors =>
            string.IsNullOrWhiteSpace(DebtorFilter)
                ? Debtors.ToList()
                : Debtors
                    .Where(d => d.ReaderFullName?.Contains(DebtorFilter, StringComparison.OrdinalIgnoreCase) ?? false)
                    .ToList();

        [RelayCommand]
        private async Task ExportToCsv()
        {
            await ExportAsync("csv", "CSV", async (path) =>
            {
                switch (SelectedReportIndex)
                {
                    case 0:
                        await _csvExportService.ExportPublisherSummaryAsync(path, FilteredPublisherSummary);
                        break;
                    case 1:
                        await _csvExportService.ExportBookRatingAsync(path, FilteredBookRating);
                        break;
                    case 2:
                        await _csvExportService.ExportReaderActivityAsync(path, FilteredReaderActivity);
                        break;
                    case 3:
                        await _csvExportService.ExportUnclaimedBooksAsync(path, FilteredUnclaimedBooks);
                        break;
                    case 4:
                        await _csvExportService.ExportDebtorsAsync(path, FilteredDebtors);
                        break;
                }
            });
        }

        [RelayCommand]
        private async Task ExportToPdf()
        {
            await ExportAsync("pdf", "PDF", async (path) =>
            {
                switch (SelectedReportIndex)
                {
                    case 0:
                        await _pdfExportService.ExportPublisherSummaryAsync(path, FilteredPublisherSummary);
                        break;
                    case 1:
                        await _pdfExportService.ExportBookRatingAsync(path, FilteredBookRating);
                        break;
                    case 2:
                        await _pdfExportService.ExportReaderActivityAsync(path, FilteredReaderActivity);
                        break;
                    case 3:
                        await _pdfExportService.ExportUnclaimedBooksAsync(path, FilteredUnclaimedBooks);
                        break;
                    case 4:
                        await _pdfExportService.ExportDebtorsAsync(path, FilteredDebtors);
                        break;
                }
            });
        }

        [RelayCommand]
        private async Task ExportToExcel()
        {
            await ExportAsync("xlsx", "Excel", async (path) =>
            {
                switch (SelectedReportIndex)
                {
                    case 0:
                        await _excelExportService.ExportPublisherSummaryAsync(path, FilteredPublisherSummary);
                        break;
                    case 1:
                        await _excelExportService.ExportBookRatingAsync(path, FilteredBookRating);
                        break;
                    case 2:
                        await _excelExportService.ExportReaderActivityAsync(path, FilteredReaderActivity);
                        break;
                    case 3:
                        await _excelExportService.ExportUnclaimedBooksAsync(path, FilteredUnclaimedBooks);
                        break;
                    case 4:
                        await _excelExportService.ExportDebtorsAsync(path, FilteredDebtors);
                        break;
                }
            });
        }

        private async Task ExportAsync(string extension, string typeName, Func<string, Task> exportAction)
        {
            var owner = GetCurrentWindow();
            if (owner == null) return;

            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = $"Сохранить отчёт как {typeName}",
                DefaultExtension = extension,
                FileTypeChoices = new[]
                {
                    new FilePickerFileType(typeName) { Patterns = new[] { $"*.{extension}" } }
                }
            });

            if (file == null) return;

            try
            {
                await exportAction(file.Path.AbsolutePath);

                var box = MessageBoxManager.GetMessageBoxStandard("Успех", $"Отчёт сохранён ({typeName})!", ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(owner);
            }
            catch (Exception ex)
            {
                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(owner);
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