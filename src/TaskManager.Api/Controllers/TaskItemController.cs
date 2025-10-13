using System.Globalization;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers;



[ApiController]
[Route("api/[controller]")]
public class TaskItemController(TaskItemService _taskItemService) : ControllerBase
{
    private readonly TaskItemService taskItemService = _taskItemService;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Guid projectId, CreateTaskItemDto taskDto, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var taskItem = await taskItemService.CreateTaskItemAsync(projectId, Guid.Parse(userId!), taskDto, cancellationToken);

        return Ok(taskItem);
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var tasks = await taskItemService.GetTaskItemsAsync(cancellationToken);

        return Ok(tasks);
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var task = await taskItemService.GetTaskItemAsync(id, cancellationToken);

        return Ok(task);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskItemDto dto, CancellationToken cancellationToken)
    {
        var task = await taskItemService.UpdateTaskItemAsync(id, dto, cancellationToken);

        return Ok(task);
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await taskItemService.DeleteTaskItemAsync(id, cancellationToken));
    }
}