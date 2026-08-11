using System.Text.Json;
namespace ProminnoTask.Api.Middleware;
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                ArgumentException => StatusCodes.Status400BadRequest,
                InvalidOperationException => StatusCodes.Status409Conflict,
                KeyNotFoundException => StatusCodes.Status404NotFound,
                _ => StatusCodes.Status500InternalServerError
            };
            var response = new { success = false, message = context.Response.StatusCode == 500 ? "An unexpected error occurred." : ex.Message, traceId = context.TraceIdentifier };
            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
