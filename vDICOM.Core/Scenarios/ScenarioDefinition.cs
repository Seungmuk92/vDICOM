namespace vDICOM.Core.Scenarios;

public sealed record ScenarioDefinition
{
    public required string Name { get; init; }
    public bool AbortOnFailure { get; init; } = true;
    public required IReadOnlyList<ScenarioStep> Steps { get; init; }
}
