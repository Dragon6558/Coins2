using Coins.Data;
using Coins.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using Wpf.Ui.Controls;

using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;
using MessageBoxResult = System.Windows.MessageBoxResult;

namespace Coins.Views.Main
{
    public partial class CategoriesWindow : FluentWindow
    {
        public CategoriesWindow()
        {
            InitializeComponent();
            Loaded += CategoriesWindow_Loaded;
        }

        private void CategoriesWindow_Loaded(object sender, RoutedEventArgs e)
        {
            LoadCategories();
        }

        private void LoadCategories()
        {
            using var db = new AppDbContext();

            var categories = db.Categories
                .AsNoTracking()
                .Where(c => c.UserId == AppSession.CurrentUser.Id && c.IsActive)
                .OrderByDescending(c => c.IsBuiltIn)
                .ThenBy(c => c.Name)
                .ToList();

            if (CategoriesItemsControl != null)
            {
                CategoriesItemsControl.ItemsSource = categories;
            }
        }

        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var win = new CategoryEditWindow();
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not Category category)
                return;

            var win = new CategoryEditWindow(category.Id);
            win.Owner = this;
            if (win.ShowDialog() == true)
            {
                LoadCategories();
            }
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not Category category)
                return;

            if (category.IsBuiltIn)
            {
                MessageBox.Show("Системные категории нельзя удалить.",
                    "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить категорию \"{category.Name}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            using var db = new AppDbContext();
            var dbCategory = db.Categories.FirstOrDefault(c => c.Id == category.Id);

            if (dbCategory != null)
            {
                dbCategory.IsActive = false;
                db.SaveChanges();
                LoadCategories();
            }
        }
    }
}