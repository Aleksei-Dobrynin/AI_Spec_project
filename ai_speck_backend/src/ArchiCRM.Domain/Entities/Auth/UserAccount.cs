using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Auth;

/// <summary>
/// auth_user_account — учётная запись пользователя.
/// Связь с сотрудником: org_employee.user_account_id → auth_user_account.id (обратная FK).
/// </summary>
public class UserAccount : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime? LastLogin { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpires { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    // Navigation
    public List<Role> Roles { get; set; } = new();
}
