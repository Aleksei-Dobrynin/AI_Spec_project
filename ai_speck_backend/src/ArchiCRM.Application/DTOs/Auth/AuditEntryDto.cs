namespace ArchiCRM.Application.DTOs.Auth;

public class AuditEntryDto
{
    public long Id { get; set; }
    public int? UserId { get; set; }
    public string? UserLogin { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityTable { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public object? OldValues { get; set; }
    public object? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// Параметры для вставки записи аудита.
/// </summary>
public class AuditEntry
{
    public int TenantId { get; set; } = 1;
    public int? UserId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string EntityTable { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}

public class AuditFilterDto
{
    public string? Action { get; set; }
    public string? EntityTable { get; set; }
    public int? UserId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}
