namespace SecureNotes.Application.Common.Exceptions;

public abstract class AppException : Exception
{
    protected AppException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public int StatusCode { get; }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message, StatusCodes.NotFound)
    {
    }
}

public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(message, StatusCodes.Conflict)
    {
    }
}

public sealed class UnauthorizedAppException : AppException
{
    public UnauthorizedAppException(string message) : base(message, StatusCodes.Unauthorized)
    {
    }
}

public sealed class ForbiddenAppException : AppException
{
    public ForbiddenAppException(string message) : base(message, StatusCodes.Forbidden)
    {
    }
}

public sealed class ValidationAppException : AppException
{
    public ValidationAppException(string message) : base(message, StatusCodes.BadRequest)
    {
    }
}

internal static class StatusCodes
{
    public const int BadRequest = 400;
    public const int Unauthorized = 401;
    public const int Forbidden = 403;
    public const int NotFound = 404;
    public const int Conflict = 409;
}