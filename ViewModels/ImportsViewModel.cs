// ViewModels/ImportsViewModel.cs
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
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class ImportsViewModel : ViewModelBase
    {
        private readonly PublisherService _publisherService;
        private readonly BookService _bookService;
        private readonly ReaderService _readerService;
        private readonly LoanService _loanService;
        private readonly EntityCsvExportService _csvExportService;
        private readonly EntityCsvImportService _csvImportService;
        private readonly EntityExcelService _excelService;
        private readonly EntityJsonService _jsonService;

        // === ДАННЫЕ ===
        [ObservableProperty] private ObservableCollection<Publisher> _publishers = new();
        [ObservableProperty] private ObservableCollection<Book> _books = new();
        [ObservableProperty] private ObservableCollection<Reader> _readers = new();
        [ObservableProperty] private ObservableCollection<Loan> _loans = new();

        // === СТАТУСЫ ===
        [ObservableProperty] private string _publishersStatus = "Нажмите 'Загрузить'";
        [ObservableProperty] private string _booksStatus = "Нажмите 'Загрузить'";
        [ObservableProperty] private string _readersStatus = "Нажмите 'Загрузить'";
        [ObservableProperty] private string _loansStatus = "Нажмите 'Загрузить'";
        [ObservableProperty] private string _jsonStatus = "Экспорт/импорт всей БД в один JSON-файл";

        [ObservableProperty] private int _selectedTabIndex = 0;

        public ImportsViewModel()
        {
            _publisherService = new PublisherService();
            _bookService = new BookService();
            _readerService = new ReaderService();
            _loanService = new LoanService();
            _csvExportService = new EntityCsvExportService();
            _csvImportService = new EntityCsvImportService();
            _excelService = new EntityExcelService();
            _jsonService = new EntityJsonService();
        }

        // ============================================
        // ЗАГРУЗКА ИЗ БД (по таблицам)
        // ============================================

        [RelayCommand] private async Task LoadPublishers() => await LoadAsync(_publisherService.get, list => Publishers = new(list), s => PublishersStatus = s, "издателей");
        [RelayCommand] private async Task LoadBooks() => await LoadAsync(_bookService.get, list => Books = new(list), s => BooksStatus = s, "книг");
        [RelayCommand] private async Task LoadReaders() => await LoadAsync(_readerService.get, list => Readers = new(list), s => ReadersStatus = s, "читателей");
        [RelayCommand] private async Task LoadLoans() => await LoadAsync(_loanService.get, list => Loans = new(list), s => LoansStatus = s, "выдач");

        private async Task LoadAsync<T>(Func<Task<List<T>>> getter, Action<List<T>> setter, Action<string> status, string name)
        {
            try { status("Загрузка..."); var list = await getter(); setter(list); status($"Загружено: {list.Count}"); }
            catch (Exception ex) { status($"Ошибка: {ex.Message}"); }
        }

        // ============================================
        // ЭКСПОРТ CSV (по таблицам)
        // ============================================

        [RelayCommand] private async Task ExportPublishersCsv() => await ExportTableAsync("publishers.csv", "CSV", ".csv", Publishers, _csvExportService.ExportPublishersAsync);
        [RelayCommand] private async Task ExportBooksCsv() => await ExportTableAsync("books.csv", "CSV", ".csv", Books, _csvExportService.ExportBooksAsync);
        [RelayCommand] private async Task ExportReadersCsv() => await ExportTableAsync("readers.csv", "CSV", ".csv", Readers, _csvExportService.ExportReadersAsync);
        [RelayCommand] private async Task ExportLoansCsv() => await ExportTableAsync("loans.csv", "CSV", ".csv", Loans, _csvExportService.ExportLoansAsync);

        // ============================================
        // ЭКСПОРТ EXCEL (по таблицам)
        // ============================================

        [RelayCommand] private async Task ExportPublishersExcel() => await ExportTableAsync("publishers.xlsx", "Excel", ".xlsx", Publishers, _excelService.ExportPublishersAsync);
        [RelayCommand] private async Task ExportBooksExcel() => await ExportTableAsync("books.xlsx", "Excel", ".xlsx", Books, _excelService.ExportBooksAsync);
        [RelayCommand] private async Task ExportReadersExcel() => await ExportTableAsync("readers.xlsx", "Excel", ".xlsx", Readers, _excelService.ExportReadersAsync);
        [RelayCommand] private async Task ExportLoansExcel() => await ExportTableAsync("loans.xlsx", "Excel", ".xlsx", Loans, _excelService.ExportLoansAsync);

        // ============================================
        // ИМПОРТ CSV (по таблицам) — с валидацией форматов и дублей PK
        // ============================================

        [RelayCommand] private async Task ImportPublishersCsv() => await ImportPublishersFromCsvAsync();
        [RelayCommand] private async Task ImportBooksCsv() => await ImportBooksFromCsvAsync();
        [RelayCommand] private async Task ImportReadersCsv() => await ImportReadersFromCsvAsync();
        [RelayCommand] private async Task ImportLoansCsv() => await ImportLoansFromCsvAsync();

        // ============================================
        // ИМПОРТ EXCEL (по таблицам) — с валидацией форматов и дублей PK
        // ============================================

        [RelayCommand] private async Task ImportPublishersExcel() => await ImportPublishersFromExcelAsync();
        [RelayCommand] private async Task ImportBooksExcel() => await ImportBooksFromExcelAsync();
        [RelayCommand] private async Task ImportReadersExcel() => await ImportReadersFromExcelAsync();
        [RelayCommand] private async Task ImportLoansExcel() => await ImportLoansFromExcelAsync();

        // ============================================
        // JSON: ЭКСПОРТ ВСЕЙ БД
        // ============================================

        [RelayCommand]
        private async Task ExportDatabaseJson()
        {
            await LoadAllAsync();

            if (!Publishers.Any() && !Books.Any() && !Readers.Any() && !Loans.Any())
            {
                JsonStatus = "База данных пуста!";
                return;
            }

            var owner = GetCurrentWindow();
            if (owner == null) return;

            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Экспорт всей БД в JSON",
                DefaultExtension = "json",
                SuggestedFileName = "database_backup.json",
                FileTypeChoices = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
            });

            if (file == null) return;

            try
            {
                JsonStatus = "Экспорт БД в JSON...";
                await _jsonService.ExportDatabaseAsync(file.Path.AbsolutePath, Publishers, Books, Readers, Loans);
                JsonStatus = $"Экспорт: {Publishers.Count} изд., {Books.Count} книг, {Readers.Count} чит., {Loans.Count} выдач";
                ShowMessage("Успех", "База данных сохранена в JSON!", owner);
            }
            catch (Exception ex)
            {
                JsonStatus = $"Ошибка: {ex.Message}";
                ShowMessage("Ошибка", ex.Message, owner);
            }
        }

        // ============================================
        // JSON: ИМПОРТ ВСЕЙ БД
        // ============================================

        [RelayCommand]
        private async Task ImportDatabaseJson()
        {
            var owner = GetCurrentWindow();
            if (owner == null) return;

            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Импорт всей БД из JSON",
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
            });

            if (files.Count == 0) return;
            var filePath = files[0].Path.AbsolutePath;

            try
            {
                JsonStatus = "Чтение JSON...";
                var snapshot = await _jsonService.ImportDatabaseAsync(filePath);

                JsonStatus = "Валидация внешних ключей...";
                var validation = _jsonService.ValidateSnapshot(snapshot);

                // Сохраняем в БД в правильном порядке (сначала родители, потом дети)
                var (pubAdded, pubUpdated, pubDups) = await SavePublishersAsync(validation.ValidPublishers);
                var (bookAdded, bookUpdated, bookDups) = await SaveBooksAsync(validation.ValidBooks);
                var (readAdded, readUpdated, readDups) = await SaveReadersAsync(validation.ValidReaders);
                var (loanAdded, loanUpdated, loanDups) = await SaveLoansAsync(validation.ValidLoans);

                // Обновляем отображение
                await LoadAllAsync();

                // Формируем отчёт
                var sb = new StringBuilder();
                sb.AppendLine($"Импорт завершён:");
                sb.AppendLine($"  Издатели: {pubAdded} добавлено, {pubUpdated} обновлено, {pubDups} дублей пропущено (ошибок валидации: {validation.InvalidPublishers.Count})");
                sb.AppendLine($"  Книги: {bookAdded} добавлено, {bookUpdated} обновлено, {bookDups} дублей пропущено (ошибок валидации: {validation.InvalidBooks.Count})");
                sb.AppendLine($"  Читатели: {readAdded} добавлено, {readUpdated} обновлено, {readDups} дублей пропущено (ошибок валидации: {validation.InvalidReaders.Count})");
                sb.AppendLine($"  Выдачи: {loanAdded} добавлено, {loanUpdated} обновлено, {loanDups} дублей пропущено (ошибок валидации: {validation.InvalidLoans.Count})");

                if (!validation.IsValid)
                {
                    sb.AppendLine($"");
                    sb.AppendLine($"⚠️ Ошибок валидации: {validation.Errors.Count}");
                    foreach (var err in validation.Errors.Take(15))
                        sb.AppendLine($"  • {err}");
                    if (validation.Errors.Count > 15)
                        sb.AppendLine($"  ... и ещё {validation.Errors.Count - 15}");
                }

                JsonStatus = sb.ToString();

                if (!validation.IsValid)
                {
                    var box = MessageBoxManager.GetMessageBoxStandard("Предупреждение",
                        $"Импортировано {validation.TotalImported} записей.\n\n" +
                        $"Пропущено: {validation.TotalSkipped} (ошибки валидации).\n\n" +
                        $"Подробности в статусе.", ButtonEnum.Ok);
                    await box.ShowWindowDialogAsync(owner);
                }
                else
                {
                    ShowMessage("Успех", "База данных полностью импортирована!", owner);
                }
            }
            catch (Exception ex)
            {
                JsonStatus = $"Ошибка: {ex.Message}";
                ShowMessage("Ошибка", ex.Message, owner);
            }
        }

        // ============================================
        // ЯДРО СОХРАНЕНИЯ (с защитой от дублей в БД)
        // ============================================

        private async Task<(int added, int updated, int duplicates)> SavePublishersAsync(List<Publisher> items)
        {
            int added = 0, updated = 0, duplicates = 0;
            var processedIds = new HashSet<int>();

            foreach (var item in items)
            {
                if (!processedIds.Add(item.PublisherId))
                {
                    duplicates++;
                    continue;
                }

                var existing = await _publisherService.getById(item.PublisherId);
                if (existing == null) { await _publisherService.Add(item); added++; }
                else { await _publisherService.Edit(item); updated++; }
            }
            return (added, updated, duplicates);
        }

        private async Task<(int added, int updated, int duplicates)> SaveBooksAsync(List<Book> items)
        {
            int added = 0, updated = 0, duplicates = 0;
            var processedCiphers = new HashSet<string>();

            foreach (var item in items)
            {
                if (!processedCiphers.Add(item.BookCipher))
                {
                    duplicates++;
                    continue;
                }

                var existing = await _bookService.getById(item.BookCipher);
                if (existing == null) { await _bookService.Add(item); added++; }
                else { await _bookService.Edit(item); updated++; }
            }
            return (added, updated, duplicates);
        }

        private async Task<(int added, int updated, int duplicates)> SaveReadersAsync(List<Reader> items)
        {
            int added = 0, updated = 0, duplicates = 0;
            var processedIds = new HashSet<int>();

            foreach (var item in items)
            {
                if (!processedIds.Add(item.ReaderId))
                {
                    duplicates++;
                    continue;
                }

                var existing = await _readerService.getById(item.ReaderId);
                if (existing == null) { await _readerService.Add(item); added++; }
                else { await _readerService.Edit(item); updated++; }
            }
            return (added, updated, duplicates);
        }

        private async Task<(int added, int updated, int duplicates)> SaveLoansAsync(List<Loan> items)
        {
            int added = 0, updated = 0, duplicates = 0;
            var processedIds = new HashSet<int>();

            foreach (var item in items)
            {
                if (!processedIds.Add(item.LoanId))
                {
                    duplicates++;
                    continue;
                }

                var existing = await _loanService.getById(item.LoanId);
                if (existing == null) { await _loanService.Add(item); added++; }
                else { await _loanService.Edit(item); updated++; }
            }
            return (added, updated, duplicates);
        }

        // ============================================
        // ИМПОРТ CSV (с валидацией форматов и дублей PK)
        // ============================================

        private async Task ImportPublishersFromCsvAsync()
        {
            var filePath = await PickFileAsync("Импорт CSV", ".csv", "CSV файл", "*.csv");
            if (filePath == null) return;

            try
            {
                PublishersStatus = "Импорт: валидация...";
                var (valid, invalid) = await _csvImportService.ImportPublishersWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SavePublishersAsync(valid);
                await LoadPublishers();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (pub, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                PublishersStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                PublishersStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportBooksFromCsvAsync()
        {
            var filePath = await PickFileAsync("Импорт CSV", ".csv", "CSV файл", "*.csv");
            if (filePath == null) return;

            try
            {
                BooksStatus = "Импорт: валидация...";
                var (valid, invalid) = await _csvImportService.ImportBooksWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveBooksAsync(valid);
                await LoadBooks();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (book, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                BooksStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                BooksStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportReadersFromCsvAsync()
        {
            var filePath = await PickFileAsync("Импорт CSV", ".csv", "CSV файл", "*.csv");
            if (filePath == null) return;

            try
            {
                ReadersStatus = "Импорт: валидация...";
                var (valid, invalid) = await _csvImportService.ImportReadersWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveReadersAsync(valid);
                await LoadReaders();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (reader, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                ReadersStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                ReadersStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportLoansFromCsvAsync()
        {
            var filePath = await PickFileAsync("Импорт CSV", ".csv", "CSV файл", "*.csv");
            if (filePath == null) return;

            try
            {
                LoansStatus = "Импорт: валидация...";
                var (valid, invalid) = await _csvImportService.ImportLoansWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveLoansAsync(valid);
                await LoadLoans();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (loan, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                LoansStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                LoansStatus = $"Ошибка: {ex.Message}";
            }
        }

        // ============================================
        // ИМПОРТ EXCEL (с валидацией форматов и дублей PK)
        // ============================================

        private async Task ImportPublishersFromExcelAsync()
        {
            var filePath = await PickFileAsync("Импорт Excel", ".xlsx", "Excel файл", "*.xlsx");
            if (filePath == null) return;

            try
            {
                PublishersStatus = "Импорт: валидация...";
                var (valid, invalid) = await _excelService.ImportPublishersWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SavePublishersAsync(valid);
                await LoadPublishers();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (pub, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                PublishersStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                PublishersStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportBooksFromExcelAsync()
        {
            var filePath = await PickFileAsync("Импорт Excel", ".xlsx", "Excel файл", "*.xlsx");
            if (filePath == null) return;

            try
            {
                BooksStatus = "Импорт: валидация...";
                var (valid, invalid) = await _excelService.ImportBooksWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveBooksAsync(valid);
                await LoadBooks();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (book, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                BooksStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                BooksStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportReadersFromExcelAsync()
        {
            var filePath = await PickFileAsync("Импорт Excel", ".xlsx", "Excel файл", "*.xlsx");
            if (filePath == null) return;

            try
            {
                ReadersStatus = "Импорт: валидация...";
                var (valid, invalid) = await _excelService.ImportReadersWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveReadersAsync(valid);
                await LoadReaders();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (reader, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                ReadersStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                ReadersStatus = $"Ошибка: {ex.Message}";
            }
        }

        private async Task ImportLoansFromExcelAsync()
        {
            var filePath = await PickFileAsync("Импорт Excel", ".xlsx", "Excel файл", "*.xlsx");
            if (filePath == null) return;

            try
            {
                LoansStatus = "Импорт: валидация...";
                var (valid, invalid) = await _excelService.ImportLoansWithValidationAsync(filePath);
                var (added, updated, duplicates) = await SaveLoansAsync(valid);
                await LoadLoans();

                var sb = new StringBuilder();
                sb.AppendLine($"Импорт: {valid.Count} (добавлено: {added}, обновлено: {updated}, дублей пропущено: {duplicates})");
                if (invalid.Any())
                {
                    sb.AppendLine($"Пропущено (ошибки валидации): {invalid.Count}");
                    foreach (var (loan, error) in invalid.Take(5))
                        sb.AppendLine($"  • {error}");
                }
                LoansStatus = sb.ToString();

                if (invalid.Any()) ShowWarning($"Импортировано {valid.Count} из {valid.Count + invalid.Count}. Пропущено: {invalid.Count}");
            }
            catch (Exception ex)
            {
                LoansStatus = $"Ошибка: {ex.Message}";
            }
        }

        // ============================================
        // ВСПОМОГАТЕЛЬНЫЕ
        // ============================================

        private async Task LoadAllAsync()
        {
            await LoadPublishers();
            await LoadBooks();
            await LoadReaders();
            await LoadLoans();
        }

        private async Task ExportTableAsync<T>(string defaultFileName, string typeName, string extension, ObservableCollection<T> data, Func<string, IEnumerable<T>, Task> exporter)
        {
            if (data.Count == 0)
            {
                SetStatusForType(typeof(T), "Сначала загрузите данные!");
                return;
            }

            var owner = GetCurrentWindow();
            if (owner == null) return;

            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = $"Экспорт: {typeName}",
                DefaultExtension = extension.TrimStart('.'),
                SuggestedFileName = defaultFileName,
                FileTypeChoices = new[] { new FilePickerFileType(typeName) { Patterns = new[] { $"*{extension}" } } }
            });

            if (file == null) return;

            try
            {
                await exporter(file.Path.AbsolutePath, data);
                ShowMessage("Успех", $"Файл сохранён ({typeName})!", owner);
            }
            catch (Exception ex)
            {
                ShowMessage("Ошибка", ex.Message, owner);
            }
        }

        private void SetStatusForType(Type type, string message)
        {
            if (type == typeof(Publisher)) PublishersStatus = message;
            else if (type == typeof(Book)) BooksStatus = message;
            else if (type == typeof(Reader)) ReadersStatus = message;
            else if (type == typeof(Loan)) LoansStatus = message;
        }

        private async Task<string?> PickFileAsync(string title, string ext, string filterName, string pattern)
        {
            var owner = GetCurrentWindow();
            if (owner == null) return null;
            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return null;

            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = title,
                AllowMultiple = false,
                FileTypeFilter = new[] { new FilePickerFileType(filterName) { Patterns = new[] { pattern } } }
            });
            return files.Count > 0 ? files[0].Path.AbsolutePath : null;
        }

        private void ShowWarning(string message)
        {
            var owner = GetCurrentWindow();
            if (owner == null) return;
            var box = MessageBoxManager.GetMessageBoxStandard("Предупреждение", message, ButtonEnum.Ok);
            _ = box.ShowWindowDialogAsync(owner);
        }

        private static void ShowMessage(string title, string message, Window owner)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(title, message, ButtonEnum.Ok);
            _ = box.ShowWindowDialogAsync(owner);
        }

        private static Window? GetCurrentWindow()
        {
            if (Avalonia.Application.Current?.ApplicationLifetime
                is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
                return desktop.MainWindow;
            return null;
        }
    }
}