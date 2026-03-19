using ArchiCRM.Application.DTOs.Profile;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class ChangePasswordValidatorTests
{
    private readonly ChangePasswordValidator _validator = new();

    private static ChangePasswordDto ValidDto() => new()
    {
        CurrentPassword = "OldPass123",
        NewPassword = "NewPass456",
        ConfirmPassword = "NewPass456"
    };

    // ── Valid DTO ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    // ── CurrentPassword field ───────────────────────────────────────────────

    [Fact]
    public async Task CurrentPassword_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.CurrentPassword = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CurrentPassword");
    }

    // ── NewPassword field ───────────────────────────────────────────────────

    [Fact]
    public async Task NewPassword_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.NewPassword = "";
        dto.ConfirmPassword = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
    }

    [Fact]
    public async Task NewPassword_WhenTooShort_ShouldFail()
    {
        var dto = ValidDto();
        dto.NewPassword = "Ab1";
        dto.ConfirmPassword = "Ab1";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "NewPassword");
    }

    [Fact]
    public async Task NewPassword_WhenNoDigit_ShouldFail()
    {
        var dto = ValidDto();
        dto.NewPassword = "NoDigitHere";
        dto.ConfirmPassword = "NoDigitHere";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "NewPassword" &&
            e.ErrorMessage.Contains("цифру"));
    }

    [Fact]
    public async Task NewPassword_WhenNoLetter_ShouldFail()
    {
        var dto = ValidDto();
        dto.NewPassword = "123456789";
        dto.ConfirmPassword = "123456789";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e =>
            e.PropertyName == "NewPassword" &&
            e.ErrorMessage.Contains("букву"));
    }

    [Fact]
    public async Task NewPassword_WhenExactlyMinLength_WithDigitAndLetter_ShouldPass()
    {
        var dto = ValidDto();
        dto.NewPassword = "Abcdefg1";
        dto.ConfirmPassword = "Abcdefg1";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── ConfirmPassword field ───────────────────────────────────────────────

    [Fact]
    public async Task ConfirmPassword_WhenDoesNotMatch_ShouldFail()
    {
        var dto = ValidDto();
        dto.ConfirmPassword = "DifferentPass1";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ConfirmPassword");
    }

    [Fact]
    public async Task ConfirmPassword_WhenMatches_ShouldPass()
    {
        var dto = ValidDto();
        // ConfirmPassword already equals NewPassword in ValidDto()

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "ConfirmPassword");
    }
}
