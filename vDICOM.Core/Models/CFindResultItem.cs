using FellowOakDicom;

namespace vDICOM.Core.Models;

/// <summary>Extracted DICOM attributes from a single C-FIND response dataset.</summary>
public sealed record CFindResultItem
{
    public string PatientId { get; init; } = "";
    public string PatientName { get; init; } = "";
    public string StudyDate { get; init; } = "";
    public string StudyTime { get; init; } = "";
    public string AccessionNumber { get; init; } = "";
    public string StudyInstanceUid { get; init; } = "";
    public string SeriesInstanceUid { get; init; } = "";
    public string Modality { get; init; } = "";
    public string Description { get; init; } = "";

    /// <summary>Study/Series Date formatted as YYYY-MM-DD; returns raw value if not 8 chars.</summary>
    public string StudyDateDisplay => StudyDate.Length == 8
        ? $"{StudyDate[..4]}-{StudyDate[4..6]}-{StudyDate[6..]}"
        : StudyDate;

    internal static CFindResultItem FromDataset(DicomDataset ds) => new()
    {
        PatientId = ds.GetSingleValueOrDefault(DicomTag.PatientID, ""),
        PatientName = ds.GetSingleValueOrDefault(DicomTag.PatientName, ""),
        StudyDate = ds.GetSingleValueOrDefault(DicomTag.StudyDate,
                       ds.GetSingleValueOrDefault(DicomTag.SeriesDate, "")),
        StudyTime = ds.GetSingleValueOrDefault(DicomTag.StudyTime, ""),
        AccessionNumber = ds.GetSingleValueOrDefault(DicomTag.AccessionNumber, ""),
        StudyInstanceUid = ds.GetSingleValueOrDefault(DicomTag.StudyInstanceUID, ""),
        SeriesInstanceUid = ds.GetSingleValueOrDefault(DicomTag.SeriesInstanceUID, ""),
        Modality = ReadModality(ds),
        Description = ds.GetSingleValueOrDefault(DicomTag.StudyDescription,
                         ds.GetSingleValueOrDefault(DicomTag.SeriesDescription, ""))
    };

    private static string ReadModality(DicomDataset ds)
    {
        if (ds.Contains(DicomTag.ModalitiesInStudy))
        {
            try { return string.Join("/", ds.GetValues<string>(DicomTag.ModalitiesInStudy)); }
            catch { /* fall through to Modality tag */ }
        }
        return ds.GetSingleValueOrDefault(DicomTag.Modality, "");
    }
}
