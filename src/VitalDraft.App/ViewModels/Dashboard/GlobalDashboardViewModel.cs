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

public partial class GlobalDashboardViewModel : ObservableObject
{
    private readonly IDashboardService _dashboardService;

    [ObservableProperty] private decimal _totalHoursAllTime;
    [ObservableProperty] private decimal _totalHoursThisMonth;
    [ObservableProperty] private decimal _totalHoursThisWeek;
    [ObservableProperty] private decimal _totalRevenueAllTime;
    [ObservableProperty] private decimal _totalRevenueThisMonth;
    [ObservableProperty] private int _activeClientCount;
    [ObservableProperty] private int _activeProjectCount;
    [ObservableProperty] private int _totalSessionCount;
    [ObservableProperty] private decimal _averageHourlyRate;
    [ObservableProperty] private bool _isLoading;

    [ObservableProperty]
    private ISeries[] _monthlyHoursSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private ISeries[] _clientHoursSeries = Array.Empty<ISeries>();

    [ObservableProperty]
    private Axis[] _monthlyHoursXAxes = Array.Empty<Axis>();

    public GlobalDashboardViewModel(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [RelayCommand]
    public async Task LoadAsync(CancellationToken ct = default)
    {
        IsLoading = true;
        try
        {
            var stats = await _dashboardService.GetGlobalStatsAsync(ct);
            ApplyStats(stats);
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void ApplyStats(GlobalDashboardStats stats)
    {
        TotalHoursAllTime    = Math.Round(stats.TotalHoursAllTime, 1);
        TotalHoursThisMonth  = Math.Round(stats.TotalHoursThisMonth, 1);
        TotalHoursThisWeek   = Math.Round(stats.TotalHoursThisWeek, 1);
        TotalRevenueAllTime  = Math.Round(stats.TotalRevenueAllTime, 2);
        TotalRevenueThisMonth = Math.Round(stats.TotalRevenueThisMonth, 2);
        ActiveClientCount    = stats.ActiveClientCount;
        ActiveProjectCount   = stats.ActiveProjectCount;
        TotalSessionCount    = stats.TotalSessionCount;
        AverageHourlyRate    = Math.Round(stats.AverageHourlyRate, 2);

        // Monthly hours bar chart
        var monthValues = stats.MonthlyHours.Select(m => (double)m.Value).ToArray();
        var monthLabels = stats.MonthlyHours.Select(m => m.Label).ToArray();

        MonthlyHoursSeries = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Name   = "Hours",
                Values = monthValues,
                Fill   = new SolidColorPaint(SKColor.Parse("#1976D2"))
            }
        };

        MonthlyHoursXAxes = new[]
        {
            new Axis
            {
                Labels     = monthLabels,
                LabelsPaint = new SolidColorPaint(SKColor.Parse("#9E9EBE")),
                TextSize   = 11
            }
        };

        // Client pie chart
        if (stats.HoursByClient.Count > 0)
        {
            ClientHoursSeries = stats.HoursByClient
                .Take(8)
                .Select(c => (ISeries)new PieSeries<double>
                {
                    Name   = c.ClientName,
                    Values = new[] { (double)c.Hours }
                })
                .ToArray();
        }
    }
}
