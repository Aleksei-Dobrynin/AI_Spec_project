namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// PUT /api/users/{id} — обновление пользователя.
/// roles — массив кодов ролей: ["admin", "manager"]
/// </summary>
public class UserUpdateDto
{
    public string? Login { get; set; }
    public string? Email { get; set; }
    public bool? IsActive { get; set; }
    public int? EmployeeId { get; set; }
    public string[]? Roles { get; set; }
}
