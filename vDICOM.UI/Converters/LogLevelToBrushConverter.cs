using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Serilog.Events;
using Windows.UI;

namespace vDICOM.UI.Converters;

public sealed class LogLevelToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is not LogEventLevel level)
            return new SolidColorBrush(Colors.White);

        return new SolidColorBrush(level switch
        {
            LogEventLevel.Verbose     => Color.FromArgb(255, 130, 130, 130),
            LogEventLevel.Debug       => Color.FromArgb(255, 150, 150, 180),
            LogEventLevel.Information => Color.FromArgb(255, 220, 220, 220),
            LogEventLevel.Warning     => Color.FromArgb(255, 220, 180, 60),
            LogEventLevel.Error       => Color.FromArgb(255, 220, 80, 80),
            LogEventLevel.Fatal       => Color.FromArgb(255, 180, 40, 40),
            _                         => Colors.White
        });
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotImplementedException();
}
