using System;
using System.Windows;
using Wpf.Ui.Controls;

namespace Coins.Views.Main
{
    public partial class MainWindow : FluentWindow
    {
        public MainWindow()
        {
            InitializeComponent();

            // Подписываемся на событие загрузки, чтобы установить стартовую страницу
            Loaded += (s, e) => RootNav.Navigate(typeof(DashboardPage));

        }
    }
}