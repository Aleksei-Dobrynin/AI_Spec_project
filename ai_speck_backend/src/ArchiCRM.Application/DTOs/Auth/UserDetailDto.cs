namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// GET /api/auth/me и GET /api/users/{id}
/// </summary>
public class UserDetailDto
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string[] Roles { get; set; } = [];
    public string[] Permissions { get; set; } = [];
    public int? EmployeeId { get; set; }
    public string? FullName { get; set; }
}
