namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// GET /api/roles — роль с permissions.
/// name = code (admin, manager, ...), label = русское имя.
/// </summary>
public class RoleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;       // code: "admin"
    public string Label { get; set; } = string.Empty;      // "Администратор"
    public string? Color { get; set; }
    public bool IsSystem { get; set; }
    public string[] Permissions { get; set; } = [];         // ["objects.read", "objects.create", ...]
}

public class RolePermissionsUpdateDto
{
    public int[] PermissionIds { get; set; } = [];
}
