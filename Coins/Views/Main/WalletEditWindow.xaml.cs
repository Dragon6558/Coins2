using System;
using System.Linq;
using System.Windows;
using System.Globalization;
using Coins.Data;
using Coins.Models;
using Coins.Helpers;

namespace Coins.Views.Main
{
    public partial class WalletEditWindow : Wpf.Ui.Controls.FluentWindow
    {
        private readonly Wallet? _editingWallet;
        private bool _hasAttemptedSave;

        public WalletEditWindow(Wallet? wallet = null)
        {
            InitializeComponent();
            _editingWallet = wallet;

            CurrencyBox.ItemsSource = CurrencyInfo.All.Select(c => c.Code).ToList();
            TypeBox.ItemsSource = Enum.GetValues(typeof(WalletType));

            if (_editingWallet != null)
            {
                Title = "Редактирование кошелька";
                SaveButton.Content = "Обновить";
                FillFields();
            }
            else
            {
                Title = "Новый кошелек";
                CurrencyBox.SelectedItem = "RUB";
                TypeBox.SelectedItem = WalletType.Карта;
            }
        }

        private void FillFields()
        {
            NameBox.Text = _editingWallet!.Name;
            DescriptionBox.Text = _editingWallet.Description;
            BalanceBox.Text = _editingWallet.Balance?.ToString("N2", CultureInfo.CurrentCulture);
            CurrencyBox.SelectedItem = _editingWallet.Currency;
            TypeBox.SelectedItem = _editingWallet.Type;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _hasAttemptedSave = true;
            if (!Validate()) return;

            decimal.TryParse(
                BalanceBox.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out decimal balance);

            using var db = new AppDbContext();

            if (_editingWallet != null)
            {
                var dbWallet = db.Wallets.Find(_editingWallet.Id);
                if (dbWallet != null)
                    UpdateWalletFields(dbWallet, balance);
            }
            else
            {
                var newWallet = new Wallet
                {
                    Id = Guid.NewGuid(),
                    UserId = AppSession.CurrentUser.Id,
                    IsActive = true
                };
                UpdateWalletFields(newWallet, balance);
                db.Wallets.Add(newWallet);
            }

            db.SaveChanges();
            DialogResult = true;
        }

        private void UpdateWalletFields(Wallet wallet, decimal balance)
        {
            wallet.Name = NameBox.Text.Trim();
            wallet.Description = DescriptionBox.Text.Trim();
            wallet.Balance = balance;
            wallet.Currency = CurrencyBox.SelectedItem.ToString();
            wallet.Type = (WalletType)TypeBox.SelectedItem;
        }

        private bool Validate()
        {
            bool isNameValid = !string.IsNullOrWhiteSpace(NameBox.Text);
            bool isBalanceValid = decimal.TryParse(
                BalanceBox.Text.Replace(',', '.'),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out _);

            if (_hasAttemptedSave)
            {
                // Сбрасываем и выставляем BorderBrush через ClearValue / прямое присвоение
                NameBox.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                if (!isNameValid)
                    NameBox.BorderBrush = System.Windows.Media.Brushes.Red;

                BalanceBox.ClearValue(System.Windows.Controls.Control.BorderBrushProperty);
                if (!isBalanceValid)
                    BalanceBox.BorderBrush = System.Windows.Media.Brushes.Red;
            }

            return isNameValid && isBalanceValid;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
        private void NameBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) => Validate();
        private void BalanceBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e) => Validate();
    }
}