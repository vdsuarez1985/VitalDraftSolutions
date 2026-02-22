using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dialogs;

public partial class SessionEditDialogViewModel : ObservableObject
{
    private readonly ISessionService _sessionService;
    private int _sessionId;
    private bool _isNew;
    private int _disciplineId;

    [ObservableProperty] private DateTime _startDate = DateTime.Today;
    [ObservableProperty] private string _startTimeText = "09:00";
    [ObservableProperty] private string _endTimeText = "17:00";
    [ObservableProperty] private string _notes = string.Empty;
    [ObservableProperty] private string _errorMessage = string.Empty;
    [ObservableProperty] private decimal _durationHours;

    public event EventHandler<bool>? RequestClose;

    public SessionEditDialogViewModel(ISessionService sessionService)
    {
        _sessionService = sessionService;
    }

    public void InitializeNew(int disciplineId)
    {
        _isNew = true;
        _disciplineId = disciplineId;
    }

    public void InitializeEdit(SessionDto session)
    {
        _isNew = false;
        _sessionId = session.Id;
        _disciplineId = session.ProjectDisciplineId;
        StartDate     = session.StartTime.ToLocalTime().Date;
        StartTimeText = session.StartTime.ToLocalTime().ToString("HH:mm");
        EndTimeText   = session.EndTime?.ToLocalTime().ToString("HH:mm") ?? string.Empty;
        Notes         = session.Notes ?? string.Empty;
        DurationHours = session.DurationHours;
    }

    [RelayCommand]
    private async Task SaveAsync(CancellationToken ct = default)
    {
        ErrorMessage = string.Empty;
        if (!TryParseTime(StartTimeText, out var startT) || !TryParseTime(EndTimeText, out var endT))
        {
            ErrorMessage = "Invalid time format. Use HH:mm.";
            return;
        }

        var start = StartDate.Add(startT).ToUniversalTime();
        var end   = StartDate.Add(endT).ToUniversalTime();
        if (end <= start) { ErrorMessage = "End time must be after start time."; return; }

        try
        {
            if (_isNew)
                await _sessionService.CreateManualAsync(_disciplineId, start, end, Notes.Trim(), ct);
            else
                await _sessionService.UpdateAsync(_sessionId, start, end, Notes.Trim(), ct);

            RequestClose?.Invoke(this, true);
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    [RelayCommand]
    private void Cancel() => RequestClose?.Invoke(this, false);

    private static bool TryParseTime(string text, out TimeSpan result)
    {
        if (TimeSpan.TryParseExact(text, @"hh\:mm", null, out result)) return true;
        if (TimeSpan.TryParseExact(text, @"h\:mm", null, out result)) return true;
        return false;
    }
}
