namespace ASP_NET_07.DTOs.Taskİtem_DTOs;

using ASP_NET_07.Models;

public class UpdateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
}
