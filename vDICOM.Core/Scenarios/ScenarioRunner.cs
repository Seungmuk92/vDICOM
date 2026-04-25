using System.Diagnostics;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

namespace vDICOM.Core.Scenarios;

/// <summary>Executes a <see cref="ScenarioDefinition"/> step by step, collecting results.</summary>
public sealed class ScenarioRunner(
    ICEchoService echoService,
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
            _ => Task.FromResult(DimseResult.Error($"Unknown step type: {step.Type}", TimeSpan.Zero))
        };
}
