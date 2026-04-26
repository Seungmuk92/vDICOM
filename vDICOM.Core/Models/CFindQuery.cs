using FellowOakDicom;

namespace vDICOM.Core.Models;

/// <summary>Parameters for a C-FIND SCU query.</summary>
public sealed record CFindQuery
{
    /// <summary>Query/Retrieve Level: PATIENT, STUDY, SERIES, or IMAGE.</summary>
    public required string Level { get; init; }

    /// <summary>Patient ID match key. Empty string returns all.</summary>
    public string PatientId { get; init; } = "";

    /// <summary>Patient Name match key. Supports DICOM wildcards (* and ?).</summary>
    public string PatientName { get; init; } = "";

    /// <summary>
    /// Study/Series Date match key. Empty = all dates;
    /// YYYYMMDD = single date; YYYYMMDD-YYYYMMDD = range.
    /// </summary>
    public string StudyDate { get; init; } = "";

    /// <summary>Accession Number match key (STUDY level).</summary>
    public string AccessionNumber { get; init; } = "";

    /// <summary>Study Instance UID match key.</summary>
    public string StudyInstanceUid { get; init; } = "";

    /// <summary>Series Instance UID match key (SERIES and IMAGE level queries).</summary>
    public string SeriesInstanceUid { get; init; } = "";

    /// <summary>Modality match key (ModalitiesInStudy for STUDY; Modality for SERIES).</summary>
    public string Modality { get; init; } = "";

    /// <summary>
    /// Builds the query/return-key dataset.
    /// QueryRetrieveLevel is intentionally omitted — the <c>DicomCFindRequest</c> constructor sets it.
    /// </summary>
    internal DicomDataset ToDataset()
    {
        var ds = new DicomDataset();

        switch (Level.ToUpperInvariant())
        {
            case "PATIENT":
                ds.AddOrUpdate(DicomTag.PatientID, PatientId);
                ds.AddOrUpdate(DicomTag.PatientName, PatientName);
                ds.AddOrUpdate(DicomTag.PatientBirthDate, "");
                ds.AddOrUpdate(DicomTag.PatientSex, "");
                break;

            case "SERIES":
                ds.AddOrUpdate(DicomTag.StudyInstanceUID, StudyInstanceUid);
                ds.AddOrUpdate(DicomTag.SeriesInstanceUID, SeriesInstanceUid);
                ds.AddOrUpdate(DicomTag.Modality, Modality);
                ds.AddOrUpdate(DicomTag.SeriesDate, StudyDate);
                ds.AddOrUpdate(DicomTag.SeriesDescription, "");
                break;

            case "IMAGE":
                ds.AddOrUpdate(DicomTag.StudyInstanceUID, StudyInstanceUid);
                ds.AddOrUpdate(DicomTag.SeriesInstanceUID, SeriesInstanceUid);
                ds.AddOrUpdate(DicomTag.SOPInstanceUID, "");
                ds.AddOrUpdate(DicomTag.SOPClassUID, "");
                break;

            default: // STUDY
                ds.AddOrUpdate(DicomTag.PatientID, PatientId);
                ds.AddOrUpdate(DicomTag.PatientName, PatientName);
                ds.AddOrUpdate(DicomTag.StudyDate, StudyDate);
                ds.AddOrUpdate(DicomTag.StudyTime, "");
                ds.AddOrUpdate(DicomTag.AccessionNumber, AccessionNumber);
                ds.AddOrUpdate(DicomTag.StudyInstanceUID, StudyInstanceUid);
                ds.AddOrUpdate(DicomTag.StudyDescription, "");
                ds.AddOrUpdate(DicomTag.ModalitiesInStudy, Modality);
                break;
        }

        return ds;
    }
}
