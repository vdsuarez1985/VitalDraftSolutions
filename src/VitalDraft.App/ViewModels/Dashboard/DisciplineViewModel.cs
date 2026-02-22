using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.ObjectModel;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;

namespace VitalDraft.App.ViewModels.Dashboard;

public partial class DisciplineViewModel : ObservableObject
{
    private readonly IDisciplineService _disciplineService;
    private readonly ISessionService _sessionService;
    private readonly ITrackerService _trackerService;

    [ObservableProperty] private int _disciplineId;
    [ObservableProperty] private DisciplineDto? _discipline;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<SessionDto> _sessions = new();
    [ObservableProperty] private SessionDto? _selectedSession;
    [ObservableProperty] private ISeries[] _monthlyHoursSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _monthlyXAxes = Array.Empty<Axis>();

    public DisciplineViewModel(IDisciplineService disciplineService, ISessionService sessionService, ITrackerService trackerService)
    {
        _disciplineService = disciplineService;
        _sessionService = sessionService;
        _trackerService = trackerService;
    }

    [RelayCommand]
    public async Task LoadAsync(int disciplineId, CancellationToken ct = default)
    {
        DisciplineId = disciplineId;
        IsLoading = true;
        try
        {
            Discipline = await _disciplineService.GetByIdAsync(disciplineId, ct);
            var sessionList = await _sessionService.GetByDisciplineAsync(disciplineId, ct);
            Sessions = new ObservableCollection<SessionDto>(sessionList);

            // Monthly hours chart
            var monthly = sessionList
                .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
                .Select(g => (Label: $"{g.Key.Year}-{g.Key.Month:D2}", Hours: (double)g.Sum(s => s.DurationMinutes) / 60.0))
                .OrderBy(x => x.Label)
                .ToList();

            MonthlyHoursSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name   = "Hours",
                    Values = monthly.Select(m => m.Hours).ToArray(),
                    Fill   = new SolidColorPaint(SKColor.Parse("#FFC107"))
                }
            };
            MonthlyXAxes = new[] { new Axis { Labels = monthly.Select(m => m.Label).ToArray(), LabelsPaint = new SolidColorPaint(SKColor.Parse("#9E9EBE")), TextSize = 11 } };
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    public async Task StartSessionAsync(CancellationToken ct = default)
    {
        if (_trackerService.IsRunning) return;
        await _trackerService.StartAsync(DisciplineId, null, ct);
    }

    [RelayCommand]
    public async Task DeleteSessionAsync(SessionDto session, CancellationToken ct = default)
    {
        await _sessionService.DeleteAsync(session.Id, ct);
        Sessions.Remove(session);
    }

    [RelayCommand]
    public async Task RefreshAsync(CancellationToken ct = default)
        => await LoadAsync(DisciplineId, ct);
}
