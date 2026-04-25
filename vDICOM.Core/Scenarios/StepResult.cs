using vDICOM.Core.Models;

namespace vDICOM.Core.Scenarios;

public sealed record StepResult
{
    public required int StepIndex { get; init; }
    public required string StepType { get; init; }
    public required DimseResult DimseResult { get; init; }
}
