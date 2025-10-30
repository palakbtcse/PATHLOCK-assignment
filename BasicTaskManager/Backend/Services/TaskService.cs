using Microsoft.EntityFrameworkCore;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Models;

namespace TaskManagerApi.Services;

public class TaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskDto>> GetTasksAsync(int projectId, int userId)
    {
        // Verify project belongs to user
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);

        if (project == null) return new List<TaskDto>();

        var tasks = await _context.Tasks
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.DueDate)
            .ThenBy(t => t.Title)
            .ToListAsync();

        return tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            DueDate = t.DueDate,
            IsCompleted = t.IsCompleted
        });
    }

    public async Task<TaskDto> CreateTaskAsync(CreateTaskDto createTaskDto, int projectId, int userId)
    {
        // Verify project belongs to user
        var project = await _context.Projects
            .FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);

        if (project == null) throw new UnauthorizedAccessException("Project not found or access denied");

        var task = new Models.Task
        {
            Title = createTaskDto.Title,
            DueDate = createTaskDto.DueDate,
            ProjectId = projectId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted
        };
    }

    public async Task<TaskDto?> UpdateTaskAsync(int taskId, TaskDto taskDto, int userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.UserId == userId);

        if (task == null) return null;

        task.Title = taskDto.Title;
        task.DueDate = taskDto.DueDate;
        task.IsCompleted = taskDto.IsCompleted;

        await _context.SaveChangesAsync();

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            DueDate = task.DueDate,
            IsCompleted = task.IsCompleted
        };
    }

    public async Task<bool> DeleteTaskAsync(int taskId, int userId)
    {
        var task = await _context.Tasks
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == taskId && t.Project!.UserId == userId);

        if (task == null) return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }
}
