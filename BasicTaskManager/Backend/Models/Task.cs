using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.Models;

public class Task
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; } = false;

    [Required]
    public int ProjectId { get; set; }

    // Navigation property
    public Project? Project { get; set; }
}
