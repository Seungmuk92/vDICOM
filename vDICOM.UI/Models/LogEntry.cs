using Serilog.Events;

namespace vDICOM.UI.Models;

public sealed record LogEntry(
    DateTime Timestamp,
    LogEventLevel Level,
    string Message,
    string? SourceContext,
    string? ExceptionMessage)
{
    public string TimeDisplay => Timestamp.ToString("HH:mm:ss.fff");

    public string LevelShort => Level switch
    {
        LogEventLevel.Verbose     => "VRB",
        LogEventLevel.Debug       => "DBG",
        LogEventLevel.Information => "INF",
        LogEventLevel.Warning     => "WRN",
        LogEventLevel.Error       => "ERR",
        LogEventLevel.Fatal       => "FTL",
        _                         => "???"
    };

    public bool IsWarningOrAbove => Level >= LogEventLevel.Warning;
    public bool HasException => ExceptionMessage is not null;

    public static LogEntry FromLogEvent(Serilog.Events.LogEvent e)
    {
        var ctx = e.Properties.TryGetValue("SourceContext", out var v)
            ? v.ToString().Trim('"').Split('.').Last()
            : null;

        return new LogEntry(
            Timestamp: e.Timestamp.LocalDateTime,
            Level: e.Level,
            Message: e.RenderMessage(),
            SourceContext: ctx,
            ExceptionMessage: e.Exception?.Message);
    }
}
