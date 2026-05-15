using System;
using System.Globalization;
using System.Windows.Data;
using Wpf.Ui.Controls;

namespace Coins.Converters
{
    public class BoolToAppearanceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool flag = value is bool b && b;

            if (parameter is string p && Enum.TryParse<ControlAppearance>(p, out var parsed))
            {
                return flag ? parsed : ControlAppearance.Secondary;
            }

            return flag ? ControlAppearance.Primary : ControlAppearance.Secondary;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ControlAppearance appearance)
            {
                return appearance == ControlAppearance.Primary;
            }

            return false;
        }
    }
}