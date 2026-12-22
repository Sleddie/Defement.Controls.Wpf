using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Defement.Controls.Wpf.DialogControl
{
    public class BoolToGridLengthConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (!(value is bool boolValue))
                throw new ArgumentException("The value must be bool.");

            return new GridLength(boolValue ? 1 : 0, GridUnitType.Star);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            value is GridLength gridLength && gridLength.Value > 0;
    }
}
