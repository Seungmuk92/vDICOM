namespace vDICOM.Core.Scenarios;

public sealed record ScenarioReport
{
    public required string ScenarioName { get; init; }
    public required IReadOnlyList<StepResult> StepResults { get; init; }
    public required TimeSpan TotalElapsed { get; init; }

    public bool IsSuccess => StepResults.All(r => r.DimseResult.IsSuccess);
    public int PassCount => StepResults.Count(r => r.DimseResult.IsSuccess);
    public int FailCount => StepResults.Count(r => !r.DimseResult.IsSuccess);
}
