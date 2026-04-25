using FellowOakDicom.Network;

namespace vDICOM.Core.Models;

/// <summary>Outcome of a single DIMSE operation. Never throws for expected DICOM failures.</summary>
public sealed record DimseResult
{
    /// <summary>Whether the operation completed with a Success or Pending status.</summary>
    public required bool IsSuccess { get; init; }

    /// <summary>Human-readable description of the outcome.</summary>
    public required string Message { get; init; }

    /// <summary>Raw DICOM status returned by the SCP, if any.</summary>
    public DicomStatus? DicomStatus { get; init; }

    /// <summary>Elapsed time for the operation.</summary>
    public TimeSpan Elapsed { get; init; }

    /// <summary>Exception captured when the operation failed at the network or protocol level.</summary>
    public Exception? Exception { get; init; }

    public static DimseResult Success(DicomStatus status, TimeSpan elapsed) =>
        new() { IsSuccess = true, Message = $"Success ({status.Description})", DicomStatus = status, Elapsed = elapsed };

    public static DimseResult Failure(DicomStatus status, TimeSpan elapsed) =>
        new() { IsSuccess = false, Message = $"Failure ({status.Description})", DicomStatus = status, Elapsed = elapsed };

    public static DimseResult Error(string message, TimeSpan elapsed, Exception? ex = null) =>
        new() { IsSuccess = false, Message = message, Elapsed = elapsed, Exception = ex };
}
