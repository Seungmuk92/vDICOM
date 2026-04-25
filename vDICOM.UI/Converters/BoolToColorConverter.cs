using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Windows.UI;

namespace vDICOM.UI.Converters;

/// <summary>
/// Converts bool to a Color. ConverterParameter is "TrueColor,FalseColor" as hex strings (#RRGGBB).
/// </summary>
public sealed class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        bool flag = value is true;
        var parts = (parameter as string)?.Split(',');
        var hex = flag ? parts?[0] : parts?[1];
        return ParseHex(hex);
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language)
        => throw new NotSupportedException();

    private static Color ParseHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return Colors.Gray;
        hex = hex.TrimStart('#');
        if (hex.Length == 6 &&
            byte.TryParse(hex[0..2], System.Globalization.NumberStyles.HexNumber, null, out var r) &&
            byte.TryParse(hex[2..4], System.Globalization.NumberStyles.HexNumber, null, out var g) &&
            byte.TryParse(hex[4..6], System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return Color.FromArgb(255, r, g, b);
        }
        return Colors.Gray;
    }
}
