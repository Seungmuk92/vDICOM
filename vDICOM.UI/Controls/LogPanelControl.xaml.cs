using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog.Events;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI.Controls;

public sealed partial class LogPanelControl : UserControl
{
    public LogViewModel ViewModel { get; private set; } = null!;

    public LogPanelControl()
    {
        InitializeComponent();
    }

    public void SetViewModel(LogViewModel vm)
    {
        ViewModel = vm;
        Bindings.Update();
    }

    private void PauseBtn_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.IsPaused = PauseBtn.IsChecked == true;
    }

    private void ClearLog_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ClearLogCommand.Execute(null);
    }

    private void MinLevelCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (MinLevelCombo.SelectedItem is ComboBoxItem item && ViewModel is not null)
        {
            ViewModel.MinLevel = (int.Parse(item.Tag?.ToString() ?? "1")) switch
            {
                1 => LogEventLevel.Debug,
                2 => LogEventLevel.Information,
                3 => LogEventLevel.Warning,
                4 => LogEventLevel.Error,
                _ => LogEventLevel.Debug
            };
        }
    }
}
