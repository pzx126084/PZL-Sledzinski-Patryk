namespace DemoApp.Exceptions;

public abstract class AppException : Exception
{
    public int StatusCode { get; }
    public string ErrorCode { get; }

    protected AppException(string message, int statusCode, string errorCode) : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message, string errorCode = "RESOURCE_NOT_FOUND")
        : base(message, StatusCodes.Status404NotFound, errorCode) { }
}

public class BusinessConflictException : AppException
{
    public BusinessConflictException(string message, string errorCode = "BUSINESS_CONFLICT")
        : base(message, StatusCodes.Status409Conflict, errorCode) { }
}

public class BadRequestException : AppException
{
    public BadRequestException(string message, string errorCode = "INVALID_REQUEST")
        : base(message, StatusCodes.Status400BadRequest, errorCode) { }
}
