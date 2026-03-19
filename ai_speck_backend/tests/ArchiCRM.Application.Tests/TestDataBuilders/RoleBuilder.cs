using ArchiCRM.Domain.Entities.Auth;

namespace ArchiCRM.Application.Tests.TestDataBuilders;

/// <summary>
/// Builder pattern for Role entity used in unit tests.
/// </summary>
public class RoleBuilder
{
    private int _id = 1;
    private int _tenantId = 1;
    private string _name = "Администратор";
    private string _code = "admin";
    private string? _description = "Полный доступ к системе";
    private string? _color = "#FF0000";
    private bool _isSystem = true;
    private bool _isActive = true;
    private DateTime _createdAt = DateTime.UtcNow;
    private DateTime _updatedAt = DateTime.UtcNow;
    private List<Permission> _permissions = new();

    public RoleBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public RoleBuilder WithTenantId(int tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public RoleBuilder WithName(string name)
    {
        _name = name;
        return this;
    }

    public RoleBuilder WithCode(string code)
    {
        _code = code;
        return this;
    }

    public RoleBuilder WithDescription(string? description)
    {
        _description = description;
        return this;
    }

    public RoleBuilder WithColor(string? color)
    {
        _color = color;
        return this;
    }

    public RoleBuilder WithIsSystem(bool isSystem)
    {
        _isSystem = isSystem;
        return this;
    }

    public RoleBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public RoleBuilder WithPermissions(List<Permission> permissions)
    {
        _permissions = permissions;
        return this;
    }

    public RoleBuilder WithPermission(Permission permission)
    {
        _permissions.Add(permission);
        return this;
    }

    public Role Build() => new()
    {
        Id = _id,
        TenantId = _tenantId,
        Name = _name,
        Code = _code,
        Description = _description,
        Color = _color,
        IsSystem = _isSystem,
        IsActive = _isActive,
        CreatedAt = _createdAt,
        UpdatedAt = _updatedAt,
        Permissions = _permissions
    };

    /// <summary>
    /// Creates a standard admin role with common permissions.
    /// </summary>
    public static RoleBuilder Admin() => new RoleBuilder()
        .WithId(1)
        .WithCode("admin")
        .WithName("Администратор")
        .WithColor("#FF0000")
        .WithIsSystem(true);

    /// <summary>
    /// Creates a standard manager role with common permissions.
    /// </summary>
    public static RoleBuilder Manager() => new RoleBuilder()
        .WithId(2)
        .WithCode("manager")
        .WithName("Руководитель")
        .WithColor("#00FF00")
        .WithIsSystem(false);
}
