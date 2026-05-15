using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using Coins.Models;

namespace Coins.Converters
{
    public class WalletTypeToSymbolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value switch
            {
                WalletType.Наличные => "\uE191",
                WalletType.Карта => "\uE8C7",
                WalletType.Сберегательный => "\uEA18",
                WalletType.Долг => "\uE716",
                WalletType.Инвестиции => "\uEAFC",
                WalletType.Крипта => "\uE774",
                _ => "\uEAFC"
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }

    public class WalletTypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isBackground = parameter?.ToString() == "Background";

            return value switch
            {
                WalletType.Наличные => GetBrush(isBackground, "#E8F5E9", "#2E7D32"),
                WalletType.Карта => GetBrush(isBackground, "#E3F2FD", "#1565C0"),
                WalletType.Сберегательный => GetBrush(isBackground, "#F3E5F5", "#6A1B9A"),
                WalletType.Долг => GetBrush(isBackground, "#FFEBEE", "#C62828"),
                WalletType.Инвестиции => GetBrush(isBackground, "#E0F2F1", "#00695C"),
                WalletType.Крипта => GetBrush(isBackground, "#FFF8E1", "#FF8F00"),
                _ => GetBrush(isBackground, "#F3F3F3", "#333333")
            };
        }

        private SolidColorBrush GetBrush(bool isBackground, string bgHex, string fgHex)
        {
            var hex = isBackground ? bgHex : fgHex;
            return (SolidColorBrush)new BrushConverter().ConvertFromString(hex);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }

}