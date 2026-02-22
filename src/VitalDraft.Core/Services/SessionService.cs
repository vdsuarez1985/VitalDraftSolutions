using Microsoft.EntityFrameworkCore;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using VitalDraft.Data.Entities;

namespace VitalDraft.Core.Services;

public class SessionService : ISessionService
{
    private readonly VitalDraftDbContext _db;

    public SessionService(VitalDraftDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<SessionDto>> GetByDisciplineAsync(int disciplineId, CancellationToken ct = default)
    {
        var sessions = await _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .Where(s => s.ProjectDisciplineId == disciplineId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(ct);
        return sessions.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<SessionDto>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
    {
        var sessions = await _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .Where(s => s.StartTime >= from && s.StartTime <= to)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(ct);
        return sessions.Select(MapToDto).ToList();
    }

    public async Task<SessionDto> CreateManualAsync(int disciplineId, DateTime start, DateTime end, string? notes, CancellationToken ct = default)
    {
        var duration = (decimal)(end - start).TotalMinutes;
        var session = new Session
        {
            ProjectDisciplineId = disciplineId,
            StartTime = start,
            EndTime = end,
            DurationMinutes = duration,
            Notes = notes,
            IsManualEntry = true
        };
        await _db.Sessions.AddAsync(session, ct);
        await _db.SaveChangesAsync(ct);
        return (await GetSessionDtoAsync(session.Id, ct))!;
    }

    public async Task UpdateAsync(int id, DateTime start, DateTime? end, string? notes, CancellationToken ct = default)
    {
        var session = await _db.Sessions.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException($"Session {id} not found.");
        session.StartTime = start;
        session.EndTime = end;
        session.Notes = notes;
        if (end.HasValue)
            session.DurationMinutes = (decimal)(end.Value - start).TotalMinutes;
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var session = await _db.Sessions.FindAsync(new object[] { id }, ct)
            ?? throw new InvalidOperationException($"Session {id} not found.");
        _db.Sessions.Remove(session);
        await _db.SaveChangesAsync(ct);
    }

    private async Task<SessionDto?> GetSessionDtoAsync(int id, CancellationToken ct)
    {
        var s = await _db.Sessions
            .Include(s => s.ProjectDiscipline).ThenInclude(d => d.Project).ThenInclude(p => p.Client)
            .FirstOrDefaultAsync(s => s.Id == id, ct);
        return s is null ? null : MapToDto(s);
    }

    private static SessionDto MapToDto(Session s) => new()
    {
        Id = s.Id,
        ProjectDisciplineId = s.ProjectDisciplineId,
        DisciplineName = s.ProjectDiscipline?.Name ?? string.Empty,
        ProjectName = s.ProjectDiscipline?.Project?.Name ?? string.Empty,
        ClientName = s.ProjectDiscipline?.Project?.Client?.Name ?? string.Empty,
        StartTime = s.StartTime,
        EndTime = s.EndTime,
        DurationMinutes = s.DurationMinutes,
        Notes = s.Notes,
        IsManualEntry = s.IsManualEntry,
        CreatedAt = s.CreatedAt
    };
}
