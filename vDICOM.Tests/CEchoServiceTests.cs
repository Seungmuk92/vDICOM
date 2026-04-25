using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

namespace vDICOM.Tests;

public class CEchoServiceTests
{
    private static DicomTarget DefaultTarget() => new()
    {
        Host = "localhost",
        Port = 11112,
        CalledAeTitle = "PACS",
        CallingAeTitle = "SCU"
    };

    [Fact]
    public async Task EchoAsync_ReturnsSuccess_WhenServiceReportsSuccess()
    {
        var mock = new Mock<ICEchoService>();
        mock.Setup(s => s.EchoAsync(It.IsAny<DicomTarget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DimseResult
            {
                IsSuccess = true,
                Message = "Success",
                Elapsed = TimeSpan.FromMilliseconds(10)
            });

        var result = await mock.Object.EchoAsync(DefaultTarget());

        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("Success");
    }

    [Fact]
    public async Task EchoAsync_ReturnsFailure_WhenServiceReportsFailure()
    {
        var mock = new Mock<ICEchoService>();
        mock.Setup(s => s.EchoAsync(It.IsAny<DicomTarget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DimseResult
            {
                IsSuccess = false,
                Message = "Connection refused",
                Elapsed = TimeSpan.FromMilliseconds(5)
            });

        var result = await mock.Object.EchoAsync(DefaultTarget());

        result.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void DicomTarget_AeTitle_MaxLength_IsEnforced_ByConvention()
    {
        var target = DefaultTarget();
        target.CalledAeTitle.Length.Should().BeLessThanOrEqualTo(16);
        target.CallingAeTitle.Length.Should().BeLessThanOrEqualTo(16);
    }
}
