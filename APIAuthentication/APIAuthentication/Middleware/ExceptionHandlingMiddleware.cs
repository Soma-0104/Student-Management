using System.Text.Json;

namespace APIAuthentication.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation("Exception middleware started.");

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Caught in custom exception middleware.");

                if (!context.Response.HasStarted)
                {
                    context.Response.Clear();
                    context.Response.StatusCode = 500;
                    context.Response.ContentType = "application/json";

                    var errorResponse = new
                    {
                        error = "An unexpected error occurred. Please try again later.",
                        exception = ex.Message,
                        path = context.Request.Path
                    };

                    var errorJson = JsonSerializer.Serialize(errorResponse);
                    await context.Response.WriteAsync(errorJson);
                }
                else
                {
                    _logger.LogWarning("Unable to write error response, response already started.");
                }
            }
        }

    }
}
