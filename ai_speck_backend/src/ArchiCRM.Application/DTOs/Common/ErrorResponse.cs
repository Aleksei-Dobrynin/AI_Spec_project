namespace ArchiCRM.Application.DTOs.Common;

public class ErrorResponse
{
    public string Code { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Dictionary<string, string[]>? Errors { get; set; }
    public string? TraceId { get; set; }

    public ErrorResponse() { }

    public ErrorResponse(string code, string message, Dictionary<string, string[]>? errors = null)
    {
        Code = code;
        Message = message;
        Errors = errors;
    }
}
