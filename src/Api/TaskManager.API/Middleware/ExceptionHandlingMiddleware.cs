using FluentValidation;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using TaskManager.Application.Common.Exceptions;
using ValidationException = TaskManager.Application.Common.Exceptions.ValidationException;

namespace TaskManager.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleException(context, ex.InnerException ?? ex);
        }
    }

    private async Task HandleException(HttpContext context, Exception exception)
    {
        HttpStatusCode statusCode;
        string result;

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = HttpStatusCode.BadRequest;

                // Build single error string: "Validation failed: <details...>"
                var sb = new StringBuilder("Validation failed");
                if (validationException.Errors != null && validationException.Errors.Any())
                {
                    var messages = validationException.Errors
                        .SelectMany(kvp =>
                            kvp.Value.Select(v => string.IsNullOrWhiteSpace(kvp.Key) ? v : $"{kvp.Key}: {v}"))
                        .Where(m => !string.IsNullOrWhiteSpace(m))
                        .ToArray();

                    if (messages.Length > 0)
                    {
                        sb.Append(": ");
                        sb.Append(string.Join("; ", messages));
                    }
                }
    
                result = JsonConvert.SerializeObject(new
                {
                    error = sb.ToString(),
                    code = "400"
                });
                break;

            case NotFoundException:
                statusCode = HttpStatusCode.NotFound;
                result = JsonConvert.SerializeObject(new { error = exception.Message, code = "404" });
                break;

            case UnauthorizedAccessException:
                statusCode = HttpStatusCode.Unauthorized;
                result = JsonConvert.SerializeObject(new { error = exception.Message, code = "401" });
                break;

            case ForbiddenAccessException forbidden:
                statusCode = HttpStatusCode.Forbidden;
                result = JsonConvert.SerializeObject(new { error = forbidden.Message, code = forbidden.Code });
                break;

            default:
                statusCode = HttpStatusCode.InternalServerError;
                result = JsonConvert.SerializeObject(new { error = exception.Message });
                _logger.LogError(exception, "Unexpected error during request execution.");
                break;
        }

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(result);
    }
}