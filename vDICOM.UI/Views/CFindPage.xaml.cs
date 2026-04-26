using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI.Views;

public sealed partial class CFindPage : Page
{
    public CFindViewModel ViewModel { get; }

    public CFindPage()
    {
        ViewModel = App.Services.GetRequiredService<CFindViewModel>();
        InitializeComponent();
        ViewModel.Initialize(DispatcherQueue);
    }
}
