using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate next;
    private readonly IConfiguration configuration;

    public TokenAuthenticationMiddleware(
        RequestDelegate next,
        IConfiguration configuration)
    {
        this.next = next;
        this.configuration = configuration;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicPath(context.Request.Path))
        {
            await next(context);

            return;
        }

        var expectedToken = configuration["ApiToken"];

        if (string.IsNullOrWhiteSpace(expectedToken))
        {
            throw new InvalidOperationException("The API token is not configured.");
        }

        var authorizationHeader = context.Request.Headers.Authorization.ToString();

        if (!authorizationHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            await WriteUnauthorizedResponse(context);

            return;
        }

        var suppliedToken = authorizationHeader["Bearer ".Length..].Trim();

        if (!TokensMatch(suppliedToken, expectedToken))
        {
            await WriteUnauthorizedResponse(context);

            return;
        }

        await next(context);
    }

    private static bool IsPublicPath(PathString path)
    {
        return path.StartsWithSegments("/openapi");
    }

    private static bool TokensMatch(string suppliedToken, string expectedToken)
    {
        var suppliedBytes = Encoding.UTF8.GetBytes(suppliedToken);
        var expectedBytes = Encoding.UTF8.GetBytes(expectedToken);

        return suppliedBytes.Length == expectedBytes.Length &&
            CryptographicOperations.FixedTimeEquals(suppliedBytes, expectedBytes);
    }

    private static async Task WriteUnauthorizedResponse(HttpContext context)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";

        var response = JsonSerializer.Serialize(new
        {
            error = "A valid bearer token is required.",
            statusCode = StatusCodes.Status401Unauthorized,
            traceId = context.TraceIdentifier
        });

        await context.Response.WriteAsync(response);
    }
}