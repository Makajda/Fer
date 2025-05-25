using System.Globalization;

namespace Harp.Common;
//SKColorToColorConverter herp=here
internal class SKColorToColorConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is SKColor color)
            return color.ToMauiColor();

        return Colors.Transparent;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}

