namespace PharmaLink.Domain.Exceptions;

public abstract class AppExceptions : Exception
{
    public int StatusCode { get; set; }
    public string Error { get; set; } = string.Empty;

    public AppExceptions(int statusCode, string error, string msg) : base(msg)
    {
        StatusCode = statusCode;
        Error = error;
    }
}

public class ConflictException : AppExceptions
{
    public ConflictException(string msg) : base(409, "CONFLICT", msg)
    {
    }
}

public class UnAuthorizedException : AppExceptions
{
    public UnAuthorizedException(string msg) : base(401, "UNAUTHORIZED", msg)
    {
    }
}

public class ForbiddenException : AppExceptions
{
    public ForbiddenException(string msg) : base(403, "FORBIDDEN", msg)
    {
    }
}

public class NotFoundException : AppExceptions
{
    public NotFoundException(string msg) : base(404, "NOT FOUND", msg)
    {
    }
}

public class BadRequestException : AppExceptions
{
    public BadRequestException(string msg) : base(400, "BAD REQUEST", msg)
    {
    }
}