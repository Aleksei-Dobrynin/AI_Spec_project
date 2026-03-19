namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// GET /api/users — строка списка пользователей.
/// </summary>
public class UserListDto
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public bool IsActive { get; set; }
    public string[] Roles { get; set; } = [];
    public int? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
