using System.IO.Compression;
using VitalDraft.Data;
using Microsoft.EntityFrameworkCore;

namespace VitalDraft.Core.Services;

/// <summary>Backup/restore the SQLite database as a .vtd zip archive.</summary>
public class BackupService
{
    private readonly VitalDraftDbContext _db;
    private readonly string _dbPath;

    public BackupService(VitalDraftDbContext db, string dbPath)
    {
        _db = db;
        _dbPath = dbPath;
    }

    public async Task CreateBackupAsync(string backupPath, CancellationToken ct = default)
    {
        // Checkpoint WAL so the database file is consistent
        await _db.Database.ExecuteSqlRawAsync("PRAGMA wal_checkpoint(TRUNCATE);", ct);

        var dir = Path.GetDirectoryName(backupPath) ?? ".";
        Directory.CreateDirectory(dir);

        if (File.Exists(backupPath)) File.Delete(backupPath);

        using var zip = ZipFile.Open(backupPath, ZipArchiveMode.Create);
        zip.CreateEntryFromFile(_dbPath, "vitaldraft.db", CompressionLevel.Optimal);

        // Add metadata entry
        var meta = zip.CreateEntry("backup-info.txt");
        using var writer = new StreamWriter(meta.Open());
        await writer.WriteLineAsync($"BackupDate={DateTime.UtcNow:O}");
        await writer.WriteLineAsync($"AppVersion=1.0.0");
    }

    public async Task RestoreBackupAsync(string backupPath, CancellationToken ct = default)
    {
        if (!File.Exists(backupPath))
            throw new FileNotFoundException($"Backup file not found: {backupPath}");

        // Close all connections first
        await _db.Database.CloseConnectionAsync();

        var tempPath = _dbPath + ".bak";
        if (File.Exists(_dbPath)) File.Copy(_dbPath, tempPath, overwrite: true);

        try
        {
            using var zip = ZipFile.OpenRead(backupPath);
            var entry = zip.GetEntry("vitaldraft.db")
                ?? throw new InvalidOperationException("Invalid backup: missing vitaldraft.db");
            entry.ExtractToFile(_dbPath, overwrite: true);
        }
        catch
        {
            if (File.Exists(tempPath)) File.Copy(tempPath, _dbPath, overwrite: true);
            throw;
        }
        finally
        {
            if (File.Exists(tempPath)) File.Delete(tempPath);
        }
    }
}
