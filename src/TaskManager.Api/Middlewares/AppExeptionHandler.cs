using Microsoft.AspNetCore.Diagnostics;

namespace TaskManager.Api.Middlewares;

public class AppExceptionHandler : IExceptionHandler
{
    public ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}