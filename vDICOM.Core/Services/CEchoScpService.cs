using FellowOakDicom.Network;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;
using vDICOM.Core.Models.Scp;

namespace vDICOM.Core.Services;

/// <summary>fo-dicom implementation of C-ECHO SCP.</summary>
public sealed class CEchoScpService(ILogger<CEchoScpService> logger) : ICEchoScpService, IDisposable
{
    private IDicomServer? _server;

    public bool IsRunning => _server is { IsListening: true };

    public IObservable<ScpEvent> Events => CEchoScpRelay.Events;

    public Task StartAsync(ScpOptions options, CancellationToken cancellationToken = default)
    {
        if (IsRunning)
            throw new InvalidOperationException("SCP is already running. Call Stop() first.");

        logger.LogInformation("Starting C-ECHO SCP on port {Port} (AE: {AeTitle})",
            options.Port, options.AeTitle ?? "<any>");

        _server = DicomServerFactory.Create<CEchoScpHandler>(options.Port);

        if (!_server.IsListening)
        {
            _server.Dispose();
            _server = null;
            throw new InvalidOperationException($"Server failed to bind to port {options.Port}.");
        }

        logger.LogInformation("C-ECHO SCP listening on port {Port}", options.Port);
        return Task.CompletedTask;
    }

    public void Stop()
    {
        if (_server is null) return;
        _server.Dispose();
        _server = null;
        logger.LogInformation("C-ECHO SCP stopped");
    }

    public void Dispose() => Stop();
}
