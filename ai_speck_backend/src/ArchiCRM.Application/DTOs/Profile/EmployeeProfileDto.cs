namespace ArchiCRM.Application.DTOs.Profile;

public class EmployeeProfileDto
{
    public int UserId { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? FullName { get; set; }
    public string? Phone { get; set; }
    public string? Department { get; set; }
    public string? Position { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? HireDate { get; set; }
    public string[] Specializations { get; set; } = [];
    public string[] Roles { get; set; } = [];
}

public class ProfileUpdateDto
{
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class ChangePasswordDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}
