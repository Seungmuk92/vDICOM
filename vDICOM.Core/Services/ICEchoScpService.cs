using vDICOM.Core.Models;
using vDICOM.Core.Models.Scp;

namespace vDICOM.Core.Services;

/// <summary>Runs a C-ECHO SCP listener on a configured port.</summary>
public interface ICEchoScpService
{
    /// <summary>True while the server is accepting connections.</summary>
    bool IsRunning { get; }

    /// <summary>Stream of association and DIMSE events from active connections.</summary>
    IObservable<ScpEvent> Events { get; }

    /// <summary>Starts the listener. Throws if the port is already in use.</summary>
    Task StartAsync(ScpOptions options, CancellationToken cancellationToken = default);

    /// <summary>Stops the listener and closes all active connections.</summary>
    void Stop();
}
