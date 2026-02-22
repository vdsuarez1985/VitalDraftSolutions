using Microsoft.EntityFrameworkCore;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using VitalDraft.Data.Entities;
using VitalDraft.Data.Repositories;

namespace VitalDraft.Core.Services;

public class DisciplineService : IDisciplineService
{
    private readonly VitalDraftDbContext _db;

    public DisciplineService(VitalDraftDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<DisciplineDto>> GetByProjectAsync(int projectId, CancellationToken ct = default)
    {
        var disciplines = await _db.ProjectDisciplines
            .Include(d => d.Project).ThenInclude(p => p.Client)
            .Include(d => d.Sessions)
            .Where(d => d.ProjectId == projectId && !d.IsArchived)
            .OrderBy(d => d.Name)
            .ToListAsync(ct);
        return disciplines.Select(MapToDto).ToList();
    }

    public async Task<DisciplineDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var d = await _db.ProjectDisciplines
            .Include(d => d.Project).ThenInclude(p => p.Client)
            .Include(d => d.Sessions)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        return d is null ? null : MapToDto(d);
    }

    public async Task<DisciplineDto> CreateAsync(int projectId, string name, string? description,
        decimal agreedPrice, decimal estimatedHours, CancellationToken ct = default)
    {
        var discipline = new ProjectDiscipline
        {
            ProjectId = projectId,
            Name = name,
            Description = description,
            AgreedPrice = agreedPrice,
            EstimatedHours = estimatedHours
        };
        await _db.ProjectDisciplines.AddAsync(discipline, ct);
        await _db.SaveChangesAsync(ct);
        return (await GetByIdAsync(discipline.Id, ct))!;
    }

    public async Task UpdateAsync(int id, string name, string? description,
        decimal agreedPrice, decimal estimatedHours, CancellationToken ct = default)
    {
        var d = await _db.ProjectDisciplines.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException($"Discipline {id} not found.");
        d.Name = name;
        d.Description = description;
        d.AgreedPrice = agreedPrice;
        d.EstimatedHours = estimatedHours;
        await _db.SaveChangesAsync(ct);
    }

    public async Task ArchiveAsync(int id, CancellationToken ct = default)
    {
        var d = await _db.ProjectDisciplines.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException($"Discipline {id} not found.");
        d.IsArchived = true;
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var d = await _db.ProjectDisciplines.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException($"Discipline {id} not found.");
        _db.ProjectDisciplines.Remove(d);
        await _db.SaveChangesAsync(ct);
    }

    private static DisciplineDto MapToDto(ProjectDiscipline d)
    {
        var totalHours = d.Sessions.Sum(s => s.DurationMinutes) / 60m;
        var estimatedRate = d.EstimatedHours > 0 ? d.AgreedPrice / d.EstimatedHours : 0m;
        var effectiveRate = totalHours > 0 ? d.AgreedPrice / totalHours : 0m;
        return new DisciplineDto
        {
            Id = d.Id,
            ProjectId = d.ProjectId,
            ProjectName = d.Project?.Name ?? string.Empty,
            ClientName = d.Project?.Client?.Name ?? string.Empty,
            Name = d.Name,
            Description = d.Description,
            AgreedPrice = d.AgreedPrice,
            EstimatedHours = d.EstimatedHours,
            TotalHours = totalHours,
            EstimatedRate = estimatedRate,
            EffectiveRate = effectiveRate,
            CompletionPercent = d.EstimatedHours > 0 ? (double)(totalHours / d.EstimatedHours * 100m) : 0,
            SessionCount = d.Sessions.Count,
            IsArchived = d.IsArchived,
            CreatedAt = d.CreatedAt
        };
    }
}
