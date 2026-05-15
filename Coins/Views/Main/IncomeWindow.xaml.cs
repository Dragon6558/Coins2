using Coins.Data;
using Coins.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;
using static Transaction;

using WinTextBox = System.Windows.Controls.TextBox;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace Coins.Views.Main
{
    public partial class IncomeWindow : FluentWindow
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

        public IncomeWindow(Wallet? initialWallet = null)
        {
            InitializeComponent();
            using var db = new AppDbContext();

            SelectedWallet = initialWallet
                ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id && w.IsDefault)
                ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id);

            if (SelectedWallet == null)
            {
                MessageBox.Show(
                    "У вас нет ни одного кошелька. Сначала создайте кошелёк.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }

            TxDate.SelectedDate = DateTime.Now;
            DataContext = this;
        }

        private void IncomeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(new Action(() =>
            {
                var textBox = FindChild<WinTextBox>(AmountBox);
                textBox?.Focus();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.FocusedElement is not UIElement focused) return;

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
                MessageBox.Show("Нет доступных кошельков. Создайте кошелёк.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // AmountBox.Value возвращает double? — обрабатываем null и NaN
            double rawValue = AmountBox.Value ?? double.NaN;
            decimal amount = double.IsNaN(rawValue) ? 0 : (decimal)rawValue;

            if (amount <= 0)
            {
                MessageBox.Show("Введите сумму дохода.",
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
                    CategoryId = null,
                    TypeTransactionId = (int)TransactionType.Income,
                    Amount = amount,
                    Date = TxDate.SelectedDate ?? DateTime.Now,
                    Description = NoteBox.Text?.Trim()
                };

                var wallet = db.Wallets.FirstOrDefault(w => w.Id == SelectedWallet.Id);
                if (wallet != null)
                {
                    wallet.Balance += amount;
                }
                else
                {
                    MessageBox.Show("Кошелёк не найден в базе данных.",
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
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}",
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