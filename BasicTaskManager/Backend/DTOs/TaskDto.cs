using System.ComponentModel.DataAnnotations;

namespace TaskManagerApi.DTOs;

public class TaskDto
{
    public int Id { get; set; }

    [Required]
    public string Title { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    public bool IsCompleted { get; set; }
}

public class CreateTaskDto
{
    [Required]
    public string Title { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }
}
