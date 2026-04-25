namespace vDICOM.Core.Models;

/// <summary>AE title, host, port combination identifying a remote DICOM node.</summary>
public sealed record DicomTarget
{
    /// <summary>Called AE title (remote node). Max 16 chars, uppercase.</summary>
    public required string CalledAeTitle { get; init; }

    /// <summary>Calling AE title (local SCU). Max 16 chars, uppercase.</summary>
    public required string CallingAeTitle { get; init; }

    /// <summary>Remote host name or IP address.</summary>
    public required string Host { get; init; }

    /// <summary>Remote port number.</summary>
    public required int Port { get; init; }

    /// <summary>Association request timeout in seconds.</summary>
    public int TimeoutSeconds { get; init; } = 30;
}
