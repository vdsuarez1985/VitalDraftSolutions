using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface IDisciplineService
{
    Task<IReadOnlyList<DisciplineDto>> GetByProjectAsync(int projectId, CancellationToken ct = default);
    Task<DisciplineDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<DisciplineDto> CreateAsync(int projectId, string name, string? description, decimal agreedPrice, decimal estimatedHours, CancellationToken ct = default);
    Task UpdateAsync(int id, string name, string? description, decimal agreedPrice, decimal estimatedHours, CancellationToken ct = default);
    Task ArchiveAsync(int id, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
