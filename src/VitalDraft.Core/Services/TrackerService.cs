using Microsoft.EntityFrameworkCore;
using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using VitalDraft.Data.Entities;
using VitalDraft.Data.Repositories;

namespace VitalDraft.Core.Services;

public class TrackerService : ITrackerService
{
    private readonly VitalDraftDbContext _db;
    private readonly SessionRepository _sessionRepo;

    public ActiveSessionInfo Current { get; private set; } = new();
    public bool IsRunning => Current.IsRunning;

    public event EventHandler<ActiveSessionInfo>? SessionChanged;
    public event EventHandler<TimeSpan>? Tick;

    public TrackerService(VitalDraftDbContext db, SessionRepository sessionRepo)
    {
        _db = db;
        _sessionRepo = sessionRepo;
    }

    public async Task StartAsync(int disciplineId, string? notes = null, CancellationToken ct = default)
    {
        if (IsRunning)
            throw new InvalidOperationException("A session is already running. Stop it first.");

        var discipline = await _db.ProjectDisciplines
            .Include(d => d.Project).ThenInclude(p => p.Client)
            .FirstOrDefaultAsync(d => d.Id == disciplineId, ct)
            ?? throw new InvalidOperationException($"Discipline {disciplineId} not found.");

        Current = new ActiveSessionInfo
        {
            ProjectDisciplineId = disciplineId,
            DisciplineName = discipline.Name,
            ProjectName = discipline.Project.Name,
            ClientName = discipline.Project.Client.Name,
            StartTime = DateTime.UtcNow,
            Notes = notes
        };

        await _sessionRepo.UpsertActiveSessionAsync(new ActiveSession
        {
            Id = 1,
            ProjectDisciplineId = disciplineId,
            StartTime = Current.StartTime,
            LastHeartbeat = DateTime.UtcNow,
            Notes = notes
        }, ct);

        SessionChanged?.Invoke(this, Current);
    }

    public async Task<SessionDto> StopAsync(string? notes = null, CancellationToken ct = default)
    {
        if (!IsRunning)
            throw new InvalidOperationException("No session is currently running.");

        var endTime = DateTime.UtcNow;
        var duration = (decimal)(endTime - Current.StartTime!.Value).TotalMinutes;
        var finalNotes = notes ?? Current.Notes;

        var session = new Session
        {
            ProjectDisciplineId = Current.ProjectDisciplineId!.Value,
            StartTime = Current.StartTime.Value,
            EndTime = endTime,
            DurationMinutes = duration,
            Notes = finalNotes,
            IsManualEntry = false
        };

        await _db.Sessions.AddAsync(session, ct);
        await _db.SaveChangesAsync(ct);

        await _sessionRepo.ClearActiveSessionAsync(ct);

        var snapshot = Current;
        Current = new ActiveSessionInfo();
        SessionChanged?.Invoke(this, Current);

        return new SessionDto
        {
            Id = session.Id,
            ProjectDisciplineId = session.ProjectDisciplineId,
            DisciplineName = snapshot.DisciplineName,
            ProjectName = snapshot.ProjectName,
            ClientName = snapshot.ClientName,
            StartTime = session.StartTime,
            EndTime = session.EndTime,
            DurationMinutes = session.DurationMinutes,
            Notes = session.Notes,
            IsManualEntry = false,
            CreatedAt = session.CreatedAt
        };
    }

    public async Task HeartbeatAsync(CancellationToken ct = default)
    {
        if (!IsRunning) return;
        var active = await _sessionRepo.GetActiveSessionAsync(ct);
        if (active is not null)
        {
            active.LastHeartbeat = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
        }
        Tick?.Invoke(this, Current.Elapsed);
    }

    public async Task<ActiveSessionInfo?> RecoverCrashedSessionAsync(CancellationToken ct = default)
    {
        var active = await _sessionRepo.GetActiveSessionAsync(ct);
        if (active?.ProjectDisciplineId is null || active.StartTime is null)
            return null;

        var discipline = await _db.ProjectDisciplines
            .Include(d => d.Project).ThenInclude(p => p.Client)
            .FirstOrDefaultAsync(d => d.Id == active.ProjectDisciplineId, ct);

        if (discipline is null) return null;

        Current = new ActiveSessionInfo
        {
            ProjectDisciplineId = active.ProjectDisciplineId,
            DisciplineName = discipline.Name,
            ProjectName = discipline.Project.Name,
            ClientName = discipline.Project.Client.Name,
            StartTime = active.StartTime,
            Notes = active.Notes
        };

        return Current;
    }

    public void Cancel()
    {
        Current = new ActiveSessionInfo();
        SessionChanged?.Invoke(this, Current);
    }
}
