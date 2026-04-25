using System.Diagnostics;
using FellowOakDicom.Network;
using FellowOakDicom.Network.Client;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;

namespace vDICOM.Core.Services;

/// <summary>fo-dicom implementation of C-ECHO SCU.</summary>
public sealed class CEchoService(ILogger<CEchoService> logger) : ICEchoService
{
    public async Task<DimseResult> EchoAsync(DicomTarget target, CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var client = DicomClientFactory.Create(
                target.Host,
                target.Port,
                useTls: false,
                callingAe: target.CallingAeTitle,
                calledAe: target.CalledAeTitle);

            client.ClientOptions.AssociationRequestTimeoutInMs = target.TimeoutSeconds * 1000;

            DicomStatus? receivedStatus = null;
            var request = new DicomCEchoRequest
            {
                OnResponseReceived = (_, response) => receivedStatus = response.Status
            };

            await client.AddRequestAsync(request);
            await client.SendAsync(cancellationToken);

            sw.Stop();
            var status = receivedStatus ?? DicomStatus.ProcessingFailure;

            if (status.State == DicomState.Success)
            {
                logger.LogInformation("C-ECHO {CalledAE}@{Host}:{Port} OK ({Elapsed}ms)",
                    target.CalledAeTitle, target.Host, target.Port, sw.ElapsedMilliseconds);
                return DimseResult.Success(status, sw.Elapsed);
            }

            logger.LogWarning("C-ECHO {CalledAE}@{Host}:{Port} failed: {Status}",
                target.CalledAeTitle, target.Host, target.Port, status.Description);
            return DimseResult.Failure(status, sw.Elapsed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            sw.Stop();
            logger.LogError(ex, "C-ECHO {CalledAE}@{Host}:{Port} exception",
                target.CalledAeTitle, target.Host, target.Port);
            return DimseResult.Error(ex.Message, sw.Elapsed, ex);
        }
    }
}
