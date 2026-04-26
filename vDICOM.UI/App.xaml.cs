using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Serilog;
using vDICOM.Core.Logging;
using vDICOM.Core.Services;
using vDICOM.UI.ViewModels;

namespace vDICOM.UI;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;
    public static Window? MainWindow { get; private set; }

    public App()
    {
        var observableSink = new ObservableSink();
        ConfigureSerilog(observableSink);

        Services = new ServiceCollection()
            .AddLogging(b => b.AddSerilog(dispose: true))
            .AddSingleton(observableSink)
            .AddSingleton<ICEchoService, CEchoService>()
            .AddSingleton<ICEchoScpService, CEchoScpService>()
            .AddSingleton<ICFindService, CFindService>()
            .AddTransient<EchoViewModel>()
            .AddTransient<CEchoScpViewModel>()
            .AddTransient<CFindViewModel>()
            .AddSingleton<LogViewModel>()
            .BuildServiceProvider();

        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        MainWindow = new MainWindow();
        MainWindow.Activate();
    }

    private static void ConfigureSerilog(ObservableSink observableSink)
    {
        var logDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "vDICOM", "logs");
        Directory.CreateDirectory(logDir);

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .Enrich.FromLogContext()
            .WriteTo.Sink(observableSink)
            .WriteTo.File(
                path: Path.Combine(logDir, "vdicom-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 14,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {SourceContext}: {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
    }
}
