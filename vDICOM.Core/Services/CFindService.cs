using System.Diagnostics;
using FellowOakDicom.Network;
using FellowOakDicom.Network.Client;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;

namespace vDICOM.Core.Services;

/// <summary>fo-dicom implementation of C-FIND SCU.</summary>
public sealed class CFindService(ILogger<CFindService> logger) : ICFindService
{
    public async Task<CFindResult> FindAsync(
        DicomTarget target,
        CFindQuery query,
        CancellationToken cancellationToken = default)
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

            var level = query.Level.ToUpperInvariant() switch
            {
                "PATIENT" => DicomQueryRetrieveLevel.Patient,
                "SERIES"  => DicomQueryRetrieveLevel.Series,
                "IMAGE"   => DicomQueryRetrieveLevel.Image,
                _         => DicomQueryRetrieveLevel.Study
            };

            var items = new List<CFindResultItem>();
            DicomStatus? finalStatus = null;

            var request = new DicomCFindRequest(level);

            // Merge query/return-key attributes into the pre-initialised request dataset.
            foreach (var element in query.ToDataset())
                request.Dataset.AddOrUpdate(element);

            request.OnResponseReceived = (_, response) =>
            {
                if (response.HasDataset)
                    items.Add(CFindResultItem.FromDataset(response.Dataset));
                finalStatus = response.Status;
            };

            await client.AddRequestAsync(request);
            await client.SendAsync(cancellationToken);

            sw.Stop();
            var status = finalStatus ?? DicomStatus.ProcessingFailure;

            if (status.State == DicomState.Success)
            {
                logger.LogInformation(
                    "C-FIND {Level} {CalledAE}@{Host}:{Port} — {Count} result(s) ({Elapsed}ms)",
                    query.Level, target.CalledAeTitle, target.Host, target.Port,
                    items.Count, sw.ElapsedMilliseconds);
                return CFindResult.Success(items, status, sw.Elapsed);
            }

            logger.LogWarning(
                "C-FIND {Level} {CalledAE}@{Host}:{Port} failed: {Status}",
                query.Level, target.CalledAeTitle, target.Host, target.Port, status.Description);
            return CFindResult.Failure(status, sw.Elapsed);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            sw.Stop();
            logger.LogError(ex, "C-FIND {Level} {CalledAE}@{Host}:{Port} exception",
                query.Level, target.CalledAeTitle, target.Host, target.Port);
            return CFindResult.Error(ex.Message, sw.Elapsed, ex);
        }
    }
}
