using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class UserCreateValidatorTests
{
    private readonly UserCreateValidator _validator = new();

    private static UserCreateDto ValidDto() => new()
    {
        Login = "newuser",
        Password = "Secret123",
        Email = "user@example.com",
        Roles = ["admin"]
    };

    // ── Valid DTO ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task Validate_WhenEmailIsNull_ShouldPass()
    {
        var dto = ValidDto();
        dto.Email = null;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public async Task Validate_WhenEmailIsEmpty_ShouldPass()
    {
        var dto = ValidDto();
        dto.Email = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── Login field ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Login_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Login = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Login");
    }

    [Fact]
    public async Task Login_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.Login = new string('a', 101);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Login");
    }

    [Fact]
    public async Task Login_WhenExactlyMaxLength_ShouldPass()
    {
        var dto = ValidDto();
        dto.Login = new string('a', 100);

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Login");
    }

    // ── Password field ──────────────────────────────────────────────────────

    [Fact]
    public async Task Password_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Password = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public async Task Password_WhenTooShort_ShouldFail()
    {
        var dto = ValidDto();
        dto.Password = "Short1";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public async Task Password_WhenExactlyMinLength_ShouldPass()
    {
        var dto = ValidDto();
        dto.Password = "12345678";

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Password");
    }

    // ── Email field ─────────────────────────────────────────────────────────

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing@")]
    [InlineData("@no-local.com")]
    public async Task Email_WhenInvalidFormat_ShouldFail(string email)
    {
        var dto = ValidDto();
        dto.Email = email;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    // ── Roles field ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Roles_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Roles = [];

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Roles");
    }

    [Fact]
    public async Task Roles_WhenNull_ShouldFail()
    {
        var dto = ValidDto();
        dto.Roles = null!;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Roles");
    }
}
