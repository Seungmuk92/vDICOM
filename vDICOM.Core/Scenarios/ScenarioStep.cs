namespace vDICOM.Core.Scenarios;

public sealed record ScenarioStep
{
    public required string Type { get; init; }  // "C-ECHO", "C-FIND", ...
    public string Target { get; init; } = "default";

    // C-FIND specific
    public string Level { get; init; } = "STUDY";
    public Dictionary<string, string>? Query { get; init; }
    public ScenarioStepExpect? Expect { get; init; }
}

/// <summary>Optional pass/fail criteria for a C-FIND step.</summary>
public sealed record ScenarioStepExpect
{
    public int MinResults { get; init; } = 0;
    public int? MaxResults { get; init; }
}
