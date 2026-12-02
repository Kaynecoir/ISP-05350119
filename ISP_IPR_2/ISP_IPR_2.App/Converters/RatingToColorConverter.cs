using System.Globalization;

namespace ISP_IPR_2.App.Converters;

public class RatingToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is double rating)
        {
            if (rating < 2.5) return Colors.Red;
            if (rating < 4.0) return Colors.Orange;
        }
        return Colors.Transparent;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotImplementedException();
}