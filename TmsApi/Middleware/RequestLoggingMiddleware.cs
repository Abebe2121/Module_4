using System.Diagnostics;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // 1. Generate a short, unique ID for this request
        var correlationId = Guid.NewGuid().ToString("N")[..8];

        // 2. Stamp it on the response BEFORE calling next
        //    (once downstream writes the response, headers are locked)
        context.Response.Headers["X-Correlation-Id"] = correlationId;

        // 3. Start timing
        var sw = Stopwatch.StartNew();

        // 4. Log the incoming request
        _logger.LogInformation(
            "[{CorrelationId}] → {Method} {Path}",
            correlationId,
            context.Request.Method,
            context.Request.Path);

        // 5. Hand off to the rest of the pipeline
        await _next(context);

        // 6. Response is back — log status + elapsed time
        sw.Stop();
        _logger.LogInformation(
            "[{CorrelationId}] ← {StatusCode} in {ElapsedMs}ms",
            correlationId,
            context.Response.StatusCode,
            sw.ElapsedMilliseconds);
    }
}