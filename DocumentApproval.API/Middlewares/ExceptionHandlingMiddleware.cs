using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
namespace DocumentApproval.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;

        private readonly ILogger<ExceptionHandlingMiddleware>_logger;

        public ExceptionHandlingMiddleware(RequestDelegate next,ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                // The client disconnected or cancelled the request.
            }
            catch (Exception exception)
            {
                _logger.LogError(
                    exception,
                    "Unhandled exception for {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                if (context.Response.HasStarted)
                {
                    throw;
                }

                context.Response.Clear();

                context.Response.StatusCode =StatusCodes.Status500InternalServerError;

                var problem = new ProblemDetails
                {
                    Status =StatusCodes.Status500InternalServerError,
                    Title = "Internal server error",
                    Detail ="An unexpected error occurred.",
                    Instance = context.Request.Path.Value
                };

                problem.Extensions["traceId"] =context.TraceIdentifier;

                await context.Response.WriteAsJsonAsync(
                    problem,
                    options: null,
                    contentType: "application/problem+json",
                    cancellationToken: context.RequestAborted);
            }
        }
    }
}
