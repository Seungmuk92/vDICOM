using FellowOakDicom.Network;

namespace vDICOM.Core.Models;

/// <summary>Outcome of a C-FIND SCU operation, including all matched result items.</summary>
public sealed record CFindResult
{
    public required bool IsSuccess { get; init; }
    public required string Message { get; init; }
    public DicomStatus? Status { get; init; }
    public TimeSpan Elapsed { get; init; }
    public IReadOnlyList<CFindResultItem> Items { get; init; } = [];
    public Exception? Exception { get; init; }

    public int ResultCount => Items.Count;

    /// <summary>Converts to a <see cref="DimseResult"/> for use in scenario step reports.</summary>
    public DimseResult ToDimseResult() => new()
    {
        IsSuccess = IsSuccess,
        Message = Message,
        Elapsed = Elapsed,
        DicomStatus = Status,
        Exception = Exception
    };

    public static CFindResult Success(IReadOnlyList<CFindResultItem> items, DicomStatus status, TimeSpan elapsed) =>
        new()
        {
            IsSuccess = true,
            Message = $"Found {items.Count} result(s)",
            Status = status,
            Elapsed = elapsed,
            Items = items
        };

    public static CFindResult Failure(DicomStatus status, TimeSpan elapsed) =>
        new()
        {
            IsSuccess = false,
            Message = $"C-FIND failed ({status.Description})",
            Status = status,
            Elapsed = elapsed
        };

    public static CFindResult Error(string message, TimeSpan elapsed, Exception? ex = null) =>
        new()
        {
            IsSuccess = false,
            Message = message,
            Elapsed = elapsed,
            Exception = ex
        };
}
