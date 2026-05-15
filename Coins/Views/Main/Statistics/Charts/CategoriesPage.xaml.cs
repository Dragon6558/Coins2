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
    public partial class CategoriesPage : Page
    {
        private readonly Guid _walletId;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;
        public IEnumerable<ISeries> CategorySeries { get; set; }

        public CategoriesPage(Guid walletId, DateTime startDate, DateTime endDate)
        {
            InitializeComponent();
            _walletId = walletId;
            _startDate = startDate;
            _endDate = endDate;
            LoadData();
        }

        private void LoadData()
        {
            using var db = new AppDbContext();

            // Добавлен фильтр по датам: t.Date >= _startDate && t.Date <= _endDate
            var expenses = db.Transactions
                .Where(t => t.FromWalletId == _walletId
                       && t.TypeTransactionId == (int)Transaction.TransactionType.Expense
                       && t.Date >= _startDate && t.Date <= _endDate)
                .Select(t => new { t.CategoryId, t.Amount, t.Category })
                .ToList();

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

            var series = new List<ISeries>();
            bool showPercents = PercentToggle.IsChecked == true;

            foreach (var item in groupedData)
            {
                series.Add(new PieSeries<double>
                {
                    Values = new double[] { item.TotalAmount },
                    Name = item.CategoryName,
                    Fill = new SolidColorPaint(item.Color),
                    DataLabelsPaint = new SolidColorPaint(SKColors.White),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsSize = 14,
                    DataLabelsFormatter = point => showPercents
                        ? $"{point.StackedValue?.Share:P1}"
                        : $"{point.Coordinate.PrimaryValue:N2}"
                });
            }

            CategorySeries = series;
            DataContext = null;
            DataContext = this;
        }

        private void PercentToggle_Toggled(object sender, RoutedEventArgs e)
        {
            if (CategorySeries != null) LoadData();
        }
    }
}