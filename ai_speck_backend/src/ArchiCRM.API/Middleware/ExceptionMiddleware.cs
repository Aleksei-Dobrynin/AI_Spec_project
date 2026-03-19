using System.Diagnostics;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Domain.Exceptions;
using FluentValidation;

namespace ArchiCRM.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;

            var (statusCode, response) = ex switch
            {
                ValidationException ve => (400, new ErrorResponse(
                    "VALIDATION_ERROR", "Ошибка валидации",
                    ve.Errors.GroupBy(e => e.PropertyName)
                      .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))
                    { TraceId = traceId }),

                EntityNotFoundException enf => (404, new ErrorResponse(enf.Code, enf.Message) { TraceId = traceId }),
                ForbiddenException fe => (403, new ErrorResponse(fe.Code, fe.Message) { TraceId = traceId }),
                ConflictException ce => (409, new ErrorResponse(ce.Code, ce.Message) { TraceId = traceId }),
                DomainException de => (de.Code == "INVALID_CREDENTIALS" || de.Code == "TOKEN_EXPIRED" ? 401 : 422,
                    new ErrorResponse(de.Code, de.Message) { TraceId = traceId }),

                _ => (500, new ErrorResponse("INTERNAL_ERROR", "Внутренняя ошибка сервера") { TraceId = traceId })
            };

            _logger.LogError(ex, "Exception caught. Status: {StatusCode}, TraceId: {TraceId}", statusCode, traceId);

            if (!context.Response.HasStarted)
            {
                try
                {
                    context.Response.StatusCode = statusCode;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(response);
                }
                catch (ObjectDisposedException)
                {
                    _logger.LogWarning("Response stream disposed before error could be written.");
                }
            }
            else
            {
                _logger.LogWarning("Response has already started. Cannot write error response.");
            }
        }
    }
}
