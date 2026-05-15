using Coins.Data;
using Coins.Helpers;
using Coins.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace Coins.Views.Main
{
    public partial class TransferWindow : FluentWindow
    {
        private Wallet? _fromWallet;
        private Wallet? _toWallet;

        public Wallet? FromWallet
        {
            get => _fromWallet;
            set { _fromWallet = value; OnDataChanged(); }
        }

        public Wallet? ToWallet
        {
            get => _toWallet;
            set { _toWallet = value; OnDataChanged(); }
        }

        public TransferWindow(Wallet? initialWallet = null)
        {
            InitializeComponent();
            using var db = new AppDbContext();
            var userId = AppSession.CurrentUser.Id;

            _fromWallet = initialWallet
                ?? db.Wallets.FirstOrDefault(w => w.UserId == userId && w.IsDefault)
                ?? db.Wallets.FirstOrDefault(w => w.UserId == userId);

            var fromId = _fromWallet?.Id;
            _toWallet = db.Wallets.FirstOrDefault(w => w.UserId == userId && w.Id != fromId);

            TxDate.SelectedDate = DateTime.Now;
            DataContext = this;
            OnDataChanged();
        }

        private void TransferWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Dispatcher.BeginInvoke(() =>
            {
                var textBox = FindChild<System.Windows.Controls.TextBox>(AmountBox);
                textBox?.Focus();
            });
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            var focused = Keyboard.FocusedElement as UIElement;
            if (focused == null) return;

            if (e.Key == Key.Enter || e.Key == Key.Down)
            {
                if (focused == SaveButton) { Save_Click(sender, e); e.Handled = true; return; }
                if (focused.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)))
                    e.Handled = true;
            }
            else if (e.Key == Key.Up)
            {
                if (focused.MoveFocus(new TraversalRequest(FocusNavigationDirection.Previous)))
                    e.Handled = true;
            }
        }

        private void OnDataChanged()
        {
            if (FromWallet != null && ToWallet != null && ConversionPanel != null)
            {
                bool isDifferent = FromWallet.Currency != ToWallet.Currency;
                ConversionPanel.Visibility = isDifferent ? Visibility.Visible : Visibility.Collapsed;

                if (isDifferent)
                {
                    RateInfoText.Text = $"Перевод из {FromWallet.Currency} в {ToWallet.Currency}. Введите итоговую сумму.";
                    TargetAmountBox.Value = null;
                }
                else
                {
                    if (double.TryParse(AmountBox.Text, out double amount))
                        TargetAmountBox.Value = amount;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (FromWallet == null || ToWallet == null)
            {
                MessageBox.Show("Выберите кошельки для перевода.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (FromWallet.Id == ToWallet.Id)
            {
                MessageBox.Show("Нельзя перевести средства на тот же кошелёк.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!double.TryParse(AmountBox.Text, out double amountFromDouble) || amountFromDouble <= 0)
            {
                MessageBox.Show("Введите положительную сумму списания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                AmountBox.Focus();
                return;
            }
            decimal amountFrom = (decimal)amountFromDouble;

            bool differentCurrencies = FromWallet.Currency != ToWallet.Currency;
            decimal amountTo;

            if (differentCurrencies)
            {
                if (TargetAmountBox.Value == null || TargetAmountBox.Value.Value <= 0)
                {
                    MessageBox.Show("Введите положительную сумму зачисления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    TargetAmountBox.Focus();
                    return;
                }
                amountTo = (decimal)TargetAmountBox.Value.Value;
            }
            else
            {
                amountTo = amountFrom;
            }

            try
            {
                using var db = new AppDbContext();
                var transferTx = new Transaction
                {
                    UserId = AppSession.CurrentUser.Id,
                    FromWalletId = FromWallet.Id,
                    ToWalletId = ToWallet.Id,
                    TypeTransactionId = (int)Transaction.TransactionType.Transfer,
                    Amount = amountFrom,
                    AmountReceived = differentCurrencies ? amountTo : null,
                    Date = TxDate.SelectedDate ?? DateTime.Now,
                    Description = NoteBox.Text?.Trim() ?? $"Перевод: {FromWallet.Name} -> {ToWallet.Name}"
                };

                var dbFrom = db.Wallets.Find(FromWallet.Id);
                var dbTo = db.Wallets.Find(ToWallet.Id);

                if (dbFrom == null || dbTo == null)
                {
                    MessageBox.Show("Не удалось найти кошельки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                dbFrom.Balance -= amountFrom;
                dbTo.Balance += amountTo;
                db.Transactions.Add(transferTx);
                db.SaveChanges();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SwapWallets_Click(object sender, RoutedEventArgs e)
        {
            var temp = FromWallet;
            FromWallet = ToWallet;
            ToWallet = temp;
        }

        private void ChangeFromWallet_Click(object sender, RoutedEventArgs e) => SelectWallet(true);
        private void ChangeToWallet_Click(object sender, RoutedEventArgs e) => SelectWallet(false);

        private void SelectWallet(bool isFrom)
        {
            var selectWin = new WalletSelectWindow();
            selectWin.Owner = this;
            if (selectWin.ShowDialog() == true && selectWin.SelectedWallet != null)
            {
                if (isFrom) FromWallet = selectWin.SelectedWallet;
                else ToWallet = selectWin.SelectedWallet;
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();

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