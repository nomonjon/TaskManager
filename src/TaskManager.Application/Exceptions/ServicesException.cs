namespace TaskManager.Application.Exceptions;

public class ServicesException : BusinessException
{
    public ServicesException(string message) : base(message, nameof(Services)) { }

    public ServicesException(string message, Exception innerException)
        : base(message, nameof(Services), innerException) { }
}
