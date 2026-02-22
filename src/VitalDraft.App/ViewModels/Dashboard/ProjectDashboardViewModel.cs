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

public partial class ProjectDashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;
    private readonly IDisciplineService _disciplineService;

    [ObservableProperty] private int _projectId;
    [ObservableProperty] private string _projectName = string.Empty;
    [ObservableProperty] private decimal _totalHours;
    [ObservableProperty] private decimal _agreedPrice;
    [ObservableProperty] private decimal _estimatedHours;
    [ObservableProperty] private double _completionPercent;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<DisciplineDto> _disciplines = new();

    [ObservableProperty] private ISeries[] _disciplineHoursSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _monthlyHoursSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _monthlyXAxes = Array.Empty<Axis>();

    public ProjectDashboardViewModel(IDashboardService dashboardService, IDisciplineService disciplineService)
    {
        _dashboardService = dashboardService;
        _disciplineService = disciplineService;
    }

    [RelayCommand]
    public async Task LoadAsync(int projectId, CancellationToken ct = default)
    {
        ProjectId = projectId;
        IsLoading = true;
        try
        {
            var stats = await _dashboardService.GetProjectStatsAsync(projectId, ct);
            ProjectName      = stats.ProjectName;
            TotalHours       = Math.Round(stats.TotalHours, 1);
            AgreedPrice      = Math.Round(stats.AgreedPrice, 2);
            EstimatedHours   = Math.Round(stats.EstimatedHours, 1);
            CompletionPercent = Math.Round(stats.CompletionPercent, 1);

            DisciplineHoursSeries = stats.HoursByDiscipline
                .Select(d => (ISeries)new PieSeries<double>
                {
                    Name   = d.DisciplineName,
                    Values = new[] { (double)d.Hours }
                }).ToArray();

            var labels = stats.MonthlyHours.Select(m => m.Label).ToArray();
            MonthlyHoursSeries = new ISeries[]
            {
                new ColumnSeries<double>
                {
                    Name   = "Hours",
                    Values = stats.MonthlyHours.Select(m => (double)m.Value).ToArray(),
                    Fill   = new SolidColorPaint(SKColor.Parse("#4CAF50"))
                }
            };
            MonthlyXAxes = new[] { new Axis { Labels = labels, LabelsPaint = new SolidColorPaint(SKColor.Parse("#9E9EBE")), TextSize = 11 } };

            var discList = await _disciplineService.GetByProjectAsync(projectId, ct);
            Disciplines = new ObservableCollection<DisciplineDto>(discList);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
