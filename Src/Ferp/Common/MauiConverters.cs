using System.Globalization;

namespace Ferp.Common;
//YearConverter
internal class YearConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is float year)
            return 2019 + MathF.Round((year - 270) * 2150f * 6f / 360f);

        return null;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}
//MonthNameConverter
internal class MonthNameConverter : IValueConverter {
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
        if (value is float month)
            return CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(month < 1 ? 12 : (int)MathF.Round(month, 0));

        return null;
    }
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}

