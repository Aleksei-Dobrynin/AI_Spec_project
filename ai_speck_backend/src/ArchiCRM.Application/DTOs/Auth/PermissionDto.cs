namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// GET /api/roles/permissions — разрешение.
/// </summary>
public class PermissionDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;       // "objects.read"
    public string Resource { get; set; } = string.Empty;   // "objects"
    public string Action { get; set; } = string.Empty;     // "read"
    public string? Description { get; set; }
}
