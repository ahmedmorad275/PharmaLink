namespace PharmaLink.Domain.Exceptions;

public abstract class AppException : Exception
{
  public int StatusCode { get; }
  public string Title { get; } = string.Empty;

  public AppException(int statusCode, string title, string msg) : base(msg)
  {
    StatusCode = statusCode;
    Title = title;
  }
}

public class ConflictException : AppException
{
  public ConflictException(string msg) : base(409, "Conflict", msg)
  {
  }
}

public class UnauthorizedException : AppException
{
  public UnauthorizedException(string msg) : base(401, "Unauthorized", msg)
  {
  }
}

public class ForbiddenException : AppException
{
  public ForbiddenException(string msg) : base(403, "Forbidden", msg)
  {
  }
}

public class NotFoundException : AppException
{
  public NotFoundException(string msg) : base(404, "Not Found", msg)
  {
  }
}

public class BadRequestException : AppException
{
  public BadRequestException(string msg) : base(400, "Bad Request", msg)
  {
  }
}

public class AppValidationException : AppException
{
  public IDictionary<string, string[]> Errors { get; }
  public AppValidationException(IDictionary<string, string[]> errors) : base(400, "Validation Exception", "One or more validation errors occurred.")
  {
    Errors = errors;
  }
}
