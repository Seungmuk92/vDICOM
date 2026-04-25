# DimseTester — Claude Code Context

## Project overview

DIMSE functional test tool for PACS / medical imaging environments.
Covers SCU/SCP implementation for C-ECHO, C-FIND, C-STORE, C-MOVE, C-GET, and N-* services.

```
DimseTester/
├── DimseTester.Core/     # Class library — DIMSE logic, scenario engine, reporting
├── DimseTester.CLI/      # Console app — automated tests, CI/CD integration
├── DimseTester.UI/       # WinUI 3 desktop app — packet flow, log visualization
└── DimseTester.Tests/    # xUnit unit + integration tests
```

See `docs/architecture.md` for detailed design decisions.

## Tech stack

- **Runtime**: .NET 10
- **UI**: WinUI 3 (Windows App SDK), CommunityToolkit.Mvvm
- **DICOM**: fo-dicom 5.x
- **CLI**: System.CommandLine
- **Logging**: Serilog (console + file + UI sink via IObservable)
- **DI**: Microsoft.Extensions.DependencyInjection
- **Tests**: xUnit, FluentAssertions, Moq

## Build and run

```bash
# Build entire solution
dotnet build DimseTester.sln

# Run CLI
dotnet run --project DimseTester.CLI -- echo --host localhost --port 11112

# Run a scenario file
dotnet run --project DimseTester.CLI -- run ./scenarios/basic.json

# Run tests
dotnet test DimseTester.Tests/

# Run a single test class
dotnet test DimseTester.Tests/ --filter "FullyQualifiedName~CEchoServiceTests"

# Publish CLI as single-file
dotnet publish DimseTester.CLI -c Release -r win-x64 --self-contained
```

## Code style

- C# 13 features are allowed (primary constructors, collection expressions, etc.)
- Use `async`/`await` throughout — no `.Result` or `.Wait()` calls
- Prefer `ILogger<T>` injection over static loggers
- XML doc comments (`/// <summary>`) on all public APIs
- Comments must be in English (editor may not support non-ASCII in source)
- Regions (`#region`) are not used
- Use `required` properties and init-only setters for immutable models
- `DicomDataset` manipulation always goes through the Core layer — never in UI or CLI directly

## Architecture rules

- **Core has zero UI or CLI dependencies** — pure class library, no WinUI or System.CommandLine references
- **UI is MVVM only** — no code-behind logic; all state in ViewModels
- **CLI thin-wraps Core** — argument parsing only; business logic stays in Core
- **DIMSE operations are cancellable** — every async public method accepts `CancellationToken`
- **Results are value objects** — `DimseResult`, `ScenarioReport` are immutable records; never throw for expected DICOM failures, encode them as status

## Testing

- Unit tests mock `IDimseService`; never open real network sockets
- Integration tests are in a separate `[Collection("Integration")]` and require a running SCP (dcmtk or fo-dicom simulator)
- Always run the relevant test class after editing a service, not the full suite
- Test file names mirror source: `CEchoService.cs` → `CEchoServiceTests.cs`

## DICOM / DIMSE conventions

- AE titles are uppercase, max 16 characters, no leading/trailing spaces
- Datasets for C-FIND queries use empty-string `""` for wildcard attributes
- `DicomStatus` comparison uses `.State` (not `.Code`) for pass/fail decisions
- Transfer syntaxes are negotiated via `DicomPresentationContext`; do not hardcode UIDs as strings outside `DicomUID` constants
- `DicomCStoreRequest` from file: load with `DicomFile.OpenAsync`, not `DicomFile.Open`

## Scenario file format

Scenarios live in `scenarios/` and are JSON. Example:

```json
{
  "name": "Basic connectivity",
  "abortOnFailure": true,
  "steps": [
    { "type": "C-ECHO", "target": "default" },
    { "type": "C-FIND", "level": "STUDY", "query": { "PatientID": "*" }, "expect": { "minResults": 0 } }
  ]
}
```

Valid step types: `C-ECHO`, `C-FIND`, `C-STORE`, `C-MOVE`, `C-GET`, `N-CREATE`, `N-SET`, `N-GET`, `N-DELETE`, `N-ACTION`, `N-EVENT-REPORT`

## WinUI 3 specifics

- Minimum Windows version: Windows 10 1809 (build 17763)
- Use `DispatcherQueue.TryEnqueue` for cross-thread UI updates — never `Dispatcher.Invoke`
- `ObservableCollection` updates must happen on the UI thread
- `IObservable<DicomEvent>` from Core is subscribed via `ObserveOn(DispatcherQueueScheduler)`
- Avoid `ContentDialog` in ViewModels — use an `IDialogService` abstraction

## What Claude gets wrong — always check these

- **fo-dicom client factory**: use `DicomClientFactory.Create(...)`, not `new DicomClient(...)`
- **fo-dicom async requests**: `await client.SendAsync()` not `client.Send()`
- **WinUI 3 project SDK**: must be `Microsoft.NET.Sdk` with `<UseWinUI>true</UseWinUI>`, not `Microsoft.NET.Sdk.WindowsDesktop`
- **System.CommandLine**: use the stable 2.x API (`SetHandler` with typed overloads), not the prerelease `DragonFruit` style
- **xUnit async tests**: return `Task`, not `void`