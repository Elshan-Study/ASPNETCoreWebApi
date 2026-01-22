using ASP_NET_07.DTOs.Taskİtem_DTOs;
using ASP_NET_07.Models;

namespace ASP_NET_07.Services.Interfaces;

public interface ITaskItemService
{
    Task<IEnumerable<TaskItemResponseDto>> GetAllAsync();
    Task<IEnumerable<TaskItemResponseDto>> GetByProjectIdAsync(int projectId);
    Task<TaskItemResponseDto?> GetByIdAsync(int id);
    Task<TaskItemResponseDto> CreateAsync(CreateTaskItemDto taskItem);
    Task<TaskItemResponseDto?> UpdateAsync(int id, UpdateTaskItemDto taskItem);
    Task<bool> DeleteAsync(int id);
}
