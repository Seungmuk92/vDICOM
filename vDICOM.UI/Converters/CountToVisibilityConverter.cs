using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace vDICOM.UI.Converters;

/// <summary>Shows placeholder text when count is zero, hides it otherwise.</summary>
public sealed class CountToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is int count && count == 0 ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}
