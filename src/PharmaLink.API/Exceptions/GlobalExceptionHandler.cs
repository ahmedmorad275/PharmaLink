using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PharmaLink.Domain.Exceptions;

namespace PharmaLink.API.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger, IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {

        var (status, title, message) = exception switch
        {
            AppExceptions ex => (ex.StatusCode, ex.Title, ex.Message),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error", "An unexpected error occurred.")
        };

        if (status >= 500)
        {
            _logger.LogError(exception, "An unhandled exception occurred on {Path}.", httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning("Request failed with status code {StatusCode} on {Path}", status, httpContext.Request.Path);
        }

        var problemDetails = new ProblemDetails()
        {
            Status = status,
            Title = title,
            Detail = message,
            Instance = httpContext.Request.Path
        };

        var context = new ProblemDetailsContext()
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = problemDetails
        };

        if (exception is AppValidationException validationException)
        {
            context.ProblemDetails.Extensions["errors"] = validationException.Errors;
        }

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(context);
    }
}
