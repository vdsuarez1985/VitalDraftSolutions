using Microsoft.EntityFrameworkCore;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;

namespace VitalDraft.Core.Services;

public class DashboardService : IDashboardService
{
    private readonly VitalDraftDbContext _db;

    public DashboardService(VitalDraftDbContext db)
    {
        _db = db;
    }

    public async Task<GlobalDashboardStats> GetGlobalStatsAsync(CancellationToken ct = default)
    {
        var allSessions = await _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .ToListAsync(ct);

        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var startOfWeek = now.AddDays(-(int)now.DayOfWeek).Date.ToUniversalTime();

        var totalHours = allSessions.Sum(s => s.DurationMinutes) / 60m;
        var monthHours = allSessions.Where(s => s.StartTime >= startOfMonth).Sum(s => s.DurationMinutes) / 60m;
        var weekHours = allSessions.Where(s => s.StartTime >= startOfWeek).Sum(s => s.DurationMinutes) / 60m;

        var totalRevenue = (decimal)await _db.ProjectDisciplines.SumAsync(d => (double)d.AgreedPrice, ct);

        var monthRevenue = (decimal)await _db.ProjectDisciplines
            .Include(d => d.Sessions)
            .Where(d => d.Sessions.Any(s => s.StartTime >= startOfMonth))
            .SumAsync(d => (double)d.AgreedPrice, ct);

        var activeClients = await _db.Clients.CountAsync(c => !c.IsArchived, ct);
        var activeProjects = await _db.Projects.CountAsync(p => !p.IsArchived, ct);

        var averageRate = totalHours > 0 ? totalRevenue / totalHours : 0m;

        var monthlyHours = allSessions
            .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
            .Select(g => new MonthlyData(g.Key.Year, g.Key.Month, g.Sum(s => s.DurationMinutes) / 60m))
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .TakeLast(12)
            .ToList();

        var monthlyRevenue = allSessions
            .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
            .Select(g =>
            {
                var discIds = g.Select(s => s.ProjectDisciplineId).Distinct().ToHashSet();
                var rev = (decimal)_db.ProjectDisciplines
                    .Where(d => discIds.Contains(d.Id))
                    .Sum(d => (double)d.AgreedPrice);
                return new MonthlyData(g.Key.Year, g.Key.Month, rev);
            })
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .TakeLast(12)
            .ToList();

        var hoursByClient = allSessions
            .GroupBy(s => s.ProjectDiscipline?.Project?.Client?.Name ?? "Unknown")
            .Select(g => new ClientHoursData(g.Key, g.Sum(s => s.DurationMinutes) / 60m))
            .OrderByDescending(c => c.Hours)
            .ToList();

        return new GlobalDashboardStats
        {
            TotalHoursAllTime = totalHours,
            TotalHoursThisMonth = monthHours,
            TotalHoursThisWeek = weekHours,
            TotalRevenueAllTime = totalRevenue,
            TotalRevenueThisMonth = monthRevenue,
            ActiveClientCount = activeClients,
            ActiveProjectCount = activeProjects,
            TotalSessionCount = allSessions.Count,
            AverageHourlyRate = averageRate,
            MonthlyHours = monthlyHours,
            MonthlyRevenue = monthlyRevenue,
            HoursByClient = hoursByClient
        };
    }

    public async Task<ClientDashboardStats> GetClientStatsAsync(int clientId, CancellationToken ct = default)
    {
        var client = await _db.Clients
            .Include(c => c.Projects).ThenInclude(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(c => c.Id == clientId, ct)
            ?? throw new InvalidOperationException($"Client {clientId} not found.");

        var allSessions = client.Projects.SelectMany(p => p.Disciplines).SelectMany(d => d.Sessions).ToList();

        return new ClientDashboardStats
        {
            ClientId = clientId,
            ClientName = client.Name,
            TotalHours = allSessions.Sum(s => s.DurationMinutes) / 60m,
            TotalRevenue = client.Projects.SelectMany(p => p.Disciplines).Sum(d => d.AgreedPrice),
            ProjectCount = client.Projects.Count,
            HoursByProject = client.Projects.Select(p =>
                new ProjectHoursData(p.Name, p.Disciplines.SelectMany(d => d.Sessions).Sum(s => s.DurationMinutes) / 60m)
            ).ToList(),
            MonthlyHours = allSessions
                .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
                .Select(g => new MonthlyData(g.Key.Year, g.Key.Month, g.Sum(s => s.DurationMinutes) / 60m))
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .ToList()
        };
    }

    public async Task<ProjectDashboardStats> GetProjectStatsAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _db.Projects
            .Include(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(p => p.Id == projectId, ct)
            ?? throw new InvalidOperationException($"Project {projectId} not found.");

        var allSessions = project.Disciplines.SelectMany(d => d.Sessions).ToList();
        var totalHours = allSessions.Sum(s => s.DurationMinutes) / 60m;
        var estimatedHours = project.Disciplines.Sum(d => d.EstimatedHours);

        return new ProjectDashboardStats
        {
            ProjectId = projectId,
            ProjectName = project.Name,
            TotalHours = totalHours,
            AgreedPrice = project.Disciplines.Sum(d => d.AgreedPrice),
            EstimatedHours = estimatedHours,
            CompletionPercent = estimatedHours > 0 ? (double)(totalHours / estimatedHours * 100m) : 0,
            HoursByDiscipline = project.Disciplines.Select(d =>
                new DisciplineHoursData(d.Name, d.Sessions.Sum(s => s.DurationMinutes) / 60m)
            ).ToList(),
            MonthlyHours = allSessions
                .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
                .Select(g => new MonthlyData(g.Key.Year, g.Key.Month, g.Sum(s => s.DurationMinutes) / 60m))
                .OrderBy(m => m.Year).ThenBy(m => m.Month)
                .ToList()
        };
    }
}
