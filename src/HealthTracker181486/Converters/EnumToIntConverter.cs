using System.Globalization;

namespace HealthTracker181486.Converters
{
    /// <summary>Turns an enum value into its number, e.g. TrendRange.Month → 1, for Grid.Column.</summary>
    public class EnumToIntConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            value is Enum e ? System.Convert.ToInt32(e) : 0;

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
            throw new NotSupportedException();
    }
}