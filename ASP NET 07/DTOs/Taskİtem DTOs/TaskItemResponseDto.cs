namespace ASP_NET_07.DTOs.Taskİtem_DTOs;

using ASP_NET_07.Models;


public class TaskItemResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = string.Empty;
}
