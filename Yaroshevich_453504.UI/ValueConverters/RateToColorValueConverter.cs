using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Yaroshevich_453504.UI.ValueConverters
{
    internal class RateToColorValueConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double rate)
            {
                if (rate < 7)
                {
                    return Colors.LightPink;
                }
                return Colors.DarkGreen;
            }
            
            return Colors.Transparent;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
