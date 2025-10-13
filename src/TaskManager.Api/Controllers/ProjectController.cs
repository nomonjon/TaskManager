using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectController(
    ProjectService _projectService) : ControllerBase
{
    private readonly ProjectService projectService = _projectService;

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await projectService.GetProjectsAsync(cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (ProjectServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }

    [Authorize]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await projectService.GetProjectAsync(id, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (ProjectServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }


    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Create(CreateProjectDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return Ok(await projectService.CreateProjectAsync(Guid.Parse(userId!), dto, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (ArgumentNullException ex)
        {
            return StatusCode(444, new { message = ex.Message });
        }
        catch (ProjectServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> Update(Guid id, UpdateProjectDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await projectService.UpdateProjectAsync(id, dto, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (ProjectServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }

    [Authorize]
    [HttpDelete]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await projectService.DeleteProjectAsync(id, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (ProjectServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }
}