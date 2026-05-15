using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using Coins.Data;
using Coins.Models;

using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;
using MessageBoxResult = System.Windows.MessageBoxResult;

namespace Coins.Views.Main
{
    public partial class WalletsPage : Page
    {
        private string _currentFilter = "All";

        public WalletsPage()
        {
            InitializeComponent();
            Loaded += (s, e) => LoadWallets();
        }

        private void LoadWallets()
        {
            if (WalletsItemsControl == null)
                return;

            using var db = new AppDbContext();
            var userId = AppSession.CurrentUser.Id;

            var query = db.Wallets
                .AsNoTracking()
                .Where(w => w.UserId == userId && w.IsActive);

            if (_currentFilter != "All")
            {
                if (Enum.TryParse<WalletType>(_currentFilter, out var walletType))
                {
                    query = query.Where(w => w.Type == walletType);
                }
            }

            WalletsItemsControl.ItemsSource = query
                .OrderByDescending(w => w.IsDefault)
                .ThenBy(w => w.Name)
                .ToList();
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FilterListBox.SelectedItem is ListBoxItem selectedItem)
            {
                _currentFilter = selectedItem.Tag?.ToString() ?? "All";
                LoadWallets();
            }
        }

        private void SetDefault_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is Wallet wallet)
            {
                using var db = new AppDbContext();
                var userId = AppSession.CurrentUser.Id;

                db.Database.ExecuteSqlRaw(
                    "UPDATE Wallets SET IsDefault = 0 WHERE UserId = {0}",
                    userId);

                var dbWallet = db.Wallets.FirstOrDefault(w => w.Id == wallet.Id);
                if (dbWallet != null)
                {
                    dbWallet.IsDefault = true;
                    db.SaveChanges();
                }

                LoadWallets();
            }
        }

        private void AddWallet_Click(object sender, RoutedEventArgs e)
        {
            if (new WalletEditWindow().ShowDialog() == true)
                LoadWallets();
        }

        private void EditWallet_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is Wallet wallet)
            {
                if (new WalletEditWindow(wallet).ShowDialog() == true)
                    LoadWallets();
            }
        }

        private void DeleteWallet_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element && element.Tag is Wallet wallet)
            {
                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить кошелек \"{wallet.Name}\"?\nИстория операций сохранится, но кошелек будет скрыт.",
                    "Удаление",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    using var db = new AppDbContext();
                    var dbWallet = db.Wallets.FirstOrDefault(w => w.Id == wallet.Id);
                    if (dbWallet != null)
                    {
                        dbWallet.IsActive = false;
                        dbWallet.IsDefault = false;
                        db.SaveChanges();
                        LoadWallets();
                    }
                }
            }
        }
    }
}