namespace Smart.Avalonia.Data;

using System.Globalization;
using System.Runtime.CompilerServices;

using global::Avalonia;
using global::Avalonia.Data.Converters;

public sealed class AnyConverter : IMultiValueConverter
{
    private static readonly object BoxedTrue = true;
    private static readonly object BoxedFalse = false;

    public bool Invert { get; set; }

    public object Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        if (values.Contains(AvaloniaProperty.UnsetValue))
        {
            return AvaloniaProperty.UnsetValue;
        }

        var count = values.Count;
        for (var i = 0; i < count; i++)
        {
            if (ConvertToBoolean(values[i], culture))
            {
                return Invert ? BoxedFalse : BoxedTrue;
            }
        }

        return Invert ? BoxedTrue : BoxedFalse;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool ConvertToBoolean(object? value, CultureInfo culture) =>
        value is bool boolValue ? boolValue : (value is not null) && System.Convert.ToBoolean(value, culture);
}
