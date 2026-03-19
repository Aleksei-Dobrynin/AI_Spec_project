using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class LoginValidatorTests
{
    private readonly LoginValidator _validator = new();

    private static LoginDto ValidDto() => new()
    {
        Login = "admin",
        Password = "Secret123"
    };

    // ── Valid DTO ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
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
    public async Task Login_WhenNull_ShouldFail()
    {
        var dto = ValidDto();
        dto.Login = null!;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Login");
    }

    [Fact]
    public async Task Login_WhenWhitespace_ShouldFail()
    {
        var dto = ValidDto();
        dto.Login = "   ";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Login");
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
    public async Task Password_WhenNull_ShouldFail()
    {
        var dto = ValidDto();
        dto.Password = null!;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    [Fact]
    public async Task Password_WhenWhitespace_ShouldFail()
    {
        var dto = ValidDto();
        dto.Password = "   ";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    // ── Both fields missing ─────────────────────────────────────────────────

    [Fact]
    public async Task Validate_WhenBothFieldsEmpty_ShouldFailWithTwoErrors()
    {
        var dto = new LoginDto { Login = "", Password = "" };

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(2);
        result.Errors.Should().Contain(e => e.PropertyName == "Login");
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }
}
