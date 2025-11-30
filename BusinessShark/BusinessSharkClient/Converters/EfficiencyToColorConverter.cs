using System.Globalization;

namespace BusinessSharkClient.Converters
{
    public class EfficiencyToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is double data)
            {
                if (data > 99)
                    return Colors.Green;
                if (data < 80)
                    return Colors.Red;

                return Colors.Black;
            }

            return Colors.Black;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
