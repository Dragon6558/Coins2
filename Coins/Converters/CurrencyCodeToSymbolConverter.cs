using Coins.Helpers;
using System.Globalization;
using System.Windows.Data;
namespace Coins.Converters
{
    public class CurrencyCodeToSymbolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is string code ? CurrencyInfo.GetSymbol(code) : "₽";
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

}

