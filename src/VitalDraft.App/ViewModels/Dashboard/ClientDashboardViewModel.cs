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

public partial class ClientDashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;
    private readonly IProjectService _projectService;

    [ObservableProperty] private int _clientId;
    [ObservableProperty] private string _clientName = string.Empty;
    [ObservableProperty] private decimal _totalHours;
    [ObservableProperty] private decimal _totalRevenue;
    [ObservableProperty] private int _projectCount;
    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private ObservableCollection<ProjectDto> _projects = new();

    [ObservableProperty] private ISeries[] _projectHoursSeries = Array.Empty<ISeries>();
    [ObservableProperty] private ISeries[] _monthlyHoursSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _monthlyXAxes = Array.Empty<Axis>();

    public ClientDashboardViewModel(IDashboardService dashboardService, IProjectService projectService)
    {
        _dashboardService = dashboardService;
        _projectService = projectService;
    }

    [RelayCommand]
    public async Task LoadAsync(int clientId, CancellationToken ct = default)
    {
        ClientId = clientId;
        IsLoading = true;
        try
        {
            var stats = await _dashboardService.GetClientStatsAsync(clientId, ct);
            ClientName   = stats.ClientName;
            TotalHours   = Math.Round(stats.TotalHours, 1);
            TotalRevenue = Math.Round(stats.TotalRevenue, 2);
            ProjectCount = stats.ProjectCount;

            // Charts
            ProjectHoursSeries = stats.HoursByProject
                .Select(p => (ISeries)new PieSeries<double>
                {
                    Name   = p.ProjectName,
                    Values = new[] { (double)p.Hours }
                }).ToArray();

            var labels = stats.MonthlyHours.Select(m => m.Label).ToArray();
            MonthlyHoursSeries = new ISeries[]
            {
                new LineSeries<double>
                {
                    Name   = "Hours",
                    Values = stats.MonthlyHours.Select(m => (double)m.Value).ToArray(),
                    Stroke = new SolidColorPaint(SKColor.Parse("#42A5F5"), 2),
                    Fill   = null
                }
            };
            MonthlyXAxes = new[] { new Axis { Labels = labels, LabelsPaint = new SolidColorPaint(SKColor.Parse("#9E9EBE")), TextSize = 11 } };

            // Projects list
            var projectList = await _projectService.GetByClientAsync(clientId, ct);
            Projects = new ObservableCollection<ProjectDto>(projectList);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
