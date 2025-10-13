namespace TaskManager.Application.Exceptions;

public class UserServiceException : BusinessException
{
    public UserServiceException(string message) : base(message, "USER_ERROR") { }

    public UserServiceException(string message, Exception innerException)
        : base(message, "USER_ERROR", innerException) { }
}
