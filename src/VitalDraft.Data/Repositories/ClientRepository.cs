using Microsoft.EntityFrameworkCore;
using VitalDraft.Data.Entities;

namespace VitalDraft.Data.Repositories;

public class ClientRepository : RepositoryBase<Client>
{
    public ClientRepository(VitalDraftDbContext db) : base(db) { }

    public async Task<IReadOnlyList<Client>> GetAllActiveAsync(CancellationToken ct = default)
        => await _db.Clients
            .Where(c => !c.IsArchived)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

    public async Task<Client?> GetWithProjectsAsync(int id, CancellationToken ct = default)
        => await _db.Clients
            .Include(c => c.Projects.Where(p => !p.IsArchived))
            .ThenInclude(p => p.Disciplines.Where(d => !d.IsArchived))
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Client>> GetAllWithStatsAsync(CancellationToken ct = default)
        => await _db.Clients
            .Include(c => c.Projects)
                .ThenInclude(p => p.Disciplines)
                    .ThenInclude(d => d.Sessions)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);
}
