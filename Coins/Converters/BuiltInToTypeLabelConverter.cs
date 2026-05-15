using System;
using System.Globalization;
using System.Windows.Data;

namespace Coins.Converters
{
    public class BuiltInToTypeLabelConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool isBuiltIn && isBuiltIn) ? "По умолчанию" : "Пользовательская";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => Binding.DoNothing;
    }
}