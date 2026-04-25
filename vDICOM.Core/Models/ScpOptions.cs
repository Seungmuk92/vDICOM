namespace vDICOM.Core.Models;

/// <summary>Configuration for starting a DIMSE SCP listener.</summary>
public sealed record ScpOptions
{
    /// <summary>Called AE title this SCP responds to. Pass null to accept any.</summary>
    public string? AeTitle { get; init; }

    /// <summary>TCP port to listen on.</summary>
    public required int Port { get; init; }
}
