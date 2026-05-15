using Coins.Data;
using Coins.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Controls;

// Убираем неоднозначность — везде используем WPF-UI Button в XAML,
// а в коде нам тег нужен только как object, поэтому алиас не нужен
namespace Coins.Views.Main
{
    public partial class WalletSelectWindow : FluentWindow
    {
        private List<Wallet> _allWallets = [];

        // Вместо DialogResult используем собственное свойство
        public bool Confirmed { get; private set; }
        public Wallet? SelectedWallet { get; private set; }

        public WalletSelectWindow()
        {
            InitializeComponent();
            LoadWallets();
        }

        private void LoadWallets()
        {
            using var db = new AppDbContext();
            _allWallets = db.Wallets
                .Where(w => w.UserId == AppSession.CurrentUser.Id)
                .OrderByDescending(w => w.IsDefault)
                .ThenBy(w => w.Name)
                .ToList();

            WalletsItemsControl.ItemsSource = _allWallets;
        }

        private void Filter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (WalletsItemsControl == null || _allWallets == null) return;

            string? tag = (FilterListBox.SelectedItem as ListBoxItem)?.Tag?.ToString();
            WalletsItemsControl.ItemsSource = tag == "All"
                ? _allWallets
                : _allWallets.Where(w => w.Type.ToString() == tag).ToList();
        }

        private void Wallet_Click(object sender, RoutedEventArgs e)
        {
            // Tag — object, каст не зависит от того, какой Button
            SelectedWallet = (sender as FrameworkElement)?.Tag as Wallet;
            Confirmed = true;
            Close();
        }
    }
}