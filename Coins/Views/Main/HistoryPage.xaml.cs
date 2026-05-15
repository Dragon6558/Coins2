using Coins.Data;
using Coins.Helpers;
using Coins.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Coins.Views.Main
{
    public partial class HistoryPage : Page
    {
        private int currentPage = 1;
        private const int itemsPerPage = 10;
        private int totalPages = 1;

        private Wallet? _selectedWallet;
        public Wallet? SelectedWallet
        {
            get => _selectedWallet;
            set
            {
                _selectedWallet = value;
                DataContext = null;
                DataContext = this;
                currentPage = 1;
                LoadData();
            }
        }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public HistoryPage()
        {
            InitializeComponent();
            var now = DateTime.Now;
            StartDate = new DateTime(now.Year, now.Month, 1);
            EndDate = StartDate.AddMonths(1).AddDays(-1);

            using var db = new AppDbContext();
            SelectedWallet = db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id && w.IsDefault)
                           ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id);

            if (SelectedWallet == null) LoadData();

            ExcelPackage.License.SetNonCommercialOrganization("My Noncommercial organization");
        }

        private void LoadData()
        {
            if (TransactionsList == null || PageNumbersList == null) return;

            using var db = new AppDbContext();
            var userId = AppSession.CurrentUser.Id;

            var query = db.Transactions
                .Include(t => t.Category)
                .Include(t => t.FromWallet)
                .Include(t => t.ToWallet)
                .Where(t => t.UserId == userId);

            if (SelectedWallet != null)
            {
                var swId = SelectedWallet.Id;
                query = query.Where(t => t.FromWalletId == swId || t.ToWalletId == swId);
            }

            query = query.Where(t => t.Date >= StartDate && t.Date <= EndDate);

            int totalCount = query.Count();
            totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)itemsPerPage));

            var transactions = query
                .OrderByDescending(t => t.Date)
                .Skip((currentPage - 1) * itemsPerPage)
                .Take(itemsPerPage)
                .ToList();

            var currentId = SelectedWallet?.Id ?? Guid.Empty;
            TransactionsList.ItemsSource = transactions
                .Select(t => CreateDisplayItem(t, currentId))
                .Where(x => x != null)
                .ToList();

            UpdatePagination();
        }

        private TransactionDisplayItem? CreateDisplayItem(Transaction t, Guid currentId)
        {
            string title, amountText;
            Brush amountBrush;
            bool isCurrentFrom = t.FromWalletId == currentId;

            switch (t.TypeTransactionId)
            {
                case 1:
                    title = t.Category?.Name ?? "Без категории";
                    amountText = $"-{t.Amount:N2} {CurrencyInfo.GetSymbol(t.FromWallet?.Currency ?? "RUB")}";
                    amountBrush = Brushes.Red;
                    break;
                case 2:
                    title = "Доход";
                    amountText = $"+{t.Amount:N2} {CurrencyInfo.GetSymbol(t.FromWallet?.Currency ?? "RUB")}";
                    amountBrush = Brushes.Green;
                    break;
                case 3:
                    if (isCurrentFrom)
                    {
                        title = $"Перевод в {t.ToWallet?.Name}";
                        amountText = $"-{t.Amount:N2} {CurrencyInfo.GetSymbol(t.FromWallet?.Currency)}";
                        amountBrush = Brushes.Red;
                    }
                    else
                    {
                        title = $"Перевод из {t.FromWallet?.Name}";
                        decimal received = t.AmountReceived ?? t.Amount;
                        amountText = $"+{received:N2} {CurrencyInfo.GetSymbol(t.ToWallet?.Currency)}";
                        amountBrush = Brushes.Green;
                    }
                    break;
                default:
                    return null;
            }

            return new TransactionDisplayItem
            {
                Id = t.Id,
                TypeId = t.TypeTransactionId,
                Title = title,
                Date = t.Date.ToString("dd.MM.yyyy HH:mm"),
                Amount = amountText,
                AmountBrush = amountBrush,
                Description = t.Description ?? ""
            };
        }

        private void UpdatePagination()
        {
            var pages = Enumerable.Range(1, totalPages)
                .Select(i => new PageItem { Number = i, IsSelected = i == currentPage })
                .ToList();

            PageNumbersList.ItemsSource = pages;
            BtnPrevPage.IsEnabled = currentPage > 1;
            BtnNextPage.IsEnabled = currentPage < totalPages;
        }

        private void ChangeWallet_Click(object sender, RoutedEventArgs e)
        {
            var selectWin = new WalletSelectWindow { Owner = Window.GetWindow(this) };
            selectWin.ShowDialog();

            // Используем Confirmed вместо DialogResult
            if (selectWin.Confirmed && selectWin.SelectedWallet != null)
                SelectedWallet = selectWin.SelectedWallet;
        }

        private void PeriodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomDatePanel == null) return;

            var now = DateTime.Now;
            CustomDatePanel.Visibility = Visibility.Collapsed;

            switch (PeriodComboBox.SelectedIndex)
            {
                case 0:
                    StartDate = new DateTime(now.Year, now.Month, 1);
                    EndDate = StartDate.AddMonths(1).AddDays(-1);
                    break;
                case 1:
                    StartDate = new DateTime(now.Year, 1, 1);
                    EndDate = new DateTime(now.Year, 12, 31);
                    break;
                case 2:
                    StartDate = DateTime.MinValue;
                    EndDate = DateTime.MaxValue;
                    break;
                case 3:
                    CustomDatePanel.Visibility = Visibility.Visible;
                    return;
            }

            currentPage = 1;
            LoadData();
        }

        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (StartDatePicker.SelectedDate != null && EndDatePicker.SelectedDate != null)
            {
                StartDate = StartDatePicker.SelectedDate.Value;
                EndDate = EndDatePicker.SelectedDate.Value;
                currentPage = 1;
                LoadData();
            }
        }

        private void PageNumber_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is PageItem page)
            {
                currentPage = page.Number;
                LoadData();
            }
        }

        private void PrevPage_Click(object sender, RoutedEventArgs e) { currentPage--; LoadData(); }
        private void NextPage_Click(object sender, RoutedEventArgs e) { currentPage++; LoadData(); }

        private void CopyTransaction_Click(object sender, RoutedEventArgs e) { /* TODO */ }
        private void EditTransaction_Click(object sender, RoutedEventArgs e) { /* TODO */ }

        private void DeleteTransaction_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            var contextMenu = menuItem?.Parent as ContextMenu;
            var border = contextMenu?.PlacementTarget as FrameworkElement;
            var selectedItem = border?.DataContext as TransactionDisplayItem;
            if (selectedItem == null) return;

            using var db = new AppDbContext();
            var transaction = db.Transactions
                .Include(t => t.FromWallet)
                .Include(t => t.ToWallet)
                .FirstOrDefault(t => t.Id == selectedItem.Id);

            if (transaction == null) return;

            string message = transaction.TypeTransactionId == 3
                ? $"Это перевод. При удалении:\n" +
                  $"• Деньги вернутся на {transaction.FromWallet?.Name}\n" +
                  $"• Деньги спишутся с {transaction.ToWallet?.Name}\n" +
                  $"Операция исчезнет из истории обоих кошельков. Продолжить?"
                : $"Удалить операцию и вернуть {transaction.Amount:N2} ₽ на баланс кошелька {transaction.FromWallet?.Name}?";

            if (MessageBox.Show(message, "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            try
            {
                switch (transaction.TypeTransactionId)
                {
                    case 1:
                        if (transaction.FromWallet != null)
                            transaction.FromWallet.Balance += transaction.Amount;
                        break;
                    case 2:
                        if (transaction.FromWallet != null)
                            transaction.FromWallet.Balance -= transaction.Amount;
                        break;
                    case 3:
                        if (transaction.FromWallet != null)
                            transaction.FromWallet.Balance += transaction.Amount;
                        if (transaction.ToWallet != null)
                            transaction.ToWallet.Balance -= (transaction.AmountReceived ?? transaction.Amount);
                        break;
                }

                db.Transactions.Remove(transaction);
                db.SaveChanges();
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                var userId = AppSession.CurrentUser.Id;

                var query = db.Transactions
                    .Include(t => t.Category)
                    .Include(t => t.FromWallet)
                    .Include(t => t.ToWallet)
                    .Where(t => t.UserId == userId);

                if (SelectedWallet != null)
                {
                    var swId = SelectedWallet.Id;
                    query = query.Where(t => t.FromWalletId == swId || t.ToWalletId == swId);
                }

                query = query.Where(t => t.Date >= StartDate && t.Date <= EndDate);
                var transactions = query.OrderByDescending(t => t.Date).ToList();

                if (!transactions.Any())
                {
                    MessageBox.Show("Нет данных для экспорта.", "Информация",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                using var package = new ExcelPackage();
                var ws = package.Workbook.Worksheets.Add("История операций");

                string[] headers = ["Дата", "Тип", "Категория", "Сумма", "Списано с", "Зачислено на", "Комментарий"];
                for (int i = 0; i < headers.Length; i++)
                    ws.Cells[1, i + 1].Value = headers[i];

                using (var range = ws.Cells[1, 1, 1, headers.Length])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                }

                int row = 2;
                foreach (var t in transactions)
                {
                    string type = t.TypeTransactionId switch
                    {
                        1 => "Расход",
                        2 => "Доход",
                        3 => "Перевод",
                        _ => "Неизвестно"
                    };
                    string amount = (t.TypeTransactionId == 3 && t.ToWalletId == SelectedWallet?.Id)
                        ? (t.AmountReceived ?? t.Amount).ToString("N2")
                        : t.Amount.ToString("N2");

                    ws.Cells[row, 1].Value = t.Date.ToString("dd.MM.yyyy HH:mm");
                    ws.Cells[row, 2].Value = type;
                    ws.Cells[row, 3].Value = t.Category?.Name ?? (t.TypeTransactionId == 2 ? "Доход" : "");
                    ws.Cells[row, 4].Value = amount;
                    ws.Cells[row, 5].Value = t.FromWallet?.Name ?? "";
                    ws.Cells[row, 6].Value = t.ToWallet?.Name ?? "";
                    ws.Cells[row, 7].Value = t.Description ?? "";
                    row++;
                }

                ws.Cells[1, 1, row - 1, headers.Length].AutoFitColumns();

                var saveDialog = new SaveFileDialog
                {
                    Filter = "Excel файлы (*.xlsx)|*.xlsx",
                    DefaultExt = "xlsx",
                    FileName = $"История_операций_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveDialog.ShowDialog() == true)
                {
                    File.WriteAllBytes(saveDialog.FileName, package.GetAsByteArray());
                    MessageBox.Show($"Экспорт выполнен успешно.\nФайл: {saveDialog.FileName}",
                        "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public class PageItem
    {
        public int Number { get; set; }
        public bool IsSelected { get; set; }
    }
}