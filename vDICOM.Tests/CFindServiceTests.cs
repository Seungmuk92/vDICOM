using FluentAssertions;
using Moq;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

namespace vDICOM.Tests;

public class CFindServiceTests
{
    private static DicomTarget DefaultTarget() => new()
    {
        Host = "localhost",
        Port = 11112,
        CalledAeTitle = "PACS",
        CallingAeTitle = "SCU"
    };

    private static CFindQuery StudyQuery(string patientId = "") => new()
    {
        Level = "STUDY",
        PatientId = patientId
    };

    [Fact]
    public async Task FindAsync_ReturnsSuccess_WithNoResults_WhenNothingMatches()
    {
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Success(
                [],
                FellowOakDicom.Network.DicomStatus.Success,
                TimeSpan.FromMilliseconds(20)));

        var result = await mock.Object.FindAsync(DefaultTarget(), StudyQuery());

        result.IsSuccess.Should().BeTrue();
        result.Items.Should().BeEmpty();
        result.ResultCount.Should().Be(0);
        result.Message.Should().Contain("0");
    }

    [Fact]
    public async Task FindAsync_ReturnsItems_WhenResultsFound()
    {
        var items = new[]
        {
            new CFindResultItem { PatientId = "P001", PatientName = "SMITH^JOHN", StudyDate = "20240115" },
            new CFindResultItem { PatientId = "P002", PatientName = "DOE^JANE",   StudyDate = "20240116" }
        };
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Success(
                items,
                FellowOakDicom.Network.DicomStatus.Success,
                TimeSpan.FromMilliseconds(80)));

        var result = await mock.Object.FindAsync(DefaultTarget(), StudyQuery("P*"));

        result.IsSuccess.Should().BeTrue();
        result.Items.Should().HaveCount(2);
        result.Items[0].PatientId.Should().Be("P001");
        result.Items[1].PatientName.Should().Be("DOE^JANE");
        result.Message.Should().Contain("2");
    }

    [Fact]
    public async Task FindAsync_ReturnsFailure_OnDicomError()
    {
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Failure(
                FellowOakDicom.Network.DicomStatus.ProcessingFailure,
                TimeSpan.FromMilliseconds(5)));

        var result = await mock.Object.FindAsync(DefaultTarget(), StudyQuery());

        result.IsSuccess.Should().BeFalse();
        result.Items.Should().BeEmpty();
    }

    [Fact]
    public async Task FindAsync_ReturnsError_OnNetworkException()
    {
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Error("Connection refused", TimeSpan.FromMilliseconds(1)));

        var result = await mock.Object.FindAsync(DefaultTarget(), StudyQuery());

        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be("Connection refused");
        result.Exception.Should().BeNull();
    }

    [Fact]
    public async Task ToDimseResult_ReflectsSuccessState()
    {
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Success(
                [],
                FellowOakDicom.Network.DicomStatus.Success,
                TimeSpan.FromMilliseconds(15)));

        var cfindResult = await mock.Object.FindAsync(DefaultTarget(), StudyQuery());
        var dimseResult = cfindResult.ToDimseResult();

        dimseResult.IsSuccess.Should().BeTrue();
        dimseResult.Elapsed.TotalMilliseconds.Should().BeApproximately(15, 1);
    }

    [Fact]
    public async Task ToDimseResult_ReflectsFailureState()
    {
        var mock = new Mock<ICFindService>();
        mock.Setup(s => s.FindAsync(It.IsAny<DicomTarget>(), It.IsAny<CFindQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(CFindResult.Failure(
                FellowOakDicom.Network.DicomStatus.ProcessingFailure,
                TimeSpan.Zero));

        var cfindResult = await mock.Object.FindAsync(DefaultTarget(), StudyQuery());
        var dimseResult = cfindResult.ToDimseResult();

        dimseResult.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void CFindResultItem_StudyDateDisplay_FormatsEightDigitDate()
    {
        var item = new CFindResultItem { StudyDate = "20240115" };
        item.StudyDateDisplay.Should().Be("2024-01-15");
    }

    [Fact]
    public void CFindResultItem_StudyDateDisplay_ReturnsRawValue_WhenNotEightDigits()
    {
        var item = new CFindResultItem { StudyDate = "" };
        item.StudyDateDisplay.Should().Be("");

        var partial = new CFindResultItem { StudyDate = "2024" };
        partial.StudyDateDisplay.Should().Be("2024");
    }

    [Fact]
    public void CFindQuery_AllFieldsDefault_ToEmptyString()
    {
        var query = new CFindQuery { Level = "STUDY" };
        query.PatientId.Should().BeEmpty();
        query.PatientName.Should().BeEmpty();
        query.StudyDate.Should().BeEmpty();
        query.AccessionNumber.Should().BeEmpty();
        query.StudyInstanceUid.Should().BeEmpty();
        query.Modality.Should().BeEmpty();
    }
}
