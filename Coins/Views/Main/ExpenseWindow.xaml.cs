using Coins.Data;
using Coins.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;
using static Transaction;
using WinTextBox = System.Windows.Controls.TextBox;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;
using TextBox = System.Windows.Controls.TextBox;
namespace Coins.Views.Main
{
    public partial class ExpenseWindow : FluentWindow
    {
        private Wallet _selectedWallet;
        public Wallet SelectedWallet
        {
            get => _selectedWallet;
            set
            {
                _selectedWallet = value;
                DataContext = null;
                DataContext = this;
            }
        }

        public ExpenseWindow(Wallet? initialWallet = null)
        {
            InitializeComponent();
            using var db = new AppDbContext();

            SelectedWallet = initialWallet
                ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id && w.IsDefault)
                ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id);

            if (SelectedWallet == null)
            {
                System.Windows.MessageBox.Show(
                    "У вас нет ни одного кошелька. Сначала создайте кошелёк.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }

            LoadData();
            TxDate.SelectedDate = DateTime.Now;
            DataContext = this;
        }

        private void ExpenseWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var textBox = FindChild<TextBox>(AmountBox);
                textBox?.Focus();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var focused = Keyboard.FocusedElement as UIElement;
            if (focused == null) return;

            if (e.Key == Key.Enter || e.Key == Key.Down)
            {
                if (focused == SaveButton)
                {
                    Save_Click(sender, e);
                    e.Handled = true;
                    return;
                }
                var request = new TraversalRequest(FocusNavigationDirection.Next);
                if (focused.MoveFocus(request))
                    e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                var request = new TraversalRequest(FocusNavigationDirection.Previous);
                if (focused.MoveFocus(request))
                    e.Handled = true;
            }
        }

        private void LoadData()
        {
            using var db = new AppDbContext();

            var categories = db.Categories
                .Where(c => c.UserId == AppSession.CurrentUser.Id)
                .OrderByDescending(c => c.IsBuiltIn)
                .ThenBy(c => c.Name)
                .ToList();

            CategoryBox.ItemsSource = categories;

            var lastTransaction = db.Transactions
                .Where(t => t.UserId == AppSession.CurrentUser.Id)
                .OrderByDescending(t => t.Date)
                .FirstOrDefault();

            if (lastTransaction != null)
                CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.Id == lastTransaction.CategoryId);

            if (CategoryBox.SelectedItem == null)
                CategoryBox.SelectedItem = categories.FirstOrDefault(c => c.Name == "Продукты");
        }

        private void ChangeWallet_Click(object sender, RoutedEventArgs e)
        {
            var selectWin = new WalletSelectWindow { Owner = this };
            if (selectWin.ShowDialog() == true && selectWin.SelectedWallet != null)
                SelectedWallet = selectWin.SelectedWallet;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedWallet == null)
            {
                System.Windows.MessageBox.Show("Не выбран кошелёк для списания расхода.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            decimal amount = double.IsNaN((double)AmountBox.Value) ? 0 : (decimal)AmountBox.Value;

            if (amount <= 0)
            {
                System.Windows.MessageBox.Show("Пожалуйста, введите сумму больше нуля.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryBox.SelectedItem is not Category selectedCategory)
            {
                System.Windows.MessageBox.Show("Выберите категорию расходов.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using var db = new AppDbContext();

                var transaction = new Transaction
                {
                    UserId = AppSession.CurrentUser.Id,
                    FromWalletId = SelectedWallet.Id,
                    CategoryId = selectedCategory.Id,
                    TypeTransactionId = (int)TransactionType.Expense,
                    Amount = amount,
                    Date = TxDate.SelectedDate ?? DateTime.Now,
                    Description = NoteBox.Text?.Trim()
                };

                var wallet = db.Wallets.FirstOrDefault(w => w.Id == SelectedWallet.Id);
                if (wallet != null)
                {
                    wallet.Balance -= amount;
                }
                else
                {
                    System.Windows.MessageBox.Show("Кошелёк не найден в базе данных.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                db.Transactions.Add(transaction);
                db.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private static T? FindChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T found) return found;
                var result = FindChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }
    }
}