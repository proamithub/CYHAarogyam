using System.Net;
using System.Text.Json;
using CYHAarogyam.Core.Common;

namespace CYHAarogyam.API.Middleware;

/// <summary>
/// Converts unhandled API exceptions into a consistent ApiResponse JSON envelope.
/// </summary>
public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            var payload = ApiResponse<object>.Fail("An unexpected server error occurred.");
            await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
        }
    }
}
