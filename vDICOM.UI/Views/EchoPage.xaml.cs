using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI.Views;

public sealed partial class EchoPage : Page
{
    public EchoViewModel ViewModel { get; }

    public EchoPage()
    {
        ViewModel = App.Services.GetRequiredService<EchoViewModel>();
        InitializeComponent();
        ViewModel.Initialize(DispatcherQueue);
    }
}
