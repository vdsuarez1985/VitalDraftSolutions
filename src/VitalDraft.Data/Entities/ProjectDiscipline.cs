using System.ComponentModel.DataAnnotations;

namespace VitalDraft.Data.Entities;

public class ProjectDiscipline
{
    public int Id { get; set; }

    public int ProjectId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal AgreedPrice { get; set; } = 0;

    public decimal EstimatedHours { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsArchived { get; set; } = false;

    public Project Project { get; set; } = null!;

    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
