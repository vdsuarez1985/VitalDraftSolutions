using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface IDashboardService
{
    Task<GlobalDashboardStats> GetGlobalStatsAsync(CancellationToken ct = default);
    Task<ClientDashboardStats> GetClientStatsAsync(int clientId, CancellationToken ct = default);
    Task<ProjectDashboardStats> GetProjectStatsAsync(int projectId, CancellationToken ct = default);
}
