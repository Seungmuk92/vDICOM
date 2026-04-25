namespace vDICOM.Core.Scenarios;

public sealed record ScenarioStep
{
    public required string Type { get; init; }  // "C-ECHO", "C-FIND", ...
    public string Target { get; init; } = "default";
}
