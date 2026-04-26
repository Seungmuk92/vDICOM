using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using vDICOM.UI.ViewModels;
using vDICOM.UI.Views;
using Windows.Graphics;

namespace vDICOM.UI;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        Title = "vDICOM DIMSE Tester";
        SetInitialSize();

        var logVM = App.Services.GetRequiredService<LogViewModel>();
        logVM.Initialize(DispatcherQueue);
        LogPanel.SetViewModel(logVM);

        NavView.SelectedItem = NavView.MenuItems[0];
        ContentFrame.Navigate(typeof(EchoPage));
    }

    private void SetInitialSize()
    {
        if (AppWindow is not null)
        {
            AppWindow.Resize(new SizeInt32(1100, 800));
            AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
        }
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;

        var pageType = (item.Tag as string) switch
        {
            "EchoPage"    => typeof(EchoPage),
            "CEchoScpPage" => typeof(CEchoScpPage),
            "CFindPage"   => typeof(CFindPage),
            _ => null
        };

        if (pageType is not null)
            ContentFrame.Navigate(pageType);
    }

    private void LogToggle_Click(object sender, RoutedEventArgs e)
    {
        var show = LogToggle.IsChecked == true;
        LogPanelBorder.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        LogPanelRow.Height = show ? new GridLength(200) : new GridLength(0);
    }
}
