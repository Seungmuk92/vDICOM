using System.Reactive.Subjects;
using System.Text;
using FellowOakDicom.Network;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models.Scp;

namespace vDICOM.Core.Services;

/// <summary>
/// Internal event relay shared across all per-connection handler instances.
/// A Subject is used because handlers are instantiated by fo-dicom per connection
/// and cannot receive injected callbacks directly.
/// </summary>
internal static class CEchoScpRelay
{
    private static readonly Subject<ScpEvent> _subject = new();

    public static IObservable<ScpEvent> Events => _subject;

    internal static void Emit(ScpEvent ev) => _subject.OnNext(ev);
}

/// <summary>
/// Per-connection C-ECHO SCP handler. Extends fo-dicom's built-in
/// DicomCEchoProvider so all presentation-context negotiation is handled,
/// then adds event emission and structured logging on top.
/// </summary>
internal class CEchoScpHandler : DicomCEchoProvider
{
    private readonly ILogger _log;

    public CEchoScpHandler(
        INetworkStream stream,
        Encoding fallbackEncoding,
        ILogger log,
        DicomServiceDependencies dependencies)
        : base(stream, fallbackEncoding, log, dependencies)
    {
        _log = log;
    }

    public override Task OnReceiveAssociationRequestAsync(DicomAssociation association)
    {
        _log.LogInformation(
            "Association request from {CallingAE} at {RemoteHost}:{RemotePort} → {CalledAE}",
            association.CallingAE, association.RemoteHost, association.RemotePort, association.CalledAE);

        CEchoScpRelay.Emit(new AssociationAcceptedEvent(
            DateTime.Now, association.CallingAE, association.RemoteHost, association.RemotePort));

        return base.OnReceiveAssociationRequestAsync(association);
    }

    public override Task OnReceiveAssociationReleaseRequestAsync()
    {
        _log.LogInformation("Association released from {CallingAE}", Association.CallingAE);
        CEchoScpRelay.Emit(new AssociationReleasedEvent(DateTime.Now, Association.CallingAE));
        return base.OnReceiveAssociationReleaseRequestAsync();
    }

    public override void OnReceiveAbort(DicomAbortSource source, DicomAbortReason reason)
    {
        _log.LogWarning("Association aborted — source: {Source}, reason: {Reason}", source, reason);
        CEchoScpRelay.Emit(new AssociationAbortedEvent(DateTime.Now, $"{source}/{reason}"));
        base.OnReceiveAbort(source, reason);
    }

    public override Task<DicomCEchoResponse> OnCEchoRequestAsync(DicomCEchoRequest request)
    {
        _log.LogInformation("C-ECHO request from {CallingAE}", Association.CallingAE);
        CEchoScpRelay.Emit(new CEchoReceivedEvent(DateTime.Now, Association.CallingAE));
        return base.OnCEchoRequestAsync(request);
    }
}
