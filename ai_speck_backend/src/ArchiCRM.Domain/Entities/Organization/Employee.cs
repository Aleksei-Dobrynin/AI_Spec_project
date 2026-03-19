using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Entities.Organization;

/// <summary>
/// org_employee — сотрудник.
/// user_account_id → auth_user_account.id (обратная FK: Employee ссылается на User).
/// </summary>
public class Employee : IAuditableEntity
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int CompanyId { get; set; }
    public int? DepartmentId { get; set; }
    public int PositionId { get; set; }
    public int? UserAccountId { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public DateTime? DismissDate { get; set; }
    public bool IsActive { get; set; } = true;
    public int? IdPhoto { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }

    public string FullName => $"{LastName} {FirstName} {MiddleName}".TrimEnd();
}
