using Microsoft.EntityFrameworkCore;
using VitalDraft.Data.Entities;

namespace VitalDraft.Data.Repositories;

public class SessionRepository : RepositoryBase<Session>
{
    public SessionRepository(VitalDraftDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Session>> GetByDisciplineAsync(int disciplineId, CancellationToken ct = default)
        => await _db.Sessions
            .Where(s => s.ProjectDisciplineId == disciplineId)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<Session>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default)
        => await _db.Sessions
            .Include(s => s.ProjectDiscipline)
                .ThenInclude(d => d.Project)
                    .ThenInclude(p => p.Client)
            .Where(s => s.StartTime >= from && s.StartTime <= to)
            .OrderByDescending(s => s.StartTime)
            .ToListAsync(ct);

    public async Task<ActiveSession?> GetActiveSessionAsync(CancellationToken ct = default)
        => await _db.ActiveSessions.FirstOrDefaultAsync(a => a.Id == 1, ct);

    public async Task UpsertActiveSessionAsync(ActiveSession active, CancellationToken ct = default)
    {
        var existing = await _db.ActiveSessions.FirstOrDefaultAsync(a => a.Id == 1, ct);
        if (existing is null)
        {
            active.Id = 1;
            await _db.ActiveSessions.AddAsync(active, ct);
        }
        else
        {
            existing.ProjectDisciplineId = active.ProjectDisciplineId;
            existing.StartTime = active.StartTime;
            existing.LastHeartbeat = active.LastHeartbeat;
            existing.Notes = active.Notes;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task ClearActiveSessionAsync(CancellationToken ct = default)
    {
        var existing = await _db.ActiveSessions.FirstOrDefaultAsync(a => a.Id == 1, ct);
        if (existing is not null)
        {
            existing.ProjectDisciplineId = null;
            existing.StartTime = null;
            existing.LastHeartbeat = null;
            existing.Notes = null;
            await _db.SaveChangesAsync(ct);
        }
    }
}
