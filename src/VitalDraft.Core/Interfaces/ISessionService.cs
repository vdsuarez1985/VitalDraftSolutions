using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface ISessionService
{
    Task<IReadOnlyList<SessionDto>> GetByDisciplineAsync(int disciplineId, CancellationToken ct = default);
    Task<IReadOnlyList<SessionDto>> GetByDateRangeAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<SessionDto> CreateManualAsync(int disciplineId, DateTime start, DateTime end, string? notes, CancellationToken ct = default);
    Task UpdateAsync(int id, DateTime start, DateTime? end, string? notes, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
