using Coins.Converters;
using Coins.Data;
using Coins.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Wpf.Ui.Controls;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace Coins.Views.Main
{
    public partial class CategoryEditWindow : FluentWindow
    {
        private readonly bool _isEditMode;
        private readonly int? _categoryId;

        private bool _isNameTouched;

        public CategoryEditWindow()
        {
            InitializeComponent();

            _isEditMode = false;

            Init();
        }

        public CategoryEditWindow(int categoryId)
        {
            InitializeComponent();

            _isEditMode = true;
            _categoryId = categoryId;

            Init();
            LoadData();

            _isNameTouched = true;
        }

        private void Init()
        {
            IconBox.ItemsSource = CategoryResources.Icons;
            ColorBox.ItemsSource = CategoryResources.Colors;

            if (!_isEditMode)
            {
                IconBox.SelectedIndex = 0;
                ColorBox.SelectedIndex = 0;
            }

            ValidateAllFields();
        }

        private void LoadData()
        {
            using var db = new AppDbContext();

            var category = db.Categories
                .AsNoTracking()
                .FirstOrDefault(c => c.Id == _categoryId);

            if (category == null)
                return;

            NameBox.Text = category.Name;

            IconBox.SelectedItem = CategoryResources.Icons
                .FirstOrDefault(i => i.Glyph == category.IconGlyph);

            ColorBox.SelectedItem = CategoryResources.Colors
                .FirstOrDefault(c => c.Hex == category.ColorHex);
        }

        private void NameBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            _isNameTouched = true;

            ValidateAllFields();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ValidateAllFields();
        }

        private void ValidateAllFields()
        {
            if (SaveButton == null)
                return;

            bool isNameValid = !string.IsNullOrWhiteSpace(NameBox.Text);

            SaveButton.IsEnabled =
                isNameValid &&
                IconBox.SelectedItem != null &&
                ColorBox.SelectedItem != null;

            NameBox.BorderBrush =
                (_isNameTouched && !isNameValid)
                ? Brushes.IndianRed
                : null;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();

            using var db = new AppDbContext();

            bool exists = db.Categories.Any(c =>
                c.UserId == AppSession.CurrentUser.Id &&
                c.Name.ToLower() == name.ToLower() &&
                c.Id != _categoryId);

            if (exists)
            {
                MessageBox.Show(
                    "Категория с таким названием уже существует.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var selectedIcon = (CategoryIconOption)IconBox.SelectedItem;
            var selectedColor = (CategoryColorOption)ColorBox.SelectedItem;

            if (_isEditMode)
            {
                var dbCategory = db.Categories
                    .FirstOrDefault(c => c.Id == _categoryId);

                if (dbCategory != null)
                {
                    dbCategory.Name = name;
                    dbCategory.IconGlyph = selectedIcon.Glyph;
                    dbCategory.ColorHex = selectedColor.Hex;
                }
            }
            else
            {
                db.Categories.Add(new Category
                {
                    UserId = AppSession.CurrentUser.Id,
                    Name = name,
                    IconGlyph = selectedIcon.Glyph,
                    ColorHex = selectedColor.Hex,
                    IsActive = true
                });
            }

            db.SaveChanges();

            DialogResult = true;

            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            NameBox.Focus();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.FocusedElement is not UIElement focused)
                return;

            if (e.Key == Key.Down || e.Key == Key.Enter)
            {
                if (focused == SaveButton && e.Key == Key.Enter)
                {
                    Save_Click(sender, e);

                    e.Handled = true;

                    return;
                }

                var request =
                    new TraversalRequest(FocusNavigationDirection.Next);

                if (focused.MoveFocus(request))
                {
                    e.Handled = true;
                }
            }
            else if (e.Key == Key.Up)
            {
                var request =
                    new TraversalRequest(FocusNavigationDirection.Previous);

                if (focused.MoveFocus(request))
                {
                    e.Handled = true;
                }
            }
        }
    }
}