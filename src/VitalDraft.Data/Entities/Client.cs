using System.ComponentModel.DataAnnotations;

namespace VitalDraft.Data.Entities;

public class Client
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ContactInfo { get; set; }

    [MaxLength(1000)]
    public string? Notes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsArchived { get; set; } = false;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
