using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace vDICOM.UI.Converters;

public sealed class BoolToStatusBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        var success = value is bool b && b;
        var key = success ? "SystemFillColorSuccessBrush" : "SystemFillColorCriticalBrush";
        return Application.Current.Resources.TryGetValue(key, out var brush)
            ? (SolidColorBrush)brush
            : new SolidColorBrush(success
                ? Windows.UI.Color.FromArgb(255, 15, 180, 86)
                : Windows.UI.Color.FromArgb(255, 196, 43, 28));
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}
