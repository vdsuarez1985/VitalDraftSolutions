using Microsoft.EntityFrameworkCore;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using VitalDraft.Data.Entities;
using VitalDraft.Data.Repositories;

namespace VitalDraft.Core.Services;

public class ProjectService : IProjectService
{
    private readonly ProjectRepository _repo;
    private readonly VitalDraftDbContext _db;

    public ProjectService(ProjectRepository repo, VitalDraftDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<IReadOnlyList<ProjectDto>> GetByClientAsync(int clientId, CancellationToken ct = default)
    {
        var projects = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .Where(p => p.ClientId == clientId && !p.IsArchived)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
        return projects.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken ct = default)
    {
        var projects = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .Where(p => !p.IsArchived)
            .OrderBy(p => p.Client.Name).ThenBy(p => p.Name)
            .ToListAsync(ct);
        return projects.Select(MapToDto).ToList();
    }

    public async Task<ProjectDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var p = await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        return p is null ? null : MapToDto(p);
    }

    public async Task<ProjectDto> CreateAsync(int clientId, string name, string? description, DateTime? deadline, CancellationToken ct = default)
    {
        var project = new Project { ClientId = clientId, Name = name, Description = description, Deadline = deadline };
        await _repo.AddAsync(project, ct);
        return (await GetByIdAsync(project.Id, ct))!;
    }

    public async Task UpdateAsync(int id, string name, string? description, DateTime? deadline, CancellationToken ct = default)
    {
        var project = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Project {id} not found.");
        project.Name = name;
        project.Description = description;
        project.Deadline = deadline;
        await _repo.UpdateAsync(project, ct);
    }

    public async Task ArchiveAsync(int id, CancellationToken ct = default)
    {
        var project = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Project {id} not found.");
        project.IsArchived = true;
        await _repo.UpdateAsync(project, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var project = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Project {id} not found.");
        await _repo.DeleteAsync(project, ct);
    }

    public async Task<ProjectDashboardStats> GetDashboardStatsAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _db.Projects
            .Include(p => p.Disciplines).ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(p => p.Id == projectId, ct)
            ?? throw new InvalidOperationException($"Project {projectId} not found.");

        var allSessions = project.Disciplines.SelectMany(d => d.Sessions).ToList();
        var totalHours = allSessions.Sum(s => s.DurationMinutes) / 60m;
        var estimatedHours = project.Disciplines.Sum(d => d.EstimatedHours);

        var hoursByDisc = project.Disciplines.Select(d => new DisciplineHoursData(
            d.Name, d.Sessions.Sum(s => s.DurationMinutes) / 60m)).ToList();

        var monthly = allSessions
            .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
            .Select(g => new MonthlyData(g.Key.Year, g.Key.Month, g.Sum(s => s.DurationMinutes) / 60m))
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToList();

        return new ProjectDashboardStats
        {
            ProjectId = projectId,
            ProjectName = project.Name,
            TotalHours = totalHours,
            AgreedPrice = project.Disciplines.Sum(d => d.AgreedPrice),
            EstimatedHours = estimatedHours,
            CompletionPercent = estimatedHours > 0 ? (double)(totalHours / estimatedHours * 100m) : 0,
            HoursByDiscipline = hoursByDisc,
            MonthlyHours = monthly
        };
    }

    private static ProjectDto MapToDto(Project p)
    {
        var allSessions = p.Disciplines.SelectMany(d => d.Sessions).ToList();
        var totalHours = allSessions.Sum(s => s.DurationMinutes) / 60m;
        var estimatedHours = p.Disciplines.Sum(d => d.EstimatedHours);
        return new ProjectDto
        {
            Id = p.Id,
            ClientId = p.ClientId,
            ClientName = p.Client?.Name ?? string.Empty,
            Name = p.Name,
            Description = p.Description,
            CreatedAt = p.CreatedAt,
            Deadline = p.Deadline,
            IsArchived = p.IsArchived,
            TotalHours = totalHours,
            TotalRevenue = p.Disciplines.Sum(d => d.AgreedPrice),
            AgreedPrice = p.Disciplines.Sum(d => d.AgreedPrice),
            DisciplineCount = p.Disciplines.Count,
            CompletionPercent = estimatedHours > 0 ? (double)(totalHours / estimatedHours * 100m) : 0
        };
    }
}
