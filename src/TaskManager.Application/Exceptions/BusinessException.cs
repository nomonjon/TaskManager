namespace TaskManager.Application.Exceptions;

public class BusinessException : Exception
{
    public string? ErrorCode { get; }
    public int StatusCode { get; }

    public BusinessException(string message) : base(message)
    {
        StatusCode = 500; // Internal Server Error по умолчанию
    }

    public BusinessException(string message, string errorCode) : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = 500;
    }

    public BusinessException(string message, string errorCode, int statusCode) : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }

    public BusinessException(string message, Exception innerException) : base(message, innerException)
    {
        StatusCode = 500;
    }

    public BusinessException(string message, string errorCode, Exception innerException) 
        : base(message, innerException)
    {
        ErrorCode = errorCode;
        StatusCode = 500;
    }
}