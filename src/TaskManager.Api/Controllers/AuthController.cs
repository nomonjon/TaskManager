using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.DTOs;
using TaskManager.Application.Exceptions;
using TaskManager.Application.Services;

namespace TaskManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AuthService _authService) : ControllerBase
{
    private readonly AuthService authService = _authService;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto, CancellationToken cancellationToken)
    {
        var token = await authService.RegisterAsync(dto, cancellationToken);
        if (token == null)
            return BadRequest("Email already registered");

        return Ok(new { Token = token });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginUserDto dto, CancellationToken cancellationToken)
    {
        var token = await authService.LoginAsync(dto, cancellationToken);
        if (token == null)
            return Unauthorized("Invalid credentials");

        return Ok(new { Token = token });
    }

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authService.GetUsersAsync(cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (UserServiceException ex)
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
            return Ok(await authService.GetUserAsync(id, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (UserServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }


    [Authorize]
    [HttpPut("update")]
    public async Task<IActionResult> UpdateUser(Guid id, UpdateUserDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authService.UpdateUserAsync(id, dto, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (UserServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }

    [Authorize]
    [HttpDelete("delete")]
    public async Task<IActionResult> DeleteUser(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await authService.DeleteUserAsync(id, cancellationToken));
        }
        catch (OperationCanceledException ex)
        {
            return StatusCode(499, new { message = ex.Message, time = DateTime.Now });
        }
        catch (NotFoundException ex)
        {
            return StatusCode(404, new { message = ex.Message, time = DateTime.Now });
        }
        catch (UserServiceException ex)
        {
            return StatusCode(500, new { message = ex.Message, time = DateTime.Now });
        }
    }
}

