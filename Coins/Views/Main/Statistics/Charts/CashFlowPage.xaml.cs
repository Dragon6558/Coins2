using Coins.Data;
using Coins.Models;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Controls;

namespace Coins.Views.Main.Statistics.Charts
{
    public partial class CashFlowPage : Page
    {
        private readonly Guid _walletId;
        private readonly DateTime _startDate;
        private readonly DateTime _endDate;
        public IEnumerable<ISeries> CashFlowSeries { get; set; }
        public IEnumerable<Axis> XAxes { get; set; }
        public IEnumerable<Axis> YAxes { get; set; }

        public CashFlowPage(Guid walletId, DateTime startDate, DateTime endDate)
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

            var transactions = db.Transactions
                .Where(t => (t.FromWalletId == _walletId || t.ToWalletId == _walletId)
                       && t.Date >= _startDate && t.Date <= _endDate)
                .ToList();

            var incomeData = transactions
                .Where(t => t.TypeTransactionId == (int)Transaction.TransactionType.Income ||
                           (t.TypeTransactionId == (int)Transaction.TransactionType.Transfer && t.ToWalletId == _walletId))
                .GroupBy(t => t.Date.Date)
                .Select(g => new DateTimePoint(g.Key, (double)g.Sum(x => x.AmountReceived ?? x.Amount)))
                .OrderBy(p => p.DateTime)
                .ToList();

            var expenseData = transactions
                .Where(t => t.TypeTransactionId == (int)Transaction.TransactionType.Expense ||
                           (t.TypeTransactionId == (int)Transaction.TransactionType.Transfer && t.FromWalletId == _walletId))
                .GroupBy(t => t.Date.Date)
                .Select(g => new DateTimePoint(g.Key, (double)g.Sum(x => x.Amount)))
                .OrderBy(p => p.DateTime)
                .ToList();

            CashFlowSeries = new ISeries[]
            {
                new LineSeries<DateTimePoint>
                {
                    Values = incomeData,
                    Name = "Доход",
                    Stroke = new SolidColorPaint(SKColors.LimeGreen) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColors.LimeGreen.WithAlpha(50))
                },
                new LineSeries<DateTimePoint>
                {
                    Values = expenseData,
                    Name = "Расход",
                    Stroke = new SolidColorPaint(SKColors.IndianRed) { StrokeThickness = 3 },
                    Fill = new SolidColorPaint(SKColors.IndianRed.WithAlpha(50))
                }
            };

            XAxes = new Axis[]
            {
                new Axis
                {
                    Labeler = value =>
                    {
                        if (value < DateTime.MinValue.Ticks || value > DateTime.MaxValue.Ticks) return string.Empty;
                        return new DateTime((long)value).ToString("dd MMM");
                    },
                    LabelsRotation = 15,
                    MinStep = TimeSpan.FromDays(1).Ticks
                }
            };

            YAxes = new Axis[] { new Axis { Labeler = value => value.ToString("N0"), MinLimit = 0 } };

            DataContext = this;
        }
    }
}