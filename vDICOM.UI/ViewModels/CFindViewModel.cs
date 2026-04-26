using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Dispatching;
using vDICOM.Core.Models;
using vDICOM.Core.Services;

namespace vDICOM.UI.ViewModels;

public partial class CFindViewModel : ObservableObject
{
    private readonly ICFindService _findService;
    private DispatcherQueue? _dispatcherQueue;

    // ── Connection ──────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FindCommand))]
    public partial string Host { get; set; }

    [ObservableProperty]
    public partial double Port { get; set; }

    [ObservableProperty]
    public partial string CalledAeTitle { get; set; }

    [ObservableProperty]
    public partial string CallingAeTitle { get; set; }

    [ObservableProperty]
    public partial int TimeoutSeconds { get; set; }

    // ── Query ───────────────────────────────────────────────────────────────
    [ObservableProperty]
    public partial string Level { get; set; }

    [ObservableProperty]
    public partial string PatientId { get; set; }

    [ObservableProperty]
    public partial string PatientName { get; set; }

    [ObservableProperty]
    public partial string StudyDate { get; set; }

    [ObservableProperty]
    public partial string AccessionNumber { get; set; }

    [ObservableProperty]
    public partial string Modality { get; set; }

    [ObservableProperty]
    public partial string StudyInstanceUid { get; set; }

    // ── State ────────────────────────────────────────────────────────────────
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(FindCommand))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string StatusText { get; set; }

    [ObservableProperty]
    public partial bool LastResultSuccess { get; set; }

    public IReadOnlyList<string> Levels { get; } = ["STUDY", "PATIENT", "SERIES", "IMAGE"];
    public ObservableCollection<CFindResultItem> Results { get; } = [];

    public CFindViewModel(ICFindService findService)
    {
        _findService = findService;
        Host = "localhost";
        Port = 11112;
        CalledAeTitle = "PACS";
        CallingAeTitle = "VDICOM-SCU";
        TimeoutSeconds = 30;
        Level = "STUDY";
        PatientId = "";
        PatientName = "";
        StudyDate = "";
        AccessionNumber = "";
        Modality = "";
        StudyInstanceUid = "";
        StatusText = "Ready";
    }

    public void Initialize(DispatcherQueue dispatcherQueue)
    {
        _dispatcherQueue = dispatcherQueue;
    }

    [RelayCommand(CanExecute = nameof(CanFind))]
    private async Task FindAsync(CancellationToken cancellationToken)
    {
        IsBusy = true;
        StatusText = $"Querying {CalledAeTitle}@{Host}:{(int)Port} ({Level})…";

        var target = new DicomTarget
        {
            Host = Host,
            Port = (int)Port,
            CalledAeTitle = CalledAeTitle.ToUpperInvariant().Trim(),
            CallingAeTitle = CallingAeTitle.ToUpperInvariant().Trim(),
            TimeoutSeconds = TimeoutSeconds
        };

        var query = new CFindQuery
        {
            Level = Level,
            PatientId = PatientId.Trim(),
            PatientName = PatientName.Trim(),
            StudyDate = StudyDate.Trim(),
            AccessionNumber = AccessionNumber.Trim(),
            Modality = Modality.Trim(),
            StudyInstanceUid = StudyInstanceUid.Trim()
        };

        var result = await _findService.FindAsync(target, query, cancellationToken);

        _dispatcherQueue?.TryEnqueue(() =>
        {
            Results.Clear();
            foreach (var item in result.Items)
                Results.Add(item);

            LastResultSuccess = result.IsSuccess;
            StatusText = result.IsSuccess
                ? $"Found {result.ResultCount} result(s) — {result.Elapsed.TotalMilliseconds:F0}ms"
                : $"C-FIND failed: {result.Message}";
            IsBusy = false;
        });
    }

    private bool CanFind() => !IsBusy && !string.IsNullOrWhiteSpace(Host);

    [RelayCommand]
    private void ClearResults()
    {
        Results.Clear();
        StatusText = "Ready";
        LastResultSuccess = false;
    }
}
