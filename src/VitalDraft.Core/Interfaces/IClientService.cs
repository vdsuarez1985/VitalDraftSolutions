using VitalDraft.Core.Models;

namespace VitalDraft.Core.Interfaces;

public interface IClientService
{
    Task<IReadOnlyList<ClientDto>> GetAllAsync(bool includeArchived = false, CancellationToken ct = default);
    Task<ClientDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ClientDto> CreateAsync(string name, string? contactInfo, string? notes, CancellationToken ct = default);
    Task UpdateAsync(int id, string name, string? contactInfo, string? notes, CancellationToken ct = default);
    Task ArchiveAsync(int id, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
    Task<ClientDashboardStats> GetDashboardStatsAsync(int clientId, CancellationToken ct = default);
}
