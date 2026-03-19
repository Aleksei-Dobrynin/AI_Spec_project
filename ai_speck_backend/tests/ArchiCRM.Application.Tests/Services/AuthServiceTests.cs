using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Application.Tests.TestDataBuilders;
using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Entities.Organization;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class AuthServiceTests
{
    private const int TenantId = 1;

    private readonly IAuthRepository _authRepo;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly AuthService _sut;

    public AuthServiceTests()
    {
        _authRepo = Substitute.For<IAuthRepository>();
        _jwtGenerator = Substitute.For<IJwtTokenGenerator>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _sut = new AuthService(_authRepo, _jwtGenerator, _passwordHasher);
    }

    // ── Helper methods ─────────────────────────────────────────────────────

    private static Permission CreatePermission(string code, string resource, string action) => new()
    {
        Id = 1,
        Code = code,
        Resource = resource,
        Action = action,
        Name = code,
        Description = null
    };

    private UserAccount CreateActiveUserWithRoles()
    {
        var permission = CreatePermission("objects.read", "objects", "read");
        var role = new RoleBuilder()
            .WithId(1)
            .WithCode("admin")
            .WithName("Администратор")
            .WithPermissions(new List<Permission> { permission })
            .Build();

        return new UserAccountBuilder()
            .WithId(1)
            .WithLogin("admin")
            .WithEmail("admin@test.com")
            .WithPasswordHash("hashed_pw")
            .WithIsActive(true)
            .WithRoles(new List<Role> { role })
            .Build();
    }

    private void SetupJwtGenerator()
    {
        _jwtGenerator
            .GenerateAccessToken(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string[]>(), Arg.Any<string[]>())
            .Returns(("jwt_access_token", 3600));
    }

    // ── Login tests ────────────────────────────────────────────────────────

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTokenResponse()
    {
        // Arrange
        var user = CreateActiveUserWithRoles();
        var loginDto = new LoginDto { Login = "admin", Password = "Secret123" };

        _authRepo.GetByLogin("admin", TenantId).Returns(user);
        _passwordHasher.Verify("Secret123", "hashed_pw").Returns(true);
        SetupJwtGenerator();
        _authRepo.GetEmployeeByUserId(user.Id, TenantId).ReturnsNull();

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("jwt_access_token");
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.ExpiresIn.Should().Be(3600);
        result.User.Should().NotBeNull();
        result.User.Id.Should().Be(user.Id);
        result.User.Login.Should().Be("admin");
        result.User.Email.Should().Be("admin@test.com");
        result.User.Roles.Should().Contain("admin");
        result.Employee.Should().BeNull();

        await _authRepo.Received(1).UpdateLastLogin(user.Id);
        await _authRepo.Received(1).UpdateRefreshToken(user.Id, Arg.Any<string>(), Arg.Any<DateTime>());
    }

    [Fact]
    public async Task Login_UserNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var loginDto = new LoginDto { Login = "nonexistent", Password = "Secret123" };
        _authRepo.GetByLogin("nonexistent", TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Login(loginDto);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task Login_WrongPassword_ThrowsDomainException()
    {
        // Arrange
        var user = CreateActiveUserWithRoles();
        var loginDto = new LoginDto { Login = "admin", Password = "WrongPass" };

        _authRepo.GetByLogin("admin", TenantId).Returns(user);
        _passwordHasher.Verify("WrongPass", "hashed_pw").Returns(false);

        // Act
        var act = () => _sut.Login(loginDto);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_CREDENTIALS");
    }

    [Fact]
    public async Task Login_InactiveUser_ThrowsForbiddenException()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithIsActive(false)
            .WithLogin("disabled_user")
            .WithPasswordHash("hashed_pw")
            .WithRoles(new List<Role>())
            .Build();

        var loginDto = new LoginDto { Login = "disabled_user", Password = "Secret123" };
        _authRepo.GetByLogin("disabled_user", TenantId).Returns(user);

        // Act
        var act = () => _sut.Login(loginDto);

        // Assert
        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task Login_UserWithLinkedEmployee_ReturnsEmployeeInfo()
    {
        // Arrange
        var user = CreateActiveUserWithRoles();
        var loginDto = new LoginDto { Login = "admin", Password = "Secret123" };

        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithUserAccountId(user.Id)
            .WithLastName("Иванов")
            .WithFirstName("Иван")
            .WithMiddleName("Иванович")
            .WithPositionId(5)
            .Build();

        _authRepo.GetByLogin("admin", TenantId).Returns(user);
        _passwordHasher.Verify("Secret123", "hashed_pw").Returns(true);
        SetupJwtGenerator();
        _authRepo.GetEmployeeByUserId(user.Id, TenantId).Returns(employee);
        _authRepo.GetPositionName(5, TenantId).Returns("Архитектор");

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        result.Employee.Should().NotBeNull();
        result.Employee!.Id.Should().Be(10);
        result.Employee.FirstName.Should().Be("Иван");
        result.Employee.LastName.Should().Be("Иванов");
        result.Employee.MiddleName.Should().Be("Иванович");
        result.Employee.Position.Should().Be("Архитектор");
        result.Employee.AvatarUrl.Should().BeNull();
        result.User.EmployeeId.Should().Be(10);
    }

    [Fact]
    public async Task Login_EmployeeWithZeroPositionId_DoesNotFetchPositionName()
    {
        // Arrange
        var user = CreateActiveUserWithRoles();
        var loginDto = new LoginDto { Login = "admin", Password = "Secret123" };

        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithPositionId(0)
            .Build();

        _authRepo.GetByLogin("admin", TenantId).Returns(user);
        _passwordHasher.Verify("Secret123", "hashed_pw").Returns(true);
        SetupJwtGenerator();
        _authRepo.GetEmployeeByUserId(user.Id, TenantId).Returns(employee);

        // Act
        var result = await _sut.Login(loginDto);

        // Assert
        result.Employee.Should().NotBeNull();
        result.Employee!.Position.Should().BeNull();
        await _authRepo.DidNotReceive().GetPositionName(Arg.Any<int>(), Arg.Any<int>());
    }

    // ── Refresh tests ──────────────────────────────────────────────────────

    [Fact]
    public async Task Refresh_ValidToken_ReturnsNewTokens()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithId(1)
            .WithLogin("admin")
            .WithRefreshToken("valid_refresh_token")
            .WithRefreshTokenExpires(DateTime.UtcNow.AddDays(5))
            .WithRoles(new List<Role>
            {
                new RoleBuilder()
                    .WithCode("admin")
                    .WithPermissions(new List<Permission>
                    {
                        CreatePermission("objects.read", "objects", "read")
                    })
                    .Build()
            })
            .Build();

        _authRepo.GetByRefreshToken("valid_refresh_token").Returns(user);
        _jwtGenerator
            .GenerateAccessToken(user.Id, user.Login, Arg.Any<string[]>(), Arg.Any<string[]>())
            .Returns(("new_access_token", 3600));

        // Act
        var result = await _sut.Refresh("valid_refresh_token");

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().Be("new_access_token");
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBe("valid_refresh_token");

        await _authRepo.Received(1).UpdateRefreshToken(user.Id, Arg.Any<string>(), Arg.Any<DateTime>());
    }

    [Fact]
    public async Task Refresh_ExpiredToken_ThrowsDomainException()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithId(1)
            .WithRefreshToken("expired_token")
            .WithRefreshTokenExpires(DateTime.UtcNow.AddDays(-1))
            .WithRoles(new List<Role>())
            .Build();

        _authRepo.GetByRefreshToken("expired_token").Returns(user);

        // Act
        var act = () => _sut.Refresh("expired_token");

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("TOKEN_EXPIRED");
    }

    [Fact]
    public async Task Refresh_InvalidToken_ThrowsDomainException()
    {
        // Arrange
        _authRepo.GetByRefreshToken("unknown_token").ReturnsNull();

        // Act
        var act = () => _sut.Refresh("unknown_token");

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("TOKEN_EXPIRED");
    }

    // ── Logout tests ───────────────────────────────────────────────────────

    [Fact]
    public async Task Logout_ValidUserId_ClearsRefreshToken()
    {
        // Arrange
        var userId = 1;

        // Act
        await _sut.Logout(userId);

        // Assert
        await _authRepo.Received(1).UpdateRefreshToken(userId, null, null);
    }

    // ── GetCurrentUser tests ───────────────────────────────────────────────

    [Fact]
    public async Task GetCurrentUser_ValidId_ReturnsUserDetail()
    {
        // Arrange
        var permission = CreatePermission("objects.read", "objects", "read");
        var role = new RoleBuilder()
            .WithCode("admin")
            .WithPermissions(new List<Permission> { permission })
            .Build();

        var user = new UserAccountBuilder()
            .WithId(1)
            .WithLogin("admin")
            .WithEmail("admin@test.com")
            .WithRoles(new List<Role> { role })
            .Build();

        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithLastName("Иванов")
            .WithFirstName("Иван")
            .WithMiddleName("Иванович")
            .Build();

        _authRepo.GetById(1).Returns(user);
        _authRepo.GetEmployeeByUserId(1, TenantId).Returns(employee);

        // Act
        var result = await _sut.GetCurrentUser(1);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Login.Should().Be("admin");
        result.Email.Should().Be("admin@test.com");
        result.EmployeeId.Should().Be(10);
        result.Roles.Should().Contain("admin");
        result.Permissions.Should().Contain("objects.read");
        result.FullName.Should().Be("Иванов Иван Иванович");
    }

    [Fact]
    public async Task GetCurrentUser_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _authRepo.GetById(999).ReturnsNull();

        // Act
        var act = () => _sut.GetCurrentUser(999);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task GetCurrentUser_NoLinkedEmployee_ReturnsNullEmployeeFields()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithId(1)
            .WithLogin("admin")
            .WithRoles(new List<Role>())
            .Build();

        _authRepo.GetById(1).Returns(user);
        _authRepo.GetEmployeeByUserId(1, TenantId).ReturnsNull();

        // Act
        var result = await _sut.GetCurrentUser(1);

        // Assert
        result.EmployeeId.Should().BeNull();
        result.FullName.Should().BeNull();
    }
}
