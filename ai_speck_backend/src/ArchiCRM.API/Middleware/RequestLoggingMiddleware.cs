using System.Diagnostics;
using ArchiCRM.Infrastructure.Monitoring;

namespace ArchiCRM.API.Middleware;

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
        var sw = Stopwatch.StartNew();
        await _next(context);
        sw.Stop();

        var method = context.Request.Method;
        var path = context.Request.Path.Value ?? "/";
        var statusCode = context.Response.StatusCode.ToString();
        var userId = context.User.FindFirst("sub")?.Value ?? "anonymous";

        // Prometheus metrics
        MetricsConfig.RequestCounter.WithLabels(method, path, statusCode).Inc();
        MetricsConfig.RequestDuration.WithLabels(method, path).Observe(sw.Elapsed.TotalSeconds);

        _logger.LogInformation(
            "{Method} {Path} → {StatusCode} ({Duration}ms) [User: {UserId}]",
            method,
            path,
            context.Response.StatusCode,
            sw.ElapsedMilliseconds,
            userId);
    }
}
