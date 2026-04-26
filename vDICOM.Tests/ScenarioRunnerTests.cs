using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using vDICOM.Core.Models;
using vDICOM.Core.Scenarios;
using vDICOM.Core.Services;

namespace vDICOM.Tests;

public class ScenarioRunnerTests
{
    private static DicomTarget DefaultTarget() => new()
    {
        Host = "localhost", Port = 11112,
        CalledAeTitle = "PACS", CallingAeTitle = "SCU"
    };

    private static ScenarioRunner BuildRunner(ICEchoService echoService, ICFindService? findService = null) =>
        new(echoService, findService ?? new Mock<ICFindService>().Object, NullLogger<ScenarioRunner>.Instance);

    [Fact]
    public async Task RunAsync_AllStepsPass_ReportIsSuccess()
    {
        var echo = new Mock<ICEchoService>();
        echo.Setup(s => s.EchoAsync(It.IsAny<DicomTarget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DimseResult { IsSuccess = true, Message = "OK", Elapsed = TimeSpan.Zero });

        var scenario = new ScenarioDefinition
        {
            Name = "Basic",
            Steps = [new ScenarioStep { Type = "C-ECHO" }, new ScenarioStep { Type = "C-ECHO" }]
        };

        var report = await BuildRunner(echo.Object).RunAsync(scenario, DefaultTarget());

        report.IsSuccess.Should().BeTrue();
        report.PassCount.Should().Be(2);
        report.FailCount.Should().Be(0);
    }

    [Fact]
    public async Task RunAsync_AbortOnFailure_StopsAfterFirstFailure()
    {
        var echo = new Mock<ICEchoService>();
        echo.Setup(s => s.EchoAsync(It.IsAny<DicomTarget>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DimseResult { IsSuccess = false, Message = "Fail", Elapsed = TimeSpan.Zero });

        var scenario = new ScenarioDefinition
        {
            Name = "AbortTest",
            AbortOnFailure = true,
            Steps = [
                new ScenarioStep { Type = "C-ECHO" },
                new ScenarioStep { Type = "C-ECHO" },
                new ScenarioStep { Type = "C-ECHO" }
            ]
        };

        var report = await BuildRunner(echo.Object).RunAsync(scenario, DefaultTarget());

        report.StepResults.Should().HaveCount(1);
        report.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task RunAsync_UnknownStepType_ReturnsError()
    {
        var echo = new Mock<ICEchoService>();
        var scenario = new ScenarioDefinition
        {
            Name = "UnknownStep",
            AbortOnFailure = false,
            Steps = [new ScenarioStep { Type = "C-UNKNOWN" }]
        };

        var report = await BuildRunner(echo.Object).RunAsync(scenario, DefaultTarget());

        report.IsSuccess.Should().BeFalse();
        report.StepResults[0].DimseResult.Message.Should().Contain("Unknown step type");
    }

    [Fact]
    public async Task RunAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        var echo = new Mock<ICEchoService>();
        var scenario = new ScenarioDefinition
        {
            Name = "Cancel",
            Steps = [new ScenarioStep { Type = "C-ECHO" }]
        };

        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var act = () => BuildRunner(echo.Object).RunAsync(scenario, DefaultTarget(), cts.Token);
        await act.Should().ThrowAsync<OperationCanceledException>();
    }
}
