using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using Coins.Data;
using Coins.Models;
using Coins.Helpers;

// Разрешаем неоднозначность ссылок через псевдонимы
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;
using MessageBoxResult = System.Windows.MessageBoxResult;

// Пространства имен WPF-UI
using Wpf.Ui.Controls;

namespace Coins.Views.Main
{
    public partial class DashboardPage : Page
    {
        private DispatcherTimer _greetingTimer;
        private Guid _currentWalletId;

        public DashboardPage()
        {
            InitializeComponent();
            Loaded += DashboardPage_Loaded;
            UpdateGreetingText();
            InitializeGreetingTimer();
        }

        private void InitializeGreetingTimer()
        {
            _greetingTimer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(1) };
            _greetingTimer.Tick += (s, e) => UpdateGreetingText();
            _greetingTimer.Start();
        }

        private void UpdateGreetingText()
        {
            if (AppSession.CurrentUser == null) return;
            string greeting = GreetingService.GetTimeBasedGreeting();
            WelcomeText.Text = $"{greeting}, {AppSession.CurrentUser.FirstName}!";
        }

        private void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            UpdateData();
        }

        private void UpdateData()
        {
            using var db = new AppDbContext();
            var userId = AppSession.CurrentUser.Id;

            var userWallets = db.Wallets
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.IsActive)
                .ToList();

            WalletsListShort.ItemsSource = userWallets;

            var primaryWallet = userWallets.FirstOrDefault(w => w.IsDefault) ?? userWallets.FirstOrDefault();
            if (primaryWallet != null)
            {
                _currentWalletId = primaryWallet.Id;
                string symbol = CurrencyInfo.GetSymbol(primaryWallet.Currency);
                TotalBalanceText.Text = $"{primaryWallet.Balance:N2} {symbol}";
                WalletNameTitle.Text = $"Баланс ({primaryWallet.Name})";

                bool isNegative = IsCriticalNegativeBalance(primaryWallet);
                NegativeBalanceBadge.Visibility = isNegative ? Visibility.Visible : Visibility.Collapsed;
            }

            LoadTransactions();
            LoadMiniChart();
        }

        private static bool IsCriticalNegativeBalance(Wallet wallet)
        {
            decimal balance = wallet.Balance ?? 0;
            return wallet.Currency switch
            {
                "RUB" => balance <= -1000,
                "USD" or "EUR" => balance <= -100,
                _ => balance < 0
            };
        }

        private void LoadTransactions()
        {
            using var db = new AppDbContext();
            var userId = AppSession.CurrentUser.Id;

            var transactions = db.Transactions
                .Include(t => t.Category)
                .Include(t => t.FromWallet)
                .Include(t => t.ToWallet)
                .Where(t => t.UserId == userId && (t.FromWalletId == _currentWalletId || t.ToWalletId == _currentWalletId))
                .OrderByDescending(t => t.Date)
                .Take(15)
                .ToList();

            var displayList = transactions.Select(t => CreateDisplayItem(t, _currentWalletId)).Where(x => x != null).ToList();
            TransactionsList.ItemsSource = displayList;
        }

        private static TransactionDisplayItem? CreateDisplayItem(Transaction t, Guid currentWalletId)
        {
            string title, amountText;
            Brush amountBrush;
            string description = string.IsNullOrWhiteSpace(t.Description) ? null : t.Description;
            bool isCurrentFrom = t.FromWalletId == currentWalletId;

            switch (t.TypeTransactionId)
            {
                case 1: // Расход
                    title = t.Category?.Name ?? "Без категории";
                    amountText = $"-{t.Amount:N2} {CurrencyInfo.GetSymbol(t.FromWallet?.Currency ?? "RUB")}";
                    amountBrush = Brushes.Red;
                    break;
                case 2: // Доход
                    title = "Доход";
                    amountText = $"+{t.Amount:N2} {CurrencyInfo.GetSymbol(t.FromWallet?.Currency ?? "RUB")}";
                    amountBrush = Brushes.Green;
                    break;
                case 3: // Перевод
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
                Title = title,
                Date = t.Date.ToString("dd.MM.yyyy"),
                Amount = amountText,
                AmountBrush = amountBrush,
                Description = description ?? ""
            };
        }

        private void LoadMiniChart()
        {
            if (_currentWalletId == Guid.Empty) return;
            var now = DateTime.Now;
            var startOfMonth = new DateTime(now.Year, now.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1).AddDays(-1);
            MiniChart.LoadData(_currentWalletId, startOfMonth, endOfMonth);
        }

        private void TransactionItem_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new HistoryPage());
        }

        private void CopyTransaction_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as System.Windows.Controls.MenuItem;
            var contextMenu = menuItem?.Parent as System.Windows.Controls.ContextMenu;
            var border = contextMenu?.PlacementTarget as FrameworkElement;
            var transaction = border?.DataContext as TransactionDisplayItem;
            if (transaction == null) return;

            string text = $"{transaction.Title}\n{transaction.Date}\n{transaction.Amount}\n{transaction.Description}";
            System.Windows.Clipboard.SetText(text);
        }

        private void EditTransaction_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Редактирование транзакций будет доступно в следующей версии.", "В разработке",
                            MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void DeleteTransaction_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as System.Windows.Controls.MenuItem;
            var contextMenu = menuItem?.Parent as System.Windows.Controls.ContextMenu;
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
                ? "Это перевод. При удалении деньги вернутся на исходные счета. Продолжить?"
                : $"Удалить операцию и вернуть {transaction.Amount:N2} на баланс?";

            var result = MessageBox.Show(message, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                if (transaction.TypeTransactionId == 1 && transaction.FromWallet != null) transaction.FromWallet.Balance += transaction.Amount;
                else if (transaction.TypeTransactionId == 2 && transaction.FromWallet != null) transaction.FromWallet.Balance -= transaction.Amount;
                else if (transaction.TypeTransactionId == 3)
                {
                    if (transaction.FromWallet != null) transaction.FromWallet.Balance += transaction.Amount;
                    if (transaction.ToWallet != null) transaction.ToWallet.Balance -= (transaction.AmountReceived ?? transaction.Amount);
                }

                db.Transactions.Remove(transaction);
                db.SaveChanges();
                UpdateData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ChartCard_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => NavigationService.Navigate(new Statistics.StatisticsPage());
        private void WalletsCard_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) => NavigationService.Navigate(new WalletsPage());
        private void AddWallet_Click(object sender, RoutedEventArgs e) { if (new WalletEditWindow().ShowDialog() == true) UpdateData(); }
        private void ManageCategories_Click(object sender, RoutedEventArgs e) => new CategoriesWindow().ShowDialog();
        private void AddExpense_Click(object sender, RoutedEventArgs e) { if (HasAnyWallet() && new ExpenseWindow().ShowDialog() == true) UpdateData(); }
        private void AddIncome_Click(object sender, RoutedEventArgs e) { if (HasAnyWallet() && new IncomeWindow().ShowDialog() == true) UpdateData(); }
        private void Transfer_Click(object sender, RoutedEventArgs e) { if (HasAnyWallet() && new TransferWindow().ShowDialog() == true) UpdateData(); }

        private bool HasAnyWallet()
        {
            using var db = new AppDbContext();
            bool exists = db.Wallets.Any(w => w.UserId == AppSession.CurrentUser.Id);
            if (!exists)
                MessageBox.Show("Сначала создайте кошелёк.", "Нет кошельков", MessageBoxButton.OK, MessageBoxImage.Warning);
            return exists;
        }
    }
}