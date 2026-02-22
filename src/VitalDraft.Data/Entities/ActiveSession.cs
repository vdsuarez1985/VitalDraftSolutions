namespace VitalDraft.Data.Entities;

/// <summary>
/// Singleton row (Id=1) for crash recovery.
/// Always at most one row exists in this table.
/// </summary>
public class ActiveSession
{
    public int Id { get; set; } = 1;

    public int? ProjectDisciplineId { get; set; }

    public DateTime? StartTime { get; set; }

    public DateTime? LastHeartbeat { get; set; }

    public string? Notes { get; set; }
}
