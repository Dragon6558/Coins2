using Coins.Models;
using Coins.Views.Auth;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Appearance;

namespace Coins.Views.Main
{
    public partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
            SetCurrentThemeInComboBox();
        }

        private void ThemeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!IsLoaded) return;

            if (ThemeComboBox.SelectedItem is ComboBoxItem item)
            {
                string tag = item.Tag.ToString()!;
                ApplyTheme(tag);

                Properties.Settings.Default.AppTheme = tag;
                Properties.Settings.Default.Save();
            }
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;

            Properties.Settings.Default.SavedUserId = string.Empty;
            Properties.Settings.Default.Save();
            AppSession.CurrentUser = null;

            new AuthWindow().Show();
            Window.GetWindow(this)?.Close();
        }

        private void SetCurrentThemeInComboBox()
        {
            ThemeComboBox.SelectedIndex = Properties.Settings.Default.AppTheme switch
            {
                "Light" => 0,
                "Dark" => 1,
                _ => 2
            };
        }

        private static void ApplyTheme(string tag)
        {
            // WPF-UI 4.x — ApplicationThemeManager
            ApplicationThemeManager.Apply(tag switch
            {
                "Light" => ApplicationTheme.Light,
                "Dark" => ApplicationTheme.Dark,
                _ => ApplicationTheme.Unknown  // следует за системой
            });
        }
    }
}