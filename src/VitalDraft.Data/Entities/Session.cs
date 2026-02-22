using System.ComponentModel.DataAnnotations;

namespace VitalDraft.Data.Entities;

public class Session
{
    public int Id { get; set; }

    public int ProjectDisciplineId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime? EndTime { get; set; }

    /// <summary>Duration in minutes with decimal precision.</summary>
    public decimal DurationMinutes { get; set; } = 0;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public bool IsManualEntry { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ProjectDiscipline ProjectDiscipline { get; set; } = null!;
}
