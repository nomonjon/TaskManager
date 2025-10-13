namespace TaskManager.Application.Exceptions;

public class ProjectServiceException : BusinessException
{
    public ProjectServiceException(string message) : base(message, "PROJECT_ERROR") { }

    public ProjectServiceException(string message, Exception innerException)
        : base(message, "PROJECT_ERROR", innerException) { }
}
