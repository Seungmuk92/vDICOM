using vDICOM.Core.Models.Scp;

namespace vDICOM.UI.Models;

public sealed record ScpActivityEntry(
    DateTime Timestamp,
    string EventType,
    string CallingAe,
    string? Detail,
    bool IsSuccess)
{
    public string TimeDisplay => Timestamp.ToString("HH:mm:ss");
    public string StatusGlyph => IsSuccess ? "" : "";

    public static ScpActivityEntry FromEvent(ScpEvent ev) => ev switch
    {
        AssociationAcceptedEvent a => new(a.Timestamp, "Association",
            a.CallingAe, $"{a.RemoteHost}:{a.RemotePort}", true),

        CEchoReceivedEvent c => new(c.Timestamp, "C-ECHO",
            c.CallingAe, "Success", true),

        AssociationReleasedEvent r => new(r.Timestamp, "Released",
            r.CallingAe, null, true),

        AssociationAbortedEvent ab => new(ab.Timestamp, "Aborted",
            string.Empty, ab.Reason, false),

        _ => new(ev.Timestamp, "Unknown", string.Empty, null, false)
    };
}
