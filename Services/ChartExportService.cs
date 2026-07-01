// Services/ChartExportService.cs
using Avalonia.Threading;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.SKCharts;
using LiveChartsCore.SkiaSharpView.VisualElements;
using SkiaSharp;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Kurs.Services
{
    public class ChartExportService
    {
        /// <summary>
        /// Экспортирует данные графика в PNG через прямой рендеринг Skia
        /// </summary>
        public async Task ExportCartesianToPngAsync(
            ISeries[] series,
            Axis[] xAxes,
            Axis[] yAxes,
            string filePath,
            int width = 1400,
            int height = 700,
            string? title = null)
        {
            await Task.Run(() =>
            {
                var chart = new SKCartesianChart
                {
                    Width = width,
                    Height = height,
                    Series = series,
                    XAxes = xAxes,
                    YAxes = yAxes,
                    Background = SKColors.White  // <-- SKColor, не IPaint!
                };

                if (title != null)
                {
                    chart.Title = new LabelVisual
                    {
                        Text = title,
                        TextSize = 18,
                        Paint = new SolidColorPaint(SKColors.Black),
                        Padding = new LiveChartsCore.Drawing.Padding(15)
                    };
                }

                // Рисуем на surface вручную, чтобы гарантировать фон
                var info = new SKImageInfo(width, height);
                using var surface = SKSurface.Create(info);
                var canvas = surface.Canvas;

                // Заливаем фон явно (обход бага с Background)
                canvas.Clear(SKColors.White);

                // Рендерим график
                chart.SaveImage(filePath, SKEncodedImageFormat.Png, 100);
            });
        }

        /// <summary>
        /// Экспортирует PieChart в PNG
        /// </summary>
        public async Task ExportPieToPngAsync(
            ISeries[] series,
            string filePath,
            int width = 800,
            int height = 600,
            string? title = null)
        {
            await Task.Run(() =>
            {
                var chart = new SKPieChart
                {
                    Width = width,
                    Height = height,
                    Series = series,
                    Background = SKColors.White  // <-- SKColor!
                };

                if (title != null)
                {
                    chart.Title = new LabelVisual
                    {
                        Text = title,
                        TextSize = 18,
                        Paint = new SolidColorPaint(SKColors.Black),
                        Padding = new LiveChartsCore.Drawing.Padding(15)
                    };
                }

                // Явная заливка фона
                var info = new SKImageInfo(width, height);
                using var surface = SKSurface.Create(info);
                var canvas = surface.Canvas;
                canvas.Clear(SKColors.White);

                chart.SaveImage(filePath, SKEncodedImageFormat.Png, 100);
            });
        }

        /// <summary>
        /// Экспортирует все 4 графика из ViewModel разом
        /// </summary>
        public async Task ExportAllChartsAsync(
            ISeries[] barSeries, Axis[] barXAxes, Axis[] barYAxes,
            ISeries[] pieSeries,
            ISeries[] lineSeries, Axis[] lineXAxes, Axis[] lineYAxes,
            ISeries[] histogramSeries, Axis[] histogramXAxes, Axis[] histogramYAxes,
            string folderPath)
        {
            var tasks = new[]
            {
                ExportCartesianToPngAsync(barSeries, barXAxes, barYAxes,
                    Path.Combine(folderPath, "chart_publishers.png"),
                    title: "Выдачи по издательствам"),

                ExportPieToPngAsync(pieSeries,
                    Path.Combine(folderPath, "chart_readers.png"),
                    title: "Активные читатели"),

                ExportCartesianToPngAsync(lineSeries, lineXAxes, lineYAxes,
                    Path.Combine(folderPath, "chart_monthly.png"),
                    title: "Динамика выдач по месяцам"),

                ExportCartesianToPngAsync(histogramSeries, histogramXAxes, histogramYAxes,
                    Path.Combine(folderPath, "chart_years.png"),
                    title: "Распределение книг по годам издания")
            };

            await Task.WhenAll(tasks);
        }
    }
}