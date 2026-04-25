using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using vDICOM.Core.Models;
using vDICOM.Core.Services;
using vDICOM.UI.Models;

namespace vDICOM.UI.ViewModels;

public partial class EchoViewModel : ObservableObject
{
    private readonly ICEchoService _echoService;
    private DispatcherQueue? _dispatcherQueue;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendEchoCommand))]
    public partial string Host { get; set; }

    [ObservableProperty]
    public partial double Port { get; set; }

    [ObservableProperty]
    public partial string CalledAeTitle { get; set; }

    [ObservableProperty]
    public partial string CallingAeTitle { get; set; }

    [ObservableProperty]
    public partial int TimeoutSeconds { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SendEchoCommand))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string StatusText { get; set; }

    [ObservableProperty]
    public partial bool LastResultSuccess { get; set; }

    public ObservableCollection<ActivityLogEntry> Log { get; } = [];

    public EchoViewModel(ICEchoService echoService)
    {
        _echoService = echoService;
        Host = "localhost";
        Port = 11112;
        CalledAeTitle = "PACS";
        CallingAeTitle = "VDICOM-SCU";
        TimeoutSeconds = 30;
        StatusText = "Ready";
    }

    public void Initialize(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
    }

    [RelayCommand(CanExecute = nameof(CanSendEcho))]
    private async Task SendEchoAsync(CancellationToken cancellationToken)
    {
        IsBusy = true;
        StatusText = $"Sending C-ECHO to {CalledAeTitle}@{Host}:{(int)Port}…";

        var target = new DicomTarget
        {
            Host = Host,
            Port = (int)Port,
            CalledAeTitle = CalledAeTitle.ToUpperInvariant().Trim(),
            CallingAeTitle = CallingAeTitle.ToUpperInvariant().Trim(),
            TimeoutSeconds = TimeoutSeconds
        };

        var result = await _echoService.EchoAsync(target, cancellationToken);

        var entry = new ActivityLogEntry(
            Timestamp: DateTime.Now,
            IsSuccess: result.IsSuccess,
            Operation: "C-ECHO",
            Target: $"{target.CalledAeTitle}@{target.Host}:{target.Port}",
            Message: result.Message,
            ElapsedMs: result.Elapsed.TotalMilliseconds);

        _dispatcherQueue?.TryEnqueue(() =>
        {
            Log.Insert(0, entry);
            LastResultSuccess = result.IsSuccess;
            StatusText = result.IsSuccess
                ? $"C-ECHO OK — {result.Elapsed.TotalMilliseconds:F0}ms"
                : $"C-ECHO failed: {result.Message}";
            IsBusy = false;
        });
    }

    private bool CanSendEcho() => !IsBusy && !string.IsNullOrWhiteSpace(Host);

    [RelayCommand]
    private void ClearLog() => Log.Clear();
}
