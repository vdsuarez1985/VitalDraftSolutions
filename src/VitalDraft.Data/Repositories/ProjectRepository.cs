using Microsoft.EntityFrameworkCore;
using VitalDraft.Data.Entities;

namespace VitalDraft.Data.Repositories;

public class ProjectRepository : RepositoryBase<Project>
{
    public ProjectRepository(VitalDraftDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Project>> GetByClientAsync(int clientId, CancellationToken ct = default)
        => await _db.Projects
            .Where(p => p.ClientId == clientId && !p.IsArchived)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

    public async Task<Project?> GetWithDisciplinesAsync(int id, CancellationToken ct = default)
        => await _db.Projects
            .Include(p => p.Disciplines.Where(d => !d.IsArchived))
                .ThenInclude(d => d.Sessions)
            .Include(p => p.Client)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IReadOnlyList<Project>> GetAllWithStatsAsync(CancellationToken ct = default)
        => await _db.Projects
            .Include(p => p.Client)
            .Include(p => p.Disciplines)
                .ThenInclude(d => d.Sessions)
            .OrderBy(p => p.Client.Name).ThenBy(p => p.Name)
            .ToListAsync(ct);
}
