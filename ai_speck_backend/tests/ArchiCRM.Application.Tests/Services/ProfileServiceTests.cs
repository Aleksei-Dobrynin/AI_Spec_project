using ArchiCRM.Application.DTOs.Profile;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Application.Tests.TestDataBuilders;
using ArchiCRM.Domain.Entities.Auth;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class ProfileServiceTests
{
    private const int TenantId = 1;
    private const int UserId = 1;

    private readonly IProfileRepository _profileRepo;
    private readonly IAuthRepository _authRepo;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IFileStorageService _fileStorage;
    private readonly ProfileService _sut;

    public ProfileServiceTests()
    {
        _profileRepo = Substitute.For<IProfileRepository>();
        _authRepo = Substitute.For<IAuthRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _fileStorage = Substitute.For<IFileStorageService>();
        _sut = new ProfileService(_profileRepo, _authRepo, _passwordHasher, _fileStorage);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static EmployeeProfileDto SampleProfile() => new()
    {
        UserId = UserId,
        Login = "admin",
        Email = "admin@test.com",
        FullName = "Иванов Иван Иванович",
        Phone = "+996555123456",
        Department = "Проектный отдел",
        Position = "Архитектор",
        AvatarUrl = "/uploads/avatars/1-avatar.jpg",
        HireDate = new DateTime(2024, 1, 15),
        Specializations = new[] { "Архитектура" },
        Roles = new[] { "admin" }
    };

    // ── GetProfile ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetProfile_Found_ReturnsProfileData()
    {
        // Arrange
        var expected = SampleProfile();
        _profileRepo.GetProfile(UserId, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetProfile(UserId);

        // Assert
        result.Should().BeSameAs(expected);
        result.UserId.Should().Be(UserId);
        result.Login.Should().Be("admin");
        result.FullName.Should().Be("Иванов Иван Иванович");
        await _profileRepo.Received(1).GetProfile(UserId, TenantId);
    }

    [Fact]
    public async Task GetProfile_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _profileRepo.GetProfile(UserId, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.GetProfile(UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Профиль*");
    }

    // ── UpdateProfile ───────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateProfile_ValidDto_UpdatesAndReturnsProfile()
    {
        // Arrange
        var existing = SampleProfile();
        var dto = new ProfileUpdateDto { Phone = "+996700111222", Email = "new@test.com" };
        var updated = SampleProfile();
        updated.Phone = dto.Phone;
        updated.Email = dto.Email;

        // First call for check, second call for return after update
        _profileRepo.GetProfile(UserId, TenantId).Returns(existing, updated);

        // Act
        var result = await _sut.UpdateProfile(UserId, dto);

        // Assert
        await _profileRepo.Received(1).UpdatePhone(UserId, dto.Phone, TenantId);
        await _profileRepo.Received(1).UpdateEmail(UserId, dto.Email);
        result.Phone.Should().Be(dto.Phone);
        result.Email.Should().Be(dto.Email);
    }

    [Fact]
    public async Task UpdateProfile_OnlyPhone_UpdatesPhoneOnly()
    {
        // Arrange
        var existing = SampleProfile();
        var dto = new ProfileUpdateDto { Phone = "+996700111222", Email = null };

        _profileRepo.GetProfile(UserId, TenantId).Returns(existing);

        // Act
        await _sut.UpdateProfile(UserId, dto);

        // Assert
        await _profileRepo.Received(1).UpdatePhone(UserId, dto.Phone, TenantId);
        await _profileRepo.DidNotReceive().UpdateEmail(Arg.Any<int>(), Arg.Any<string>());
    }

    [Fact]
    public async Task UpdateProfile_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _profileRepo.GetProfile(UserId, TenantId).ReturnsNull();
        var dto = new ProfileUpdateDto { Phone = "+996700111222" };

        // Act
        var act = () => _sut.UpdateProfile(UserId, dto);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── UploadAvatar ────────────────────────────────────────────────────────

    [Fact]
    public async Task UploadAvatar_ValidFile_ReturnsUrl()
    {
        // Arrange
        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithUserAccountId(UserId)
            .Build();

        _authRepo.GetEmployeeByUserId(UserId, TenantId).Returns(employee);

        var expectedUrl = "/uploads/avatars/1-some-guid.jpg";
        using var stream = new MemoryStream();

        _fileStorage.SaveFile(stream, Arg.Any<string>(), "avatars").Returns(expectedUrl);

        // Act
        var result = await _sut.UploadAvatar(UserId, stream, "photo.jpg");

        // Assert
        result.Should().Be(expectedUrl);
        await _fileStorage.Received(1).SaveFile(stream, Arg.Any<string>(), "avatars");
        await _profileRepo.Received(1).UpdateAvatarUrl(UserId, expectedUrl, TenantId);
    }

    [Fact]
    public async Task UploadAvatar_InvalidExtension_ThrowsDomainException()
    {
        // Arrange
        var employee = new EmployeeBuilder()
            .WithId(10)
            .WithUserAccountId(UserId)
            .Build();

        _authRepo.GetEmployeeByUserId(UserId, TenantId).Returns(employee);
        using var stream = new MemoryStream();

        // Act
        var act = () => _sut.UploadAvatar(UserId, stream, "document.pdf");

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Message.Should().Contain("Допустимые форматы");
    }

    [Fact]
    public async Task UploadAvatar_NoEmployee_ThrowsDomainException()
    {
        // Arrange
        _authRepo.GetEmployeeByUserId(UserId, TenantId).ReturnsNull();
        using var stream = new MemoryStream();

        // Act
        var act = () => _sut.UploadAvatar(UserId, stream, "photo.jpg");

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Message.Should().Contain("нет привязанного сотрудника");
    }

    // ── ChangePassword ──────────────────────────────────────────────────────

    [Fact]
    public async Task ChangePassword_ValidCurrentPassword_ChangesPassword()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithId(UserId)
            .WithPasswordHash("old_hash")
            .WithRoles(new List<Role>())
            .Build();

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPass123",
            NewPassword = "NewPass456",
            ConfirmPassword = "NewPass456"
        };

        _authRepo.GetById(UserId).Returns(user);
        _passwordHasher.Verify("OldPass123", "old_hash").Returns(true);
        _passwordHasher.Hash("NewPass456").Returns("new_hash");

        // Act
        await _sut.ChangePassword(UserId, dto);

        // Assert
        _passwordHasher.Received(1).Verify("OldPass123", "old_hash");
        _passwordHasher.Received(1).Hash("NewPass456");
        await _authRepo.Received(1).UpdatePasswordHash(UserId, "new_hash");
    }

    [Fact]
    public async Task ChangePassword_WrongCurrentPassword_ThrowsDomainException()
    {
        // Arrange
        var user = new UserAccountBuilder()
            .WithId(UserId)
            .WithPasswordHash("old_hash")
            .WithRoles(new List<Role>())
            .Build();

        var dto = new ChangePasswordDto
        {
            CurrentPassword = "WrongPass",
            NewPassword = "NewPass456",
            ConfirmPassword = "NewPass456"
        };

        _authRepo.GetById(UserId).Returns(user);
        _passwordHasher.Verify("WrongPass", "old_hash").Returns(false);

        // Act
        var act = () => _sut.ChangePassword(UserId, dto);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Message.Should().Contain("Текущий пароль указан неверно");
        await _authRepo.DidNotReceive().UpdatePasswordHash(Arg.Any<int>(), Arg.Any<string>());
    }

    [Fact]
    public async Task ChangePassword_UserNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _authRepo.GetById(UserId).ReturnsNull();
        var dto = new ChangePasswordDto
        {
            CurrentPassword = "OldPass123",
            NewPassword = "NewPass456",
            ConfirmPassword = "NewPass456"
        };

        // Act
        var act = () => _sut.ChangePassword(UserId, dto);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Пользователь*");
    }
}
