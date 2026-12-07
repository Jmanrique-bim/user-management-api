namespace BackendDevModule2.Extensions;

public static class WebApplicationExtensions
{
    /// <summary>Middleware pipeline. Order matters: the exception handler must be first to catch everything after it.</summary>
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            // Bad client input (malformed JSON, etc.) -> its own 4xx; anything else -> 500.
            StatusCodeSelector = ex => ex is BadHttpRequestException bad ? bad.StatusCode : StatusCodes.Status500InternalServerError,
        });
        app.UseStatusCodePages(); // ProblemDetails body for bare 401/404 responses
        app.UseHttpLogging();
        app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseAuthorization();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi(); // /openapi/v1.json
            app.UseSwaggerUI(o => o.SwaggerEndpoint("/openapi/v1.json", "User Management API v1")); // /swagger
        }

        return app;
    }
}
