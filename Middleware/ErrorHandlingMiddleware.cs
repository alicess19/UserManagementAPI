using System.Text.Json;
using UserManagementAPI.Exceptions;

namespace UserManagementAPI.Middleware;

public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate next;
    private readonly ILogger<ErrorHandlingMiddleware> logger;

    public ErrorHandlingMiddleware(
        RequestDelegate next,
        ILogger<ErrorHandlingMiddleware> logger)
    {
        this.next = next;
        this.logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException exception)
        {
            await WriteErrorResponse(
                context,
                StatusCodes.Status404NotFound,
                exception.Message);
        }
        catch (ConflictException exception)
        {
            await WriteErrorResponse(
                context,
                StatusCodes.Status409Conflict,
                exception.Message);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An unhandled exception occurred.");

            await WriteErrorResponse(
                context,
                StatusCodes.Status500InternalServerError,
                "Internal server error.");
        }
    }

    private static async Task WriteErrorResponse(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = JsonSerializer.Serialize(new
        {
            error = message,
            statusCode,
            traceId = context.TraceIdentifier
        });

        await context.Response.WriteAsync(response);
    }
}