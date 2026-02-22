using VitalDraft.Core.Interfaces;
using VitalDraft.Core.Models;
using VitalDraft.Data.Repositories;

namespace VitalDraft.Core.Services;

public class SettingsService : ISettingsService
{
    private readonly SettingsRepository _repo;

    public SettingsService(SettingsRepository repo)
    {
        _repo = repo;
    }

    public async Task<AppSettings> LoadAsync(CancellationToken ct = default)
    {
        var dict = await _repo.GetAllAsync(ct);
        return new AppSettings
        {
            FreelancerName   = dict.GetValueOrDefault("FreelancerName") ?? string.Empty,
            FreelancerEmail  = dict.GetValueOrDefault("FreelancerEmail") ?? string.Empty,
            FreelancerAddress = dict.GetValueOrDefault("FreelancerAddress") ?? string.Empty,
            DefaultHourlyRate = decimal.TryParse(dict.GetValueOrDefault("DefaultHourlyRate"), out var r) ? r : 50m,
            Currency         = dict.GetValueOrDefault("Currency") ?? "EUR",
            DatabasePath     = dict.GetValueOrDefault("DatabasePath") ?? string.Empty,
            BackupFolder     = dict.GetValueOrDefault("BackupFolder") ?? string.Empty,
            MinimizeToTray   = !string.Equals(dict.GetValueOrDefault("MinimizeToTray"), "false", StringComparison.OrdinalIgnoreCase),
            StartWithWindows = string.Equals(dict.GetValueOrDefault("StartWithWindows"), "true", StringComparison.OrdinalIgnoreCase),
            HeartbeatIntervalSeconds = int.TryParse(dict.GetValueOrDefault("HeartbeatIntervalSeconds"), out var h) ? h : 30,
            ShowNotifications = !string.Equals(dict.GetValueOrDefault("ShowNotifications"), "false", StringComparison.OrdinalIgnoreCase),
            Theme            = dict.GetValueOrDefault("Theme") ?? "Dark",
            AccentColor      = dict.GetValueOrDefault("AccentColor") ?? "Blue",
            InvoicePrefix    = dict.GetValueOrDefault("InvoicePrefix") ?? "INV",
            NextInvoiceNumber = int.TryParse(dict.GetValueOrDefault("NextInvoiceNumber"), out var n) ? n : 1
        };
    }

    public async Task SaveAsync(AppSettings settings, CancellationToken ct = default)
    {
        await _repo.SetAsync("FreelancerName",   settings.FreelancerName, ct);
        await _repo.SetAsync("FreelancerEmail",  settings.FreelancerEmail, ct);
        await _repo.SetAsync("FreelancerAddress", settings.FreelancerAddress, ct);
        await _repo.SetAsync("DefaultHourlyRate", settings.DefaultHourlyRate.ToString(), ct);
        await _repo.SetAsync("Currency",         settings.Currency, ct);
        await _repo.SetAsync("DatabasePath",     settings.DatabasePath, ct);
        await _repo.SetAsync("BackupFolder",     settings.BackupFolder, ct);
        await _repo.SetAsync("MinimizeToTray",   settings.MinimizeToTray.ToString().ToLower(), ct);
        await _repo.SetAsync("StartWithWindows", settings.StartWithWindows.ToString().ToLower(), ct);
        await _repo.SetAsync("HeartbeatIntervalSeconds", settings.HeartbeatIntervalSeconds.ToString(), ct);
        await _repo.SetAsync("ShowNotifications", settings.ShowNotifications.ToString().ToLower(), ct);
        await _repo.SetAsync("Theme",            settings.Theme, ct);
        await _repo.SetAsync("AccentColor",      settings.AccentColor, ct);
        await _repo.SetAsync("InvoicePrefix",    settings.InvoicePrefix, ct);
        await _repo.SetAsync("NextInvoiceNumber", settings.NextInvoiceNumber.ToString(), ct);
    }

    public Task<string?> GetAsync(string key, CancellationToken ct = default)
        => _repo.GetAsync(key, ct);

    public Task SetAsync(string key, string? value, CancellationToken ct = default)
        => _repo.SetAsync(key, value, ct);
}
