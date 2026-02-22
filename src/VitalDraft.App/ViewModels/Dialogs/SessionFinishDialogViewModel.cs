using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class SessionFinishDialogViewModel : ObservableObject
{
    private readonly ITrackerService _trackerService;

    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private string _elapsedTime = string.Empty;
    [ObservableProperty] private string _disciplineName = string.Empty;
    [ObservableProperty] private string _projectName = string.Empty;

    public SessionDto? Result { get; private set; }
    public event EventHandler<bool>? RequestClose;

    public SessionFinishDialogViewModel(ITrackerService trackerService)
    {
        _trackerService = trackerService;
        var s = trackerService.Current;
        DisciplineName = s.DisciplineName;
        ProjectName    = s.ProjectName;
        ElapsedTime    = s.Elapsed.ToString(@"hh\:mm\:ss");
    }

    [RelayCommand]
    private async Task FinishAsync(CancellationToken ct = default)
    {
        Result = await _trackerService.StopAsync(Notes.Trim(), ct);
        RequestClose?.Invoke(this, true);
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(this, false);
}
