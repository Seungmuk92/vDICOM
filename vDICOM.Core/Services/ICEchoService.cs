using vDICOM.Core.Models;

namespace vDICOM.Core.Services;

/// <summary>Sends C-ECHO (DICOM ping) to a remote SCP.</summary>
public interface ICEchoService
{
    /// <summary>Performs a C-ECHO to the specified target and returns the result.</summary>
    Task<DimseResult> EchoAsync(DicomTarget target, CancellationToken cancellationToken = default);
}
