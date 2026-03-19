namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// POST /api/users — создание пользователя.
/// roles — массив кодов ролей: ["admin", "manager"]
/// </summary>
public class UserCreateDto
{
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Password { get; set; } = string.Empty;
    public string[] Roles { get; set; } = [];
    public int? EmployeeId { get; set; }
    public bool IsActive { get; set; } = true;
}
