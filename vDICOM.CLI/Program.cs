using System.CommandLine;
using System.CommandLine.Invocation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

var rootCommand = new RootCommand("vDICOM DIMSE functional test tool");

// -- echo command --
var echoCmd = new Command("echo", "Send C-ECHO to a remote SCP");
var hostOpt = new Option<string>("--host", "Remote host name or IP") { IsRequired = true };
var portOpt = new Option<int>("--port", () => 104, "Remote port");
var calledOpt = new Option<string>("--aec", () => "ANY-SCP", "Called AE title");
var callingOpt = new Option<string>("--aet", () => "VDICOM-SCU", "Calling AE title");
var timeoutOpt = new Option<int>("--timeout", () => 30, "Timeout in seconds");

echoCmd.AddOption(hostOpt);
echoCmd.AddOption(portOpt);
echoCmd.AddOption(calledOpt);
echoCmd.AddOption(callingOpt);
echoCmd.AddOption(timeoutOpt);

echoCmd.SetHandler(async (InvocationContext ctx) =>
{
    var host = ctx.ParseResult.GetValueForOption(hostOpt)!;
    var port = ctx.ParseResult.GetValueForOption(portOpt);
    var aec = ctx.ParseResult.GetValueForOption(calledOpt)!;
    var aet = ctx.ParseResult.GetValueForOption(callingOpt)!;
    var timeout = ctx.ParseResult.GetValueForOption(timeoutOpt);

    var services = new ServiceCollection()
        .AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Information))
        .AddSingleton<ICEchoService, CEchoService>()
        .BuildServiceProvider();

    var svc = services.GetRequiredService<ICEchoService>();
    var target = new DicomTarget
    {
        Host = host, Port = port,
        CalledAeTitle = aec, CallingAeTitle = aet,
        TimeoutSeconds = timeout
    };

    var result = await svc.EchoAsync(target, ctx.GetCancellationToken());
    Console.WriteLine(result.IsSuccess
        ? $"[PASS] C-ECHO {aec}@{host}:{port} — {result.Message} ({result.Elapsed.TotalMilliseconds:F0}ms)"
        : $"[FAIL] C-ECHO {aec}@{host}:{port} — {result.Message}");

    ctx.ExitCode = result.IsSuccess ? 0 : 1;
});

rootCommand.AddCommand(echoCmd);
return await rootCommand.InvokeAsync(args);
