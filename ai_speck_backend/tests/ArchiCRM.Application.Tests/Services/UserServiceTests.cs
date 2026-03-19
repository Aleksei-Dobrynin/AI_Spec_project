using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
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

public class UserServiceTests
{
    private const int TenantId = 1;

    private readonly IUserRepository _userRepo;
    private readonly IAuthRepository _authRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _userRepo = Substitute.For<IUserRepository>();
        _authRepo = Substitute.For<IAuthRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _sut = new UserService(_userRepo, _authRepo, _passwordHasher);
    }

    // ── Helper methods ─────────────────────────────────────────────────────

    private UserAccount CreateUserWithRoles(int id = 1, string login = "testuser", string? email = "test@example.com")
    {
        var permission = new Permission
        {
            Id = 1,
            Code = "objects.read",
            Resource = "objects",
            Action = "read",
            Name = "objects.read"
        };

        var role = new RoleBuilder()
            .WithId(1)
            .WithCode("admin")
            .WithName("Администратор")
            .WithPermissions(new List<Permission> { permission })
            .Build();

        return new UserAccountBuilder()
            .WithId(id)
            .WithLogin(login)
            .WithEmail(email)
            .WithIsActive(true)
            .WithRoles(new List<Role> { role })
            .Build();
    }

    /// <summary>
    /// Sets up mocks needed for GetById (which is called internally by Create/Update to return the result).
    /// </summary>
    private void SetupGetByIdMocks(UserAccount user, Employee? employee = null)
    {
        _authRepo.GetById(user.Id).Returns(user);
        _authRepo.GetEmployeeByUserId(user.Id, TenantId).Returns(employee);
    }

    // ── GetList tests ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_ReturnsPagedResponse()
    {
        // Arrange
        var request = new PagedRequest { Page = 1, PageSize = 10 };
        var expected = new PagedResponse<UserListDto>
        {
            Items = new List<UserListDto>
            {
                new() { Id = 1, Login = "admin", IsActive = true, Roles = new[] { "admin" } },
                new() { Id = 2, Login = "manager", IsActive = true, Roles = new[] { "manager" } }
            },
            Total = 2,
            Page = 1,
            PageSize = 10
        };

        _userRepo.GetList(request, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(request);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    // ── GetById tests ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Found_ReturnsUserDetail()
    {
        // Arrange
        var user = CreateUserWithRoles();
        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithLastName("Иванов")
            .WithFirstName("Иван")
            .WithMiddleName("Иванович")
            .Build();

        _authRepo.GetById(1).Returns(user);
        _authRepo.GetEmployeeByUserId(1, TenantId).Returns(employee);

        // Act
        var result = await _sut.GetById(1);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Login.Should().Be("testuser");
        result.Email.Should().Be("test@example.com");
        result.EmployeeId.Should().Be(10);
        result.Roles.Should().Contain("admin");
        result.Permissions.Should().Contain("objects.read");
        result.FullName.Should().Be("Иванов Иван Иванович");
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _authRepo.GetById(999).ReturnsNull();

        // Act
        var act = () => _sut.GetById(999);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── Create tests ───────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Valid_CreatesUserAndReturnsDetail()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "newuser",
            Email = "new@test.com",
            Password = "Secret123",
            Roles = new[] { "admin" },
            EmployeeId = null,
            IsActive = true
        };

        _userRepo.LoginExists("newuser", null, TenantId).Returns(false);
        _passwordHasher.Hash("Secret123").Returns("hashed_Secret123");
        _userRepo.Create("newuser", "new@test.com", "hashed_Secret123", true, TenantId).Returns(5);
        _userRepo.GetRolesByCodes(Arg.Any<string[]>(), TenantId)
            .Returns(new List<(int Id, string Code)> { (1, "admin") });

        // Setup GetById (called internally after Create)
        var createdUser = CreateUserWithRoles(id: 5, login: "newuser", email: "new@test.com");
        SetupGetByIdMocks(createdUser);

        // Act
        var result = await _sut.Create(dto);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(5);
        result.Login.Should().Be("newuser");

        await _userRepo.Received(1).Create("newuser", "new@test.com", "hashed_Secret123", true, TenantId);
        await _userRepo.Received(1).SetRoles(5, Arg.Is<int[]>(ids => ids.Contains(1)), TenantId);
    }

    [Fact]
    public async Task Create_DuplicateLogin_ThrowsDomainException()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "existing_user",
            Password = "Secret123",
            Roles = Array.Empty<string>()
        };

        _userRepo.LoginExists("existing_user", null, TenantId).Returns(true);

        // Act
        var act = () => _sut.Create(dto);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("LOGIN_EXISTS");
    }

    [Fact]
    public async Task Create_HashesPassword()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "newuser",
            Password = "MySecret",
            Roles = Array.Empty<string>()
        };

        _userRepo.LoginExists("newuser", null, TenantId).Returns(false);
        _passwordHasher.Hash("MySecret").Returns("hashed_MySecret");
        _userRepo.Create("newuser", Arg.Any<string?>(), "hashed_MySecret", Arg.Any<bool>(), TenantId).Returns(5);

        var createdUser = CreateUserWithRoles(id: 5, login: "newuser");
        SetupGetByIdMocks(createdUser);

        // Act
        await _sut.Create(dto);

        // Assert
        _passwordHasher.Received(1).Hash("MySecret");
        await _userRepo.Received(1).Create("newuser", Arg.Any<string?>(), "hashed_MySecret", Arg.Any<bool>(), TenantId);
    }

    [Fact]
    public async Task Create_BindsEmployee()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "newuser",
            Password = "Secret123",
            Roles = Array.Empty<string>(),
            EmployeeId = 42
        };

        _userRepo.LoginExists("newuser", null, TenantId).Returns(false);
        _passwordHasher.Hash("Secret123").Returns("hashed");
        _userRepo.Create("newuser", Arg.Any<string?>(), "hashed", Arg.Any<bool>(), TenantId).Returns(5);

        var createdUser = CreateUserWithRoles(id: 5, login: "newuser");
        SetupGetByIdMocks(createdUser);

        // Act
        await _sut.Create(dto);

        // Assert
        await _userRepo.Received(1).BindEmployee(42, 5, TenantId);
    }

    [Fact]
    public async Task Create_SetsRoles()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "newuser",
            Password = "Secret123",
            Roles = new[] { "admin", "manager" },
            IsActive = true
        };

        _userRepo.LoginExists("newuser", null, TenantId).Returns(false);
        _passwordHasher.Hash("Secret123").Returns("hashed");
        _userRepo.Create("newuser", Arg.Any<string?>(), "hashed", true, TenantId).Returns(5);
        _userRepo.GetRolesByCodes(Arg.Any<string[]>(), TenantId)
            .Returns(new List<(int Id, string Code)> { (1, "admin"), (2, "manager") });

        var createdUser = CreateUserWithRoles(id: 5, login: "newuser");
        SetupGetByIdMocks(createdUser);

        // Act
        await _sut.Create(dto);

        // Assert
        await _userRepo.Received(1).SetRoles(5, Arg.Is<int[]>(ids => ids.Length == 2 && ids.Contains(1) && ids.Contains(2)), TenantId);
    }

    [Fact]
    public async Task Create_EmptyRoles_DoesNotCallSetRoles()
    {
        // Arrange
        var dto = new UserCreateDto
        {
            Login = "newuser",
            Password = "Secret123",
            Roles = Array.Empty<string>()
        };

        _userRepo.LoginExists("newuser", null, TenantId).Returns(false);
        _passwordHasher.Hash("Secret123").Returns("hashed");
        _userRepo.Create("newuser", Arg.Any<string?>(), "hashed", Arg.Any<bool>(), TenantId).Returns(5);

        var createdUser = CreateUserWithRoles(id: 5, login: "newuser");
        SetupGetByIdMocks(createdUser);

        // Act
        await _sut.Create(dto);

        // Assert
        await _userRepo.DidNotReceive().SetRoles(Arg.Any<int>(), Arg.Any<int[]>(), Arg.Any<int>());
    }

    // ── Update tests ───────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Valid_UpdatesUser()
    {
        // Arrange
        var existingUser = CreateUserWithRoles(id: 1, login: "oldlogin");

        _authRepo.GetById(1).Returns(existingUser);
        _userRepo.LoginExists("newlogin", 1, TenantId).Returns(false);

        var updateDto = new UserUpdateDto
        {
            Login = "newlogin",
            Email = "new@test.com",
            IsActive = true,
            Roles = new[] { "manager" }
        };

        _userRepo.GetRolesByCodes(Arg.Any<string[]>(), TenantId)
            .Returns(new List<(int Id, string Code)> { (2, "manager") });

        // After update, GetById is called internally — re-setup mocks for updated user
        var updatedUser = CreateUserWithRoles(id: 1, login: "newlogin", email: "new@test.com");
        // The second call to _authRepo.GetById(1) should return the updated user
        _authRepo.GetById(1).Returns(updatedUser);
        _authRepo.GetEmployeeByUserId(1, TenantId).ReturnsNull();

        // Act
        var result = await _sut.Update(1, updateDto);

        // Assert
        await _userRepo.Received(1).Update(1, "newlogin", "new@test.com", true);
        await _userRepo.Received(1).SetRoles(1, Arg.Is<int[]>(ids => ids.Contains(2)), TenantId);
        result.Should().NotBeNull();
    }

    [Fact]
    public async Task Update_UserNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _authRepo.GetById(999).ReturnsNull();
        var updateDto = new UserUpdateDto { Login = "newlogin" };

        // Act
        var act = () => _sut.Update(999, updateDto);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task Update_DuplicateLogin_ThrowsDomainException()
    {
        // Arrange
        var existingUser = CreateUserWithRoles(id: 1, login: "oldlogin");
        _authRepo.GetById(1).Returns(existingUser);
        _userRepo.LoginExists("taken_login", 1, TenantId).Returns(true);

        var updateDto = new UserUpdateDto { Login = "taken_login" };

        // Act
        var act = () => _sut.Update(1, updateDto);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("LOGIN_EXISTS");
    }

    // ── Delete tests ───────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ValidId_DeactivatesUser()
    {
        // Arrange
        var userId = 1;

        // Act
        await _sut.Delete(userId);

        // Assert
        await _userRepo.Received(1).Deactivate(userId);
    }

    // ── CheckLoginExists tests ─────────────────────────────────────────────

    [Fact]
    public async Task CheckLoginExists_WhenExists_ReturnsTrue()
    {
        // Arrange
        _userRepo.LoginExists("existing", null, TenantId).Returns(true);

        // Act
        var result = await _sut.CheckLoginExists("existing", null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CheckLoginExists_WhenNotExists_ReturnsFalse()
    {
        // Arrange
        _userRepo.LoginExists("newlogin", null, TenantId).Returns(false);

        // Act
        var result = await _sut.CheckLoginExists("newlogin", null);

        // Assert
        result.Should().BeFalse();
    }
}
