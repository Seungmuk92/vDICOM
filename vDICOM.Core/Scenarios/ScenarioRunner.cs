using System.Diagnostics;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

namespace vDICOM.Core.Scenarios;

/// <summary>Executes a <see cref="ScenarioDefinition"/> step by step, collecting results.</summary>
public sealed class ScenarioRunner(
    ICEchoService echoService,
    ICFindService findService,
    ILogger<ScenarioRunner> logger)
{
    public async Task<ScenarioReport> RunAsync(
        ScenarioDefinition scenario,
        DicomTarget defaultTarget,
        CancellationToken cancellationToken = default)
    {
        var sw = Stopwatch.StartNew();
        var results = new List<StepResult>();

        logger.LogInformation("Starting scenario: {Name}", scenario.Name);

        for (int i = 0; i < scenario.Steps.Count; i++)
        {
            var step = scenario.Steps[i];
            cancellationToken.ThrowIfCancellationRequested();

            var dimseResult = await ExecuteStepAsync(step, defaultTarget, cancellationToken);
            results.Add(new StepResult { StepIndex = i, StepType = step.Type, DimseResult = dimseResult });

            if (!dimseResult.IsSuccess && scenario.AbortOnFailure)
            {
                logger.LogWarning("Scenario aborted at step {Index} ({Type}): {Message}", i, step.Type, dimseResult.Message);
                break;
            }
        }

        sw.Stop();
        var report = new ScenarioReport
        {
            ScenarioName = scenario.Name,
            StepResults = results,
            TotalElapsed = sw.Elapsed
        };

        logger.LogInformation("Scenario {Name} complete: {Pass}/{Total} passed", scenario.Name, report.PassCount, results.Count);
        return report;
    }

    private Task<DimseResult> ExecuteStepAsync(ScenarioStep step, DicomTarget target, CancellationToken ct) =>
        step.Type.ToUpperInvariant() switch
        {
            "C-ECHO" => echoService.EchoAsync(target, ct),
            "C-FIND" => ExecuteCFindStepAsync(step, target, ct),
            _ => Task.FromResult(DimseResult.Error($"Unknown step type: {step.Type}", TimeSpan.Zero))
        };

    private async Task<DimseResult> ExecuteCFindStepAsync(ScenarioStep step, DicomTarget target, CancellationToken ct)
    {
        var query = new CFindQuery
        {
            Level = step.Level,
            PatientId = step.Query?.GetValueOrDefault("PatientID") ?? "",
            PatientName = step.Query?.GetValueOrDefault("PatientName") ?? "",
            StudyDate = step.Query?.GetValueOrDefault("StudyDate") ?? "",
            AccessionNumber = step.Query?.GetValueOrDefault("AccessionNumber") ?? "",
            StudyInstanceUid = step.Query?.GetValueOrDefault("StudyInstanceUID") ?? "",
            SeriesInstanceUid = step.Query?.GetValueOrDefault("SeriesInstanceUID") ?? "",
            Modality = step.Query?.GetValueOrDefault("Modality") ?? ""
        };

        var findResult = await findService.FindAsync(target, query, ct);

        if (findResult.IsSuccess && step.Expect is { } expect)
        {
            if (findResult.ResultCount < expect.MinResults)
                return DimseResult.Error(
                    $"C-FIND returned {findResult.ResultCount} result(s); expected at least {expect.MinResults}",
                    findResult.Elapsed);
            if (expect.MaxResults.HasValue && findResult.ResultCount > expect.MaxResults.Value)
                return DimseResult.Error(
                    $"C-FIND returned {findResult.ResultCount} result(s); expected at most {expect.MaxResults.Value}",
                    findResult.Elapsed);
        }

        return findResult.ToDimseResult();
    }
}
