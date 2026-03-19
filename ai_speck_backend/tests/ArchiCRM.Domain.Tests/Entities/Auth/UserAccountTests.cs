using FluentAssertions;
using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Interfaces;

namespace ArchiCRM.Domain.Tests.Entities.Auth;

public class UserAccountTests
{
    [Fact]
    public void Constructor_NewInstance_LoginDefaultsToEmpty()
    {
        var user = new UserAccount();

        user.Login.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_PasswordHashDefaultsToEmpty()
    {
        var user = new UserAccount();

        user.PasswordHash.Should().Be(string.Empty);
    }

    [Fact]
    public void Constructor_NewInstance_IsActiveDefaultsToTrue()
    {
        var user = new UserAccount();

        user.IsActive.Should().BeTrue();
    }

    [Fact]
    public void Constructor_NewInstance_RolesDefaultsToEmptyList()
    {
        var user = new UserAccount();

        user.Roles.Should().NotBeNull();
        user.Roles.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_NewInstance_NullablePropertiesDefaultToNull()
    {
        var user = new UserAccount();

        user.Email.Should().BeNull();
        user.LastLogin.Should().BeNull();
        user.RefreshToken.Should().BeNull();
        user.RefreshTokenExpires.Should().BeNull();
        user.CreatedBy.Should().BeNull();
        user.UpdatedBy.Should().BeNull();
    }

    [Fact]
    public void UserAccount_ImplementsIAuditableEntity()
    {
        var user = new UserAccount();

        user.Should().BeAssignableTo<IAuditableEntity>();
    }

    [Fact]
    public void Properties_SetValues_ReturnsCorrectValues()
    {
        var now = DateTime.UtcNow;
        var user = new UserAccount
        {
            Id = 42,
            TenantId = 1,
            Login = "admin",
            Email = "admin@test.com",
            PasswordHash = "hashed_password",
            IsActive = false,
            LastLogin = now,
            RefreshToken = "refresh_token_value",
            RefreshTokenExpires = now.AddDays(7),
            CreatedAt = now,
            CreatedBy = 10,
            UpdatedAt = now,
            UpdatedBy = 11
        };

        user.Id.Should().Be(42);
        user.TenantId.Should().Be(1);
        user.Login.Should().Be("admin");
        user.Email.Should().Be("admin@test.com");
        user.PasswordHash.Should().Be("hashed_password");
        user.IsActive.Should().BeFalse();
        user.LastLogin.Should().Be(now);
        user.RefreshToken.Should().Be("refresh_token_value");
        user.RefreshTokenExpires.Should().Be(now.AddDays(7));
        user.CreatedAt.Should().Be(now);
        user.CreatedBy.Should().Be(10);
        user.UpdatedAt.Should().Be(now);
        user.UpdatedBy.Should().Be(11);
    }

    [Fact]
    public void Roles_AddRole_ContainsAddedRole()
    {
        var user = new UserAccount();
        var role = new Role { Id = 1, Name = "Администратор", Code = "admin" };

        user.Roles.Add(role);

        user.Roles.Should().ContainSingle();
        user.Roles[0].Code.Should().Be("admin");
    }
}
