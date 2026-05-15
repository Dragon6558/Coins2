using Coins.Data;
using Coins.Models;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Coins.Views.Main.Statistics.Charts
{
    public partial class CategoryChartControl : UserControl
    {
        public IEnumerable<ISeries> CategorySeries { get; set; }

        public CategoryChartControl()
        {
            InitializeComponent();
        }

        public void LoadData(Guid walletId, DateTime startDate, DateTime endDate)
        {
            using var db = new AppDbContext();

            // 1. Получаем расходы за период
            var expenses = db.Transactions
                .Where(t => t.FromWalletId == walletId
                       && t.TypeTransactionId == (int)Transaction.TransactionType.Expense
                       && t.Date >= startDate && t.Date <= endDate)
                .Select(t => new { t.CategoryId, t.Amount, t.Category })
                .ToList();

            // 2. Если данных нет — показываем текст-заглушку
            if (!expenses.Any())
            {
                EmptyText.Visibility = Visibility.Visible;
                Chart.Visibility = Visibility.Collapsed;
                return;
            }

            EmptyText.Visibility = Visibility.Collapsed;
            Chart.Visibility = Visibility.Visible;

            // 3. Группируем по категориям
            var groupedData = expenses
                .Where(e => e.Category != null)
                .GroupBy(e => e.Category.Name)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    TotalAmount = (double)g.Sum(x => x.Amount),
                    Color = SKColor.Parse(g.First().Category.ColorHex ?? "#808080")
                })
                .OrderByDescending(x => x.TotalAmount)
                .ToList();

            // 4. Формируем серии для LiveCharts
            var series = new List<ISeries>();
            foreach (var item in groupedData)
            {
                series.Add(new PieSeries<double>
                {
                    Values = new double[] { item.TotalAmount },
                    Name = item.CategoryName,
                    Fill = new SolidColorPaint(item.Color),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsSize = 12,
                    DataLabelsFormatter = point => $"{point.Coordinate.PrimaryValue:N0} ₽"
                });
            }

            CategorySeries = series;

            DataContext = null;
            DataContext = this;
        }
    }
}