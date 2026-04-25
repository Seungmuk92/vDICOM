using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using vDICOM.Core.Services;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;
    public static Window? MainWindow { get; private set; }

    public App()
    {
        Services = new ServiceCollection()
            .AddLogging(b => b.AddDebug().SetMinimumLevel(LogLevel.Debug))
            .AddSingleton<ICEchoService, CEchoService>()
            .AddTransient<EchoViewModel>()
            .BuildServiceProvider();

        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        MainWindow.Activate();
    }
}
