using Microsoft.EntityFrameworkCore;
using VitalDraft.Data.Entities;

namespace VitalDraft.Data.Repositories;

public class SettingsRepository
{
    private readonly VitalDraftDbContext _db;

    public SettingsRepository(VitalDraftDbContext db)
    {
        _db = db;
    }

    public async Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        var setting = await _db.AppSettings.FirstOrDefaultAsync(s => s.Key == key, ct);
        return setting?.Value;
    }

    public async Task SetAsync(string key, string? value, CancellationToken ct = default)
    {
        var setting = await _db.AppSettings.FirstOrDefaultAsync(s => s.Key == key, ct);
        if (setting is null)
        {
            await _db.AppSettings.AddAsync(new AppSetting { Key = key, Value = value }, ct);
        }
        else
        {
            setting.Value = value;
        }
        await _db.SaveChangesAsync(ct);
    }

    public async Task<Dictionary<string, string?>> GetAllAsync(CancellationToken ct = default)
    {
        return await _db.AppSettings.ToDictionaryAsync(s => s.Key, s => s.Value, ct);
    }
}
