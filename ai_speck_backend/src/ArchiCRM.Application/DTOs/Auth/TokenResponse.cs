namespace ArchiCRM.Application.DTOs.Auth;

/// <summary>
/// Ответ POST /api/auth/login — включает user + employee для AuthStore фронтенда.
/// </summary>
public class TokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public UserInfo User { get; set; } = null!;
    public EmployeeInfo? Employee { get; set; }
}

public class UserInfo
{
    public int Id { get; set; }
    public string Login { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string[] Roles { get; set; } = [];
    public int? EmployeeId { get; set; }
}

public class EmployeeInfo
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string? Position { get; set; }
    public string? AvatarUrl { get; set; }
}

/// <summary>
/// Ответ POST /api/auth/refresh — только токены, без user/employee.
/// </summary>
public class RefreshResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
