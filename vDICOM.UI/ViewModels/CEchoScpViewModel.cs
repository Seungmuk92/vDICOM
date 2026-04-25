using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using vDICOM.Core.Models;
using vDICOM.Core.Services;
using vDICOM.UI.Models;

namespace vDICOM.UI.ViewModels;

public partial class CEchoScpViewModel : ObservableObject, IDisposable
{
    private readonly ICEchoScpService _scpService;
    private IDisposable? _subscription;
    private DispatcherQueue? _dispatcherQueue;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    public partial string AeTitle { get; set; }

    [ObservableProperty]
    public partial double Port { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(StartCommand))]
    [NotifyCanExecuteChangedFor(nameof(StopCommand))]
    public partial bool IsRunning { get; set; }

    [ObservableProperty]
    public partial string StatusText { get; set; }

    [ObservableProperty]
    public partial bool HasError { get; set; }

    public ObservableCollection<ScpActivityEntry> ActivityLog { get; } = [];

    public CEchoScpViewModel(ICEchoScpService scpService)
    {
        _scpService = scpService;
        AeTitle = "VDICOM-SCP";
        Port = 11112;
        StatusText = "Stopped";
    }

    public void Initialize(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
        _subscription = _scpService.Events.Subscribe(OnScpEvent);
    }

    [RelayCommand(CanExecute = nameof(CanStart))]
    private async Task StartAsync(CancellationToken cancellationToken)
    {
        HasError = false;
        try
        {
            var options = new ScpOptions
            {
                AeTitle = AeTitle.ToUpperInvariant().Trim(),
                Port = (int)Port
            };
            await _scpService.StartAsync(options, cancellationToken);

            IsRunning = true;
            StatusText = $"Listening on :{(int)Port}  ·  AE: {options.AeTitle}";
        }
        catch (Exception ex)
        {
            HasError = true;
            StatusText = $"Failed to start: {ex.Message}";
        }
    }

    private bool CanStart() => !IsRunning && !string.IsNullOrWhiteSpace(AeTitle);

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void Stop()
    {
        _scpService.Stop();
        IsRunning = false;
        StatusText = "Stopped";
    }

    private bool CanStop() => IsRunning;

    [RelayCommand]
    private void ClearActivity() => ActivityLog.Clear();

    private void OnScpEvent(Core.Models.Scp.ScpEvent ev)
    {
        var entry = ScpActivityEntry.FromEvent(ev);
        _dispatcherQueue?.TryEnqueue(() => ActivityLog.Insert(0, entry));
    }

    public void Dispose()
    {
        _subscription?.Dispose();
        _scpService.Stop();
    }
}
