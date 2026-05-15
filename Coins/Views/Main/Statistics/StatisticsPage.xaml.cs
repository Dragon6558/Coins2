using Coins.Data;
using Coins.Models;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Coins.Views.Main.Statistics
{
    public partial class StatisticsPage : Page
    {
        private Wallet _selectedWallet;
        public Wallet SelectedWallet
        {
            get => _selectedWallet;
            set { _selectedWallet = value; DataContext = null; DataContext = this; UpdateChart(); }
        }

        // Поля для хранения выбранного периода
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public StatisticsPage()
        {
            InitializeComponent();
            
            // Установка периода по умолчанию: Текущий месяц
            var now = DateTime.Now;
            StartDate = new DateTime(now.Year, now.Month, 1);
            EndDate = StartDate.AddMonths(1).AddDays(-1);

            using var db = new AppDbContext();
            SelectedWallet = db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id && w.IsDefault)
                            ?? db.Wallets.FirstOrDefault(w => w.UserId == AppSession.CurrentUser.Id);
        }

        private void ChangeWallet_Click(object sender, RoutedEventArgs e)
        {
            var selectWin = new WalletSelectWindow { Owner = Window.GetWindow(this) };
            if (selectWin.ShowDialog() == true && selectWin.SelectedWallet != null)
                SelectedWallet = selectWin.SelectedWallet;
        }

        // Обработчик для комбобокса периода (нужно добавить в XAML)
        private void PeriodComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CustomDatePanel == null) return;

            var now = DateTime.Now;
            CustomDatePanel.Visibility = Visibility.Collapsed;

            switch (PeriodComboBox.SelectedIndex)
            {
                case 0: // Месяц
                    StartDate = new DateTime(now.Year, now.Month, 1);
                    EndDate = StartDate.AddMonths(1).AddDays(-1);
                    break;
                case 1: // Год
                    StartDate = new DateTime(now.Year, 1, 1);
                    EndDate = new DateTime(now.Year, 12, 31);
                    break;
                case 2: // Весь период
                    StartDate = DateTime.MinValue;
                    EndDate = DateTime.MaxValue;
                    break;
                case 3: // Произвольно
                    CustomDatePanel.Visibility = Visibility.Visible;
                    return; // Не обновляем график, пока не выберут даты
            }
            UpdateChart();
        }

        private void Date_Changed(object sender, SelectionChangedEventArgs e)
        {
            if (StartDatePicker.SelectedDate != null && EndDatePicker.SelectedDate != null)
            {
                StartDate = StartDatePicker.SelectedDate.Value;
                EndDate = EndDatePicker.SelectedDate.Value;
                UpdateChart();
            }
        }

        private void UpdateChart()
        {
            if (SelectedWallet == null) return;

            if (BtnCategories.IsChecked == true) ShowCategories();
            else ShowCashFlow();
        }

        private void ShowCategories()
        {
            if (SelectedWallet != null)
                StatsFrame.Navigate(new Charts.CategoriesPage(SelectedWallet.Id, StartDate, EndDate));
        }

        private void ShowCashFlow()
        {
            if (SelectedWallet != null)
                StatsFrame.Navigate(new Charts.CashFlowPage(SelectedWallet.Id, StartDate, EndDate));
        }

        private void ShowCategories_Click(object sender, RoutedEventArgs e) => ShowCategories();
        private void ShowCashFlow_Click(object sender, RoutedEventArgs e) => ShowCashFlow();
    }
}