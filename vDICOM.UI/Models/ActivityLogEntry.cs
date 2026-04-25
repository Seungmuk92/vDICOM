namespace vDICOM.UI.Models;

public sealed record ActivityLogEntry(
    DateTime Timestamp,
    bool IsSuccess,
    string Operation,
    string Target,
    string Message,
    double ElapsedMs)
{
    public string TimeDisplay => Timestamp.ToString("HH:mm:ss");
    public string StatusGlyph => IsSuccess ? "" : "";  // Checkmark / ErrorBadge
    public string ElapsedDisplay => $"{ElapsedMs:F0}ms";
}
