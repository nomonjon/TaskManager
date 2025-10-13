namespace TaskManager.Application.Exceptions;

public class TaskItemServiceException : BusinessException
{
    public TaskItemServiceException(string message) : base(message, "TASKITEM_ERROR") { }

    public TaskItemServiceException(string message, Exception innerException)
        : base(message, "TASKITEM_ERROR", innerException) { }
}
