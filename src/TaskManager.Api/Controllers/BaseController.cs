using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Exceptions;

namespace TaskManager.Api.Controllers;


[ApiController]
public abstract class BaseController : ControllerBase
{
    protected IActionResult HandleException(Exception ex)
    {
        return ex switch
        {
            OperationCanceledException => StatusCode(499, new { message = ex.Message, time = DateTime.UtcNow }),
            NotFoundException => NotFound(new { message = ex.Message, time = DateTime.UtcNow }),
            ServicesException => StatusCode(500, new { message = ex.Message, time = DateTime.UtcNow }),
            _ => StatusCode(500, new { message = "Unexpected error occurred", time = DateTime.UtcNow })
        };
    }
}
