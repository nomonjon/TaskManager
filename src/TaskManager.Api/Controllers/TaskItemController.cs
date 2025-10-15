using System.Globalization;
using System.Reflection.Metadata;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers;



[Route("api/[controller]")]
public class TaskItemController(TaskItemService _taskItemService) : BaseController
{
    private readonly TaskItemService taskItemService = _taskItemService;

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(Guid projectId, CreateTaskItemDto taskDto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var taskItem = await taskItemService.CreateTaskItemAsync(projectId, Guid.Parse(userId!), taskDto, cancellationToken);

            return Ok(taskItem);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var tasks = await taskItemService.GetTaskItemsAsync(cancellationToken);

            return Ok(tasks);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var task = await taskItemService.GetTaskItemAsync(id, cancellationToken);

            return Ok(task);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskItemDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var task = await taskItemService.UpdateTaskItemAsync(id, dto, cancellationToken);

            return Ok(task);
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await taskItemService.DeleteTaskItemAsync(id, cancellationToken));
        }
        catch (Exception ex)
        {
            return HandleException(ex);
        }

            
    }
}