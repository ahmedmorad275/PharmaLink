namespace PharmaLink.Domain.Exceptions;

public abstract class AppExceptions : Exception
{
    public int StatusCode { get; }
    public string Title { get; } = string.Empty;

    public AppExceptions(int statusCode, string title, string msg) : base(msg)
    {
        StatusCode = statusCode;
        Title = title;
    }
}

public class ConflictException : AppExceptions
{
    public ConflictException(string msg) : base(409, "Conflict", msg)
    {
    }
}

public class UnAuthorizedException : AppExceptions
{
    public UnAuthorizedException(string msg) : base(401, "Unauthorized", msg)
    {
    }
}

public class ForbiddenException : AppExceptions
{
    public ForbiddenException(string msg) : base(403, "Forbidden", msg)
    {
    }
}

public class NotFoundException : AppExceptions
{
    public NotFoundException(string msg) : base(404, "Not Found", msg)
    {
    }
}

public class BadRequestException : AppExceptions
{
    public BadRequestException(string msg) : base(400, "Bad Request", msg)
    {
    }
}

public class AppValidationException : AppExceptions
{
    public IDictionary<string, string[]> Errors { get; }
    public AppValidationException(IDictionary<string, string[]> errors) : base(400, "Validation Exception", "One or more validation errors occurred.")
    {
        Errors = errors;
    }
}