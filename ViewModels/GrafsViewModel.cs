// ViewModels/GrafsViewModel.cs
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Kurs.Models;
using Kurs.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Kurs.ViewModels
{
    public partial class GrafsViewModel : ViewModelBase
    {
        private readonly ReportService _reportService;
        private readonly ChartExportService _chartExportService;

        [ObservableProperty]
        private string _statusMessage = "Нажмите 'Построить графики'";

        [ObservableProperty]
        private int _selectedChartIndex = 0;

        // === Вкладка 1: Столбчатый график ===
        [ObservableProperty]
        private ISeries[] _barSeries = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _barXAxes = new[]
        {
            new Axis { Labels = Array.Empty<string>(), TextSize = 12, LabelsRotation = 45 }
        };

        [ObservableProperty]
        private Axis[] _barYAxes = new[]
        {
            new Axis { Name = "Количество выдач", TextSize = 12 }
        };

        [ObservableProperty]
        private string _barStats = string.Empty;

        // === Вкладка 2: Круговой график ===
        [ObservableProperty]
        private ISeries[] _pieSeries = Array.Empty<ISeries>();

        [ObservableProperty]
        private string _pieStats = string.Empty;

        // === Вкладка 3: Линейный график ===
        [ObservableProperty]
        private ISeries[] _lineSeries = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _lineXAxes = new[]
        {
            new Axis { Labels = Array.Empty<string>(), TextSize = 11, LabelsRotation = 30 }
        };

        [ObservableProperty]
        private Axis[] _lineYAxes = new[]
        {
            new Axis { Name = "Количество выдач", TextSize = 12 }
        };

        [ObservableProperty]
        private string _lineStats = string.Empty;

        // === Вкладка 4: Гистограмма ===
        [ObservableProperty]
        private ISeries[] _histogramSeries = Array.Empty<ISeries>();

        [ObservableProperty]
        private Axis[] _histogramXAxes = new[]
        {
            new Axis { Labels = Array.Empty<string>(), TextSize = 11, LabelsRotation = 45 }
        };

        [ObservableProperty]
        private Axis[] _histogramYAxes = new[]
        {
            new Axis { Name = "Количество", TextSize = 12 }
        };

        [ObservableProperty]
        private string _histogramStats = string.Empty;

        public GrafsViewModel()
        {
            _reportService = new ReportService();
            _chartExportService = new ChartExportService();
        }

        [RelayCommand]
        private async Task BuildAllCharts()
        {
            StatusMessage = "Загрузка данных...";

            try
            {
                await BuildBarChart();
                await BuildPieChart();
                await BuildLineChart();
                await BuildHistogram();

                StatusMessage = "Графики построены";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        [RelayCommand]
        private async Task BuildCurrentChart()
        {
            StatusMessage = "Загрузка данных...";

            try
            {
                switch (SelectedChartIndex)
                {
                    case 0: await BuildBarChart(); break;
                    case 1: await BuildPieChart(); break;
                    case 2: await BuildLineChart(); break;
                    case 3: await BuildHistogram(); break;
                }

                StatusMessage = "График построен";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
        }

        // === ЭКСПОРТ В PNG ===

        [RelayCommand]
        private async Task ExportCurrentChart()
        {
            var owner = GetCurrentWindow();
            if (owner == null) return;

            var topLevel = TopLevel.GetTopLevel(owner);
            if (topLevel == null) return;

            var file = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить график как PNG",
                DefaultExtension = "png",
                FileTypeChoices = new[]
                {
                    new FilePickerFileType("PNG изображение") { Patterns = new[] { "*.png" } }
                }
            });

            if (file == null) return;

            try
            {
                StatusMessage = "Экспорт графика...";

                switch (SelectedChartIndex)
                {
                    case 0:
                        await _chartExportService.ExportCartesianToPngAsync(
                            BarSeries, BarXAxes, BarYAxes,
                            file.Path.AbsolutePath, 1400, 700, "Выдачи по издательствам");
                        break;

                    case 1:
                        await _chartExportService.ExportPieToPngAsync(
                            PieSeries,
                            file.Path.AbsolutePath, 800, 600, "Активные читатели");
                        break;

                    case 2:
                        await _chartExportService.ExportCartesianToPngAsync(
                            LineSeries, LineXAxes, LineYAxes,
                            file.Path.AbsolutePath, 1400, 700, "Динамика выдач по месяцам");
                        break;

                    case 3:
                        await _chartExportService.ExportCartesianToPngAsync(
                            HistogramSeries, HistogramXAxes, HistogramYAxes,
                            file.Path.AbsolutePath, 1400, 700, "Распределение книг по годам издания");
                        break;

                    default:
                        throw new InvalidOperationException("Неизвестный тип графика");
                }

                StatusMessage = $"График сохранён: {Path.GetFileName(file.Path.AbsolutePath)}";

                // === ОКНО ПОДТВЕРЖДЕНИЯ СОХРАНЕНИЯ ===
                var (width, height) = SelectedChartIndex == 1 ? (800, 600) : (1400, 700);
                var confirmBox = MessageBoxManager.GetMessageBoxStandard(
                    "Успех",
                    $"График сохранён:\n{file.Path.AbsolutePath}\n\nРазмер: {width}×{height} px (PNG)",
                    ButtonEnum.Ok);
                await confirmBox.ShowWindowDialogAsync(owner);
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка экспорта: {ex.Message}";

                var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", ex.Message, ButtonEnum.Ok);
                await box.ShowWindowDialogAsync(owner);
            }
        }

        // === ПОСТРОЕНИЕ ГРАФИКОВ ===

        private async Task BuildBarChart()
        {
            var reportData = await _reportService.GetPublisherSummaryAsync();

            if (reportData.Count == 0)
            {
                BarStats = "Нет данных";
                return;
            }

            var sortedData = reportData.OrderByDescending(p => p.LoanCount).Take(15).ToList();

            BarSeries = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Name = "Выдачи",
                    Values = sortedData.Select(p => p.LoanCount).ToArray(),
                    Fill = new SolidColorPaint(SKColors.SteelBlue),
                    Stroke = null,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 11,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                }
            };

            BarXAxes = new[]
            {
                new Axis
                {
                    Labels = sortedData.Select(p =>
                        string.IsNullOrEmpty(p.PublisherName)
                            ? $"ID:{p.PublisherId}"
                            : Truncate(p.PublisherName, 20)
                    ).ToArray(),
                    TextSize = 11,
                    LabelsRotation = 45
                }
            };

            BarStats = $"Издательств: {sortedData.Count} | " +
                      $"Всего выдач: {sortedData.Sum(x => x.LoanCount)}";
        }

        private async Task BuildPieChart()
        {
            var readerActivity = await _reportService.GetReaderActivityAsync();

            if (readerActivity.Count == 0)
            {
                PieStats = "Нет данных о читателях";
                return;
            }

            var thresholdDate = DateTime.Now.AddMonths(-1);
            int activeReaders = readerActivity.Count(r => r.LastLoanDate >= thresholdDate);
            int inactiveReaders = readerActivity.Count - activeReaders;

            PieStats = $"Всего: {readerActivity.Count} | " +
                      $"Активных: {activeReaders} | " +
                      $"Неактивных: {inactiveReaders}";

            PieSeries = new ISeries[]
            {
                new PieSeries<int>
                {
                    Name = "Активные читатели",
                    Values = new[] { activeReaders },
                    Fill = new SolidColorPaint(SKColors.ForestGreen),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 14,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    InnerRadius = 60
                },
                new PieSeries<int>
                {
                    Name = "Неактивные читатели",
                    Values = new[] { inactiveReaders },
                    Fill = new SolidColorPaint(SKColors.Crimson),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsSize = 14,
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    InnerRadius = 60
                }
            };
        }

        private async Task BuildLineChart()
        {
            var monthlyData = await _reportService.GetMonthlyLoanDynamicsAsync();

            if (monthlyData.Count == 0)
            {
                LineStats = "Нет данных о выдачах";
                return;
            }

            var totalLoans = monthlyData.Sum(x => x.LoanCount);
            var avgPerMonth = monthlyData.Count > 0 ? totalLoans / monthlyData.Count : 0;
            var maxMonth = monthlyData.OrderByDescending(x => x.LoanCount).First();

            LineStats = $"Всего выдач: {totalLoans} | " +
                       $"Месяцев: {monthlyData.Count} | " +
                       $"Среднее: {avgPerMonth} | " +
                       $"Пик: {maxMonth.MonthName} ({maxMonth.LoanCount})";

            LineSeries = new ISeries[]
            {
                new LineSeries<int>
                {
                    Name = "Выдачи",
                    Values = monthlyData.Select(m => m.LoanCount).ToArray(),
                    Fill = new SolidColorPaint(SKColors.LightSkyBlue.WithAlpha(80)),
                    Stroke = new SolidColorPaint(SKColors.SteelBlue) { StrokeThickness = 3 },
                    GeometryFill = new SolidColorPaint(SKColors.SteelBlue),
                    GeometrySize = 8,
                    LineSmoothness = 0.5,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                }
            };

            LineXAxes = new[]
            {
                new Axis
                {
                    Labels = monthlyData.Select(m => m.MonthName).ToArray(),
                    TextSize = 11,
                    LabelsRotation = 30
                }
            };
        }

        private async Task BuildHistogram()
        {
            var yearData = await _reportService.GetBookYearDistributionAsync();

            if (yearData.Count == 0)
            {
                HistogramStats = "Нет данных о годах издания";
                return;
            }

            var totalBooks = yearData.Sum(x => x.BookCount);
            var totalCopies = yearData.Sum(x => x.TotalCopies);
            var earliestYear = yearData.Min(x => x.Year);
            var latestYear = yearData.Max(x => x.Year);
            var peakYear = yearData.OrderByDescending(x => x.BookCount).First();

            var displayData = yearData.Count > 20 ? GroupByDecade(yearData) : yearData;

            HistogramStats = $"Наименований: {totalBooks} | " +
                            $"Экземпляров: {totalCopies} | " +
                            $"Период: {earliestYear}-{latestYear} | " +
                            $"Пик: {peakYear.Year} ({peakYear.BookCount} наим.)";

            HistogramSeries = new ISeries[]
            {
                new ColumnSeries<int>
                {
                    Name = "Наименований",
                    Values = displayData.Select(d => d.BookCount).ToArray(),
                    Fill = new SolidColorPaint(SKColors.MediumPurple),
                    Stroke = null,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                },
                new ColumnSeries<int>
                {
                    Name = "Экземпляров",
                    Values = displayData.Select(d => d.TotalCopies).ToArray(),
                    Fill = new SolidColorPaint(SKColors.Orange.WithAlpha(180)),
                    Stroke = null,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsSize = 10,
                    DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                }
            };

            HistogramXAxes = new[]
            {
                new Axis
                {
                    Labels = displayData.Select(d => d.Year.ToString()).ToArray(),
                    TextSize = 11,
                    LabelsRotation = 45,
                    Name = "Год издания"
                }
            };
        }

        private static List<BookYearDistributionReport> GroupByDecade(List<BookYearDistributionReport> data)
        {
            return data
                .GroupBy(d => d.Year / 10 * 10)
                .Select(g => new BookYearDistributionReport
                {
                    Year = g.Key,
                    BookCount = g.Sum(x => x.BookCount),
                    TotalCopies = g.Sum(x => x.TotalCopies)
                })
                .OrderBy(x => x.Year)
                .ToList();
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return string.Empty;
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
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