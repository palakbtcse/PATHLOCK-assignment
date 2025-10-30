using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

public class Project
{
    public int Id { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public int UserId { get; set; }

    // Navigation properties
    public User? User { get; set; }
    public ICollection<Task> Tasks { get; set; } = new List<Task>();
}
