using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using Serilog.Events;
using vDICOM.Core.Logging;
using vDICOM.UI.Models;

namespace vDICOM.UI.ViewModels;

public partial class LogViewModel : ObservableObject, IDisposable
{
    private const int MaxEntries = 500;

    private readonly ObservableSink _sink;
    private IDisposable? _subscription;
    private DispatcherQueue? _dispatcherQueue;

    [ObservableProperty]
    public partial bool IsPaused { get; set; }

    [ObservableProperty]
    public partial bool IsVisible { get; set; } = true;

    [ObservableProperty]
    public partial LogEventLevel MinLevel { get; set; } = LogEventLevel.Debug;

    public ObservableCollection<LogEntry> Entries { get; } = [];

    public LogViewModel(ObservableSink sink)
    {
        _sink = sink;
    }

    public void Initialize(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
        _subscription = _sink.Subscribe(OnLogEvent);
    }

    private void OnLogEvent(LogEvent logEvent)
    {
        if (IsPaused || logEvent.Level < MinLevel) return;

        var entry = LogEntry.FromLogEvent(logEvent);
        _dispatcherQueue?.TryEnqueue(() =>
        {
            Entries.Insert(0, entry);
            while (Entries.Count > MaxEntries)
                Entries.RemoveAt(Entries.Count - 1);
        });
    }

    [RelayCommand]
    private void ClearLog() => Entries.Clear();

    [RelayCommand]
    private void TogglePause() => IsPaused = !IsPaused;

    public void Dispose() => _subscription?.Dispose();
}
