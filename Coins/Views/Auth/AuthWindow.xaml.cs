using System;
using System.Linq;
using System.Windows;
using Coins.Data;
using Coins.Models;
using Coins.Views.Main;
using Wpf.Ui.Controls;

namespace Coins.Views.Auth
{
    public partial class AuthWindow : FluentWindow
    {
        public AuthWindow()
        {
            InitializeComponent();
        }

        private void LoginClick(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text;
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                System.Windows.MessageBox.Show("Заполните все поля!");
                return;
            }

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == password);

            if (user != null)
            {
                Properties.Settings.Default.SavedUserId = user.Id.ToString();
                Properties.Settings.Default.Save();
                AppSession.CurrentUser = user;
                CategorySeeder.EnsureDefaultCategories(db, user.Id);
                OpenMainWindow();
            }
            else
            {
                System.Windows.MessageBox.Show("Неверная почта или пароль");
            }
        }

        private void RegisterClick(object sender, RoutedEventArgs e)
        {
            if (ConfirmPasswordBox.Visibility == Visibility.Collapsed)
            {
                ConfirmPasswordBox.Visibility = Visibility.Visible;
                return;
            }

            string email = EmailBox.Text;
            string password = PasswordBox.Password;
            string confirm = ConfirmPasswordBox.Password;

            if (password != confirm)
            {
                System.Windows.MessageBox.Show("Пароли не совпадают!");
                return;
            }

            using var db = new AppDbContext();
            if (db.Users.Any(u => u.Email == email))
            {
                System.Windows.MessageBox.Show("Пользователь с такой почтой уже есть!");
                return;
            }

            string nameFromEmail = email.Contains('@') ? email.Split('@')[0] : email;

            var newUser = new User
            {
                Email = email,
                PasswordHash = password,
                FirstName = nameFromEmail,
                LastName = ""
            };

            db.Users.Add(newUser);
            db.SaveChanges();
            AppSession.CurrentUser = newUser;
            CategorySeeder.EnsureDefaultCategories(db, newUser.Id);
            Properties.Settings.Default.SavedUserId = newUser.Id.ToString();
            Properties.Settings.Default.Save();
            System.Windows.MessageBox.Show($"Добро пожаловать, {newUser.FirstName}!");
            OpenMainWindow();
        }

        private void OpenMainWindow()
        {
            new MainWindow().Show();
            Close();
        }
    }
}