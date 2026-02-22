using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data;
using VitalDraft.Data.Entities;
using VitalDraft.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace VitalDraft.Core.Services;

public class ClientService : IClientService
{
    private readonly ClientRepository _repo;
    private readonly VitalDraftDbContext _db;

    public ClientService(ClientRepository repo, VitalDraftDbContext db)
    {
        _repo = repo;
        _db = db;
    }

    public async Task<IReadOnlyList<ClientDto>> GetAllAsync(bool includeArchived = false, CancellationToken ct = default)
    {
        var clients = await _db.Clients
            .Include(c => c.Projects)
                .ThenInclude(p => p.Disciplines)
                    .ThenInclude(d => d.Sessions)
            .Where(c => includeArchived || !c.IsArchived)
            .OrderBy(c => c.Name)
            .ToListAsync(ct);

        return clients.Select(MapToDto).ToList();
    }

    public async Task<ClientDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var client = await _db.Clients
            .Include(c => c.Projects)
                .ThenInclude(p => p.Disciplines)
                    .ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

        return client is null ? null : MapToDto(client);
    }

    public async Task<ClientDto> CreateAsync(string name, string? contactInfo, string? notes, CancellationToken ct = default)
    {
        var client = new Client { Name = name, ContactInfo = contactInfo, Notes = notes };
        await _repo.AddAsync(client, ct);
        return MapToDto(client);
    }

    public async Task UpdateAsync(int id, string name, string? contactInfo, string? notes, CancellationToken ct = default)
    {
        var client = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Client {id} not found.");
        client.Name = name;
        client.ContactInfo = contactInfo;
        client.Notes = notes;
        await _repo.UpdateAsync(client, ct);
    }

    public async Task ArchiveAsync(int id, CancellationToken ct = default)
    {
        var client = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Client {id} not found.");
        client.IsArchived = true;
        await _repo.UpdateAsync(client, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var client = await _repo.GetByIdAsync(id, ct)
            ?? throw new InvalidOperationException($"Client {id} not found.");
        await _repo.DeleteAsync(client, ct);
    }

    public async Task<ClientDashboardStats> GetDashboardStatsAsync(int clientId, CancellationToken ct = default)
    {
        var client = await _db.Clients
            .Include(c => c.Projects)
                .ThenInclude(p => p.Disciplines)
                    .ThenInclude(d => d.Sessions)
            .FirstOrDefaultAsync(c => c.Id == clientId, ct)
            ?? throw new InvalidOperationException($"Client {clientId} not found.");

        var allSessions = client.Projects
            .SelectMany(p => p.Disciplines)
            .SelectMany(d => d.Sessions)
            .ToList();

        var hoursByProject = client.Projects.Select(p => new ProjectHoursData(
            p.Name,
            p.Disciplines.SelectMany(d => d.Sessions).Sum(s => s.DurationMinutes) / 60m
        )).ToList();

        var monthlyHours = allSessions
            .GroupBy(s => new { s.StartTime.Year, s.StartTime.Month })
            .Select(g => new MonthlyData(g.Key.Year, g.Key.Month, g.Sum(s => s.DurationMinutes) / 60m))
            .OrderBy(m => m.Year).ThenBy(m => m.Month)
            .ToList();

        return new ClientDashboardStats
        {
            ClientId = clientId,
            ClientName = client.Name,
            TotalHours = allSessions.Sum(s => s.DurationMinutes) / 60m,
            TotalRevenue = client.Projects.SelectMany(p => p.Disciplines).Sum(d => d.AgreedPrice),
            ProjectCount = client.Projects.Count,
            HoursByProject = hoursByProject,
            MonthlyHours = monthlyHours
        };
    }

    private static ClientDto MapToDto(Client c)
    {
        var allSessions = c.Projects
            .SelectMany(p => p.Disciplines)
            .SelectMany(d => d.Sessions)
            .ToList();

        return new ClientDto
        {
            Id = c.Id,
            Name = c.Name,
            ContactInfo = c.ContactInfo,
            Notes = c.Notes,
            CreatedAt = c.CreatedAt,
            IsArchived = c.IsArchived,
            TotalHours = allSessions.Sum(s => s.DurationMinutes) / 60m,
            TotalRevenue = c.Projects.SelectMany(p => p.Disciplines).Sum(d => d.AgreedPrice),
            ProjectCount = c.Projects.Count
        };
    }
}
