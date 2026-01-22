using ASP_NET_07.DTOs.Taskİtem_DTOs;
using ASP_NET_07.Models;
using ASP_NET_07.Services;
using ASP_NET_07.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ASP_NET_07.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskItemService _taskItemService;

    public TaskItemsController(ITaskItemService taskItemService)
    {
        _taskItemService = taskItemService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetAll()
    {
        var task = await _taskItemService.GetAllAsync();
        return Ok(task);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetById(int id)
    {
        var task = await _taskItemService.GetByIdAsync(id);
        if (task == null) return NotFound($"Task with ID {id} not found");
        return Ok(task);
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetByProjectId(int projectId)
    {
        var task = await _taskItemService.GetByProjectIdAsync(projectId);
        return Ok(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskItemResponseDto>> Create([FromBody] CreateTaskItemDto taskItem)
    {
        if(!ModelState.IsValid) return BadRequest(ModelState);

        try 
        {
            var task = await _taskItemService.CreateAsync(taskItem);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }
        catch(ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<TaskItemResponseDto>> Update(int id, [FromBody] UpdateTaskItemDto taskItem)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var task = await _taskItemService.UpdateAsync(id, taskItem);
        if (task == null) return NotFound($"Task with ID {id} not found");
        return Ok(task);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await _taskItemService.DeleteAsync(id);

        if (!isDeleted) return NotFound($"Project with ID {id} not found");

        return NoContent();
    }

}
