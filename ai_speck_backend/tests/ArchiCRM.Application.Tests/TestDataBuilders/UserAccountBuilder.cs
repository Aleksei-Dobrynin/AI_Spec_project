using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Application.Tests.TestDataBuilders;

/// <summary>
/// Builder pattern for UserAccount entity used in unit tests.
/// </summary>
public class UserAccountBuilder
{
    private int _id = 1;
    private int _tenantId = 1;
    private string _login = "testuser";
    private string? _email = "test@example.com";
    private string _passwordHash = "hashed_password";
    private bool _isActive = true;
    private DateTime? _lastLogin;
    private string? _refreshToken;
    private DateTime? _refreshTokenExpires;
    private DateTime _createdAt = DateTime.UtcNow;
    private int? _createdBy;
    private DateTime _updatedAt = DateTime.UtcNow;
    private int? _updatedBy;
    private List<Role> _roles = new();

    public UserAccountBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public UserAccountBuilder WithTenantId(int tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public UserAccountBuilder WithLogin(string login)
    {
        _login = login;
        return this;
    }

    public UserAccountBuilder WithEmail(string? email)
    {
        _email = email;
        return this;
    }

    public UserAccountBuilder WithPasswordHash(string passwordHash)
    {
        _passwordHash = passwordHash;
        return this;
    }

    public UserAccountBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public UserAccountBuilder WithLastLogin(DateTime? lastLogin)
    {
        _lastLogin = lastLogin;
        return this;
    }

    public UserAccountBuilder WithRefreshToken(string? refreshToken)
    {
        _refreshToken = refreshToken;
        return this;
    }

    public UserAccountBuilder WithRefreshTokenExpires(DateTime? refreshTokenExpires)
    {
        _refreshTokenExpires = refreshTokenExpires;
        return this;
    }

    public UserAccountBuilder WithCreatedAt(DateTime createdAt)
    {
        _createdAt = createdAt;
        return this;
    }

    public UserAccountBuilder WithCreatedBy(int? createdBy)
    {
        _createdBy = createdBy;
        return this;
    }

    public UserAccountBuilder WithUpdatedAt(DateTime updatedAt)
    {
        _updatedAt = updatedAt;
        return this;
    }

    public UserAccountBuilder WithUpdatedBy(int? updatedBy)
    {
        _updatedBy = updatedBy;
        return this;
    }

    public UserAccountBuilder WithRoles(List<Role> roles)
    {
        _roles = roles;
        return this;
    }

    public UserAccountBuilder WithRole(Role role)
    {
        _roles.Add(role);
        return this;
    }

    public UserAccount Build() => new()
    {
        Id = _id,
        TenantId = _tenantId,
        Login = _login,
        Email = _email,
        PasswordHash = _passwordHash,
        IsActive = _isActive,
        LastLogin = _lastLogin,
        RefreshToken = _refreshToken,
        RefreshTokenExpires = _refreshTokenExpires,
        CreatedAt = _createdAt,
        CreatedBy = _createdBy,
        UpdatedAt = _updatedAt,
        UpdatedBy = _updatedBy,
        Roles = _roles
    };
}
