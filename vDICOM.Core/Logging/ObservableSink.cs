using System.Reactive.Subjects;
using Serilog.Core;
using Serilog.Events;

namespace vDICOM.Core.Logging;

/// <summary>
/// Serilog sink that also exposes a hot observable stream of log events.
/// Subscribe from the UI layer to stream log output into a live panel.
/// </summary>
public sealed class ObservableSink : ILogEventSink, IObservable<LogEvent>, IDisposable
{
    private readonly Subject<LogEvent> _subject = new();

    public void Emit(LogEvent logEvent) => _subject.OnNext(logEvent);

    public IDisposable Subscribe(IObserver<LogEvent> observer) =>
        _subject.Subscribe(observer);

    public void Dispose() => _subject.Dispose();
}
