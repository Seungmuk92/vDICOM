using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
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

        NavView.SelectedItem = NavView.MenuItems[0];
        ContentFrame.Navigate(typeof(EchoPage));
    }

    private void SetInitialSize()
    {
        if (AppWindow is not null)
        {
            AppWindow.Resize(new SizeInt32(1100, 720));
            AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
        }
    }

    private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        if (args.SelectedItem is not NavigationViewItem item) return;

        var pageType = (item.Tag as string) switch
        {
            "EchoPage" => typeof(EchoPage),
            _ => null
        };

        if (pageType is not null)
            ContentFrame.Navigate(pageType);
    }
}
