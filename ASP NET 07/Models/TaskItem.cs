using System.Text.Json.Serialization;

namespace ASP_NET_07.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
    public DateTimeOffset CreatedAd { get; set; }
    public DateTimeOffset? UpdatedAd { get; set; }

    //foreign key
    public int ProjectId { get; set; }

    [JsonIgnore]
    public Project Project { get; set; } = null!;
}

public enum TaskStatus
{
    ToDo,
    InProgress,
    Done
}