using vDICOM.Core.Models;

namespace vDICOM.Core.Services;

/// <summary>C-FIND SCU: queries a remote SCP for matching DICOM objects.</summary>
public interface ICFindService
{
    /// <summary>Executes a C-FIND request and returns all matched result items.</summary>
    Task<CFindResult> FindAsync(
        DicomTarget target,
        CFindQuery query,
        CancellationToken cancellationToken = default);
}
