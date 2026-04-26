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

// -- find command --
var findCmd = new Command("find", "Send C-FIND to a remote SCP and display results");

var findHostOpt    = new Option<string>("--host",    "Remote host name or IP") { IsRequired = true };
var findPortOpt    = new Option<int>   ("--port",    () => 104,          "Remote port");
var findCalledOpt  = new Option<string>("--aec",     () => "ANY-SCP",    "Called AE title");
var findCallingOpt = new Option<string>("--aet",     () => "VDICOM-SCU", "Calling AE title");
var findTimeoutOpt = new Option<int>   ("--timeout", () => 30,           "Timeout in seconds");
var findLevelOpt   = new Option<string>("--level",   () => "STUDY",      "Query/Retrieve Level (PATIENT|STUDY|SERIES|IMAGE)");
var findPidOpt     = new Option<string>("--patient-id",   () => "", "Patient ID filter (empty = all)");
var findPnameOpt   = new Option<string>("--patient-name", () => "", "Patient Name filter (DICOM wildcards: * ?)");
var findDateOpt    = new Option<string>("--study-date",   () => "", "Study/Series Date (YYYYMMDD or YYYYMMDD-YYYYMMDD)");
var findAccOpt     = new Option<string>("--accession",    () => "", "Accession Number filter");
var findModOpt     = new Option<string>("--modality",     () => "", "Modality filter");
var findStudyUidOpt = new Option<string>("--study-uid",  () => "", "Study Instance UID filter");
var findSeriesUidOpt = new Option<string>("--series-uid", () => "", "Series Instance UID filter");

findCmd.AddOption(findHostOpt);
findCmd.AddOption(findPortOpt);
findCmd.AddOption(findCalledOpt);
findCmd.AddOption(findCallingOpt);
findCmd.AddOption(findTimeoutOpt);
findCmd.AddOption(findLevelOpt);
findCmd.AddOption(findPidOpt);
findCmd.AddOption(findPnameOpt);
findCmd.AddOption(findDateOpt);
findCmd.AddOption(findAccOpt);
findCmd.AddOption(findModOpt);
findCmd.AddOption(findStudyUidOpt);
findCmd.AddOption(findSeriesUidOpt);

findCmd.SetHandler(async (InvocationContext ctx) =>
{
    var host      = ctx.ParseResult.GetValueForOption(findHostOpt)!;
    var port      = ctx.ParseResult.GetValueForOption(findPortOpt);
    var aec       = ctx.ParseResult.GetValueForOption(findCalledOpt)!;
    var aet       = ctx.ParseResult.GetValueForOption(findCallingOpt)!;
    var timeout   = ctx.ParseResult.GetValueForOption(findTimeoutOpt);
    var level     = ctx.ParseResult.GetValueForOption(findLevelOpt)!.ToUpperInvariant();
    var pid       = ctx.ParseResult.GetValueForOption(findPidOpt)!;
    var pname     = ctx.ParseResult.GetValueForOption(findPnameOpt)!;
    var date      = ctx.ParseResult.GetValueForOption(findDateOpt)!;
    var accession = ctx.ParseResult.GetValueForOption(findAccOpt)!;
    var modality  = ctx.ParseResult.GetValueForOption(findModOpt)!;
    var studyUid  = ctx.ParseResult.GetValueForOption(findStudyUidOpt)!;
    var seriesUid = ctx.ParseResult.GetValueForOption(findSeriesUidOpt)!;

    var services = new ServiceCollection()
        .AddLogging(b => b.AddConsole().SetMinimumLevel(LogLevel.Warning))
        .AddSingleton<ICFindService, CFindService>()
        .BuildServiceProvider();

    var svc    = services.GetRequiredService<ICFindService>();
    var target = new DicomTarget
    {
        Host = host, Port = port,
        CalledAeTitle = aec, CallingAeTitle = aet,
        TimeoutSeconds = timeout
    };
    var query = new CFindQuery
    {
        Level = level,
        PatientId = pid,
        PatientName = pname,
        StudyDate = date,
        AccessionNumber = accession,
        Modality = modality,
        StudyInstanceUid = studyUid,
        SeriesInstanceUid = seriesUid
    };

    var result = await svc.FindAsync(target, query, ctx.GetCancellationToken());

    if (!result.IsSuccess)
    {
        Console.WriteLine($"[FAIL] C-FIND {level} {aec}@{host}:{port} — {result.Message}");
        ctx.ExitCode = 1;
        return;
    }

    Console.WriteLine(
        $"[PASS] C-FIND {level} {aec}@{host}:{port} — {result.ResultCount} result(s) " +
        $"({result.Elapsed.TotalMilliseconds:F0}ms)");

    if (result.Items.Count > 0)
    {
        const int W = 16;
        Console.WriteLine(
            $"  {"PatientID",-W}{"PatientName",-W}{"Date",-12}{"Accession",-W}{"Modality",-10}Description");
        Console.WriteLine(new string('-', 90));
        foreach (var item in result.Items)
        {
            Console.WriteLine(
                $"  {Trunc(item.PatientId, W),-W}" +
                $"{Trunc(item.PatientName, W),-W}" +
                $"{item.StudyDateDisplay,-12}" +
                $"{Trunc(item.AccessionNumber, W),-W}" +
                $"{Trunc(item.Modality, 10),-10}" +
                $"{item.Description}");
        }
    }
});

rootCommand.AddCommand(findCmd);
return await rootCommand.InvokeAsync(args);

static string Trunc(string s, int max) => s.Length <= max ? s : s[..(max - 1)] + "…";
