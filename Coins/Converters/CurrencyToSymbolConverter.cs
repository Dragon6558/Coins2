using Coins.Helpers;
using System.Globalization;
using System.Windows.Data;

namespace Coins.Converters
{
    public class CurrencyToSymbolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return CurrencyInfo.GetSymbol(value?.ToString());
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => Binding.DoNothing;
    }
}