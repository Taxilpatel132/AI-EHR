using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace AudioTranscription.Middleware;

public sealed class NotImplementedExceptionHandler(
    ILogger<NotImplementedExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is not NotImplementedException)
            return false;

        logger.LogWarning(exception, "Scribe endpoint is not implemented.");
        httpContext.Response.StatusCode = StatusCodes.Status501NotImplemented;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = StatusCodes.Status501NotImplemented,
            Title = "Not implemented",
            Detail = "This endpoint is not implemented yet.",
            Instance = httpContext.Request.Path
        }, cancellationToken);
        return true;
    }
}
