using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Generate a short correlation ID
        string correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. Set the header BEFORE calling next (as required on Page 8)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 3. Log entry
        _logger.LogInformation("START: {Method} {Path} [ID: {CorrelationId}]", 
            context.Request.Method, context.Request.Path, correlationId);

        var stopwatch = Stopwatch.StartNew();

        // 4. Pass control to the next middleware
        await _next(context);

        stopwatch.Stop();

        // 5. Log exit
        _logger.LogInformation("END: {Method} {Path} returns {Status} in {Elapsed}ms [ID: {CorrelationId}]", 
            context.Request.Method, context.Request.Path, context.Response.StatusCode, 
            stopwatch.ElapsedMilliseconds, correlationId);
    }
}