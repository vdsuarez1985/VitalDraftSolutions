using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> GetByClientAsync(int clientId, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectDto>> GetAllAsync(CancellationToken ct = default);
    Task<ProjectDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProjectDto> CreateAsync(int clientId, string name, string? description, DateTime? deadline, CancellationToken ct = default);
    Task UpdateAsync(int id, string name, string? description, DateTime? deadline, CancellationToken ct = default);
    Task ArchiveAsync(int id, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ProjectDashboardStats> GetDashboardStatsAsync(int projectId, CancellationToken ct = default);
}
