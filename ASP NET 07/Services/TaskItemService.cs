using ASP_NET_07.Data;
using ASP_NET_07.DTOs.Taskİtem_DTOs;
using ASP_NET_07.Models;
using ASP_NET_07.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ASP_NET_07.Services;

public class TaskItemService : ITaskItemService
{
    private readonly TaskFlowDbContext _context;

    public TaskItemService(TaskFlowDbContext context)
    {
        _context = context;
    }

    public async Task<TaskItemResponseDto> CreateAsync(CreateTaskItemDto task)
    {
        
        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == task.ProjectId);

        if (!projectExists)
            throw new ArgumentException($"Project with ID {task.ProjectId} not found");

        var taskItem = new TaskItem
        {
            Title = task.Title,
            Description = task.Description,
            ProjectId = task.ProjectId,

            CreatedAd = DateTimeOffset.UtcNow,
            UpdatedAd = null,
            Status = Models.TaskStatus.ToDo
        };

        _context.TaskItems.Add(taskItem);
        await _context.SaveChangesAsync();

        await _context
            .Entry(taskItem)
            .Reference(t => t.Project)
            .LoadAsync();

        return MapToResponseDto(taskItem);

    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _context.TaskItems.FindAsync(id);

        if (task is null)
            return false;

        _context.TaskItems.Remove(task);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<TaskItemResponseDto>> GetAllAsync()
    {
        var taskItems = await _context.TaskItems
            .Include(t => t.Project)
            .ToListAsync();

        return taskItems.Select(t => MapToResponseDto(t));
    }

    public async Task<TaskItemResponseDto?> GetByIdAsync(int id)
    {
        var taskItem = await _context.TaskItems
            .Include(t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);
        return MapToResponseDto(taskItem!);
    }

    public async Task<IEnumerable<TaskItemResponseDto>> GetByProjectIdAsync(int projectId)
    {
        var taskItems = await _context.TaskItems
            .Include(t => t.Project)
            .Where(t => t.ProjectId == projectId)
            .ToListAsync();
        return taskItems.Select(MapToResponseDto);
    }

    public async Task<TaskItemResponseDto?> UpdateAsync(int id, UpdateTaskItemDto task)
    {
        var existingTask = await _context.TaskItems
            .Include (t => t.Project)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (existingTask is null)
            return null;

        existingTask.Title = task.Title;
        existingTask.Description = task.Description;
        existingTask.Status = task.Status;
        existingTask.UpdatedAd = DateTimeOffset.UtcNow;

        await _context.SaveChangesAsync();

        return MapToResponseDto(existingTask);
    }

    private TaskItemResponseDto MapToResponseDto(TaskItem taskItem)
    {
        return new TaskItemResponseDto()
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Status = taskItem.Status,
            ProjectId = taskItem.ProjectId,
            ProjectName = taskItem.Project?.Name ?? string.Empty
        };
    }
}