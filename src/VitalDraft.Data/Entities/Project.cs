using System.ComponentModel.DataAnnotations;

namespace VitalDraft.Data.Entities;

public class Project
{
    public int Id { get; set; }

    public int ClientId { get; set; }

    [Required, MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? Deadline { get; set; }

    public bool IsArchived { get; set; } = false;

    public Client Client { get; set; } = null!;

    public ICollection<ProjectDiscipline> Disciplines { get; set; } = new List<ProjectDiscipline>();
}
