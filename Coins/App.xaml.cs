using System;
using System.Linq;
using System.Windows;
using Coins.Data;
using Coins.Models;
using Coins.Views.Auth;
using Coins.Views.Main;
using Wpf.Ui.Appearance;

namespace Coins
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // 1. Применяем тему
            string savedTheme = Coins.Properties.Settings.Default.AppTheme;
            ApplyAppTheme(savedTheme);

            // 2. Инициализация БД
            using (var db = new AppDbContext())
            {
                db.Database.EnsureCreated();
            }

            // 3. Авторизация
            string savedIdStr = Coins.Properties.Settings.Default.SavedUserId;
            if (!string.IsNullOrEmpty(savedIdStr) && Guid.TryParse(savedIdStr, out Guid savedId))
            {
                using var db = new AppDbContext();
                var user = db.Users.FirstOrDefault(u => u.Id == savedId);

                if (user != null)
                {
                    AppSession.CurrentUser = user;
                    new MainWindow().Show();
                    return;
                }
            }

            new AuthWindow().Show();
        }

        private void ApplyAppTheme(string themeTag)
        {
            var theme = themeTag switch
            {
                "Dark" => ApplicationTheme.Dark,
                _ => ApplicationTheme.Light,
            };

            ApplicationThemeManager.Apply(theme);
        }
    }
}