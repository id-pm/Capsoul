using System;
using System.Globalization;
using System.Windows.Data;

namespace Capsoul
{
    public class EnumEqualsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var parameterString = parameter?.ToString();
            var valueString = value?.ToString();

            return valueString != null && valueString.Equals(parameterString, StringComparison.InvariantCultureIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isChecked && isChecked && parameter is string parameterString)
            {
                try
                {
                    return Enum.Parse(targetType, parameterString);
                }
                catch
                {
                    return Binding.DoNothing;
                }
            }

            return Binding.DoNothing;
        }
    }
    public enum AdditionKeysMethod
    {
        Skip,
        Alt,
        Replace
    }
}
