namespace ArchiCRM.Domain.Entities.Auth;

/// <summary>
/// auth_role — роль пользователя.
/// code = "admin" | "manager" | "architect" | "office" | "sales"
/// name = русское отображаемое имя ("Администратор", "Руководитель", ...)
/// </summary>
public class Role
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Color { get; set; }
    public bool IsSystem { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public List<Permission> Permissions { get; set; } = new();
}
