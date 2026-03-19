using System.Text;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.API.Middleware;

public class AuditMiddleware
{
    private readonly RequestDelegate _next;
    private static readonly HashSet<string> SkipPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/auth/login", "/api/auth/refresh", "/api/auth/logout",
        "/api/notifications/read-all", "/metrics", "/swagger"
    };

    public AuditMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAuditService auditService)
    {
        var method = context.Request.Method;

        if (method != "POST" && method != "PUT" && method != "DELETE")
        {
            await _next(context);
            return;
        }

        var path = context.Request.Path.Value ?? "";
        if (SkipPaths.Any(s => path.StartsWith(s, StringComparison.OrdinalIgnoreCase)))
        {
            await _next(context);
            return;
        }

        // Read request body
        context.Request.EnableBuffering();
        string? requestBody = null;
        if (method is "POST" or "PUT")
        {
            using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
            requestBody = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;
        }

        // Capture response body
        var originalBody = context.Response.Body;
        using var responseStream = new MemoryStream();
        context.Response.Body = responseStream;

        await _next(context);

        responseStream.Position = 0;
        await responseStream.CopyToAsync(originalBody);
        context.Response.Body = originalBody;

        // Only audit successful mutations
        if (context.Response.StatusCode >= 200 && context.Response.StatusCode < 300)
        {
            try
            {
                var action = method switch
                {
                    "POST" => "create",
                    "PUT" => "update",
                    "DELETE" => "delete",
                    _ => method.ToLower()
                };

                var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
                var entityTable = segments.Length >= 2 ? segments[1] : "unknown";

                var entityId = 0;
                if (segments.Length >= 3 && int.TryParse(segments[^1], out var parsedId))
                    entityId = parsedId;
                else if (method == "POST")
                {
                    responseStream.Position = 0;
                    using var respReader = new StreamReader(responseStream);
                    var respBody = await respReader.ReadToEndAsync();
                    try
                    {
                        using var doc = JsonDocument.Parse(respBody);
                        if (doc.RootElement.TryGetProperty("id", out var idProp))
                            entityId = idProp.GetInt32();
                    }
                    catch { }
                }

                var userId = int.TryParse(context.User.FindFirst("sub")?.Value, out var uid) ? uid : (int?)null;

                await auditService.Log(new AuditEntry
                {
                    UserId = userId,
                    TenantId = 1,
                    Action = action,
                    EntityTable = entityTable,
                    EntityId = entityId,
                    NewValues = method != "DELETE" ? requestBody : null,
                    IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                    UserAgent = context.Request.Headers.UserAgent.FirstOrDefault()
                });
            }
            catch (Exception)
            {
                // Don't fail the request if audit logging fails
            }
        }
    }
}
