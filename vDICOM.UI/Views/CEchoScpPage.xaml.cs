using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI.Views;

public sealed partial class CEchoScpPage : Page
{
    public CEchoScpViewModel ViewModel { get; }

    public CEchoScpPage()
    {
        ViewModel = App.Services.GetRequiredService<CEchoScpViewModel>();
        InitializeComponent();
        ViewModel.Initialize(DispatcherQueue);
    }
}
