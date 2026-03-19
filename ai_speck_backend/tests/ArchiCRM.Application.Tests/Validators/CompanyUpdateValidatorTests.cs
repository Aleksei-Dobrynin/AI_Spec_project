using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class CompanyUpdateValidatorTests
{
    private readonly CompanyUpdateValidator _validator = new();

    private static CompanyUpdateDto ValidDto() => new()
    {
        Name = "ООО Рога и Копыта",
        Inn = "12345678901234",
        Email = "company@example.com",
        BankAccounts = new List<BankAccountUpdateDto>
        {
            new()
            {
                BankName = "Оптима Банк",
                BankAccount = "1234567890",
                IsPrimary = true
            }
        }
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
    public async Task Validate_WhenNoBankAccounts_ShouldPass()
    {
        var dto = ValidDto();
        dto.BankAccounts = new List<BankAccountUpdateDto>();

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── Name field ──────────────────────────────────────────────────────────

    [Fact]
    public async Task Name_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.Name = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Name_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.Name = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Name");
    }

    [Fact]
    public async Task Name_WhenExactlyMaxLength_ShouldPass()
    {
        var dto = ValidDto();
        dto.Name = new string('А', 255);

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Name");
    }

    // ── Inn field ───────────────────────────────────────────────────────────

    [Theory]
    [InlineData("123")]
    [InlineData("1234567890123")]
    [InlineData("123456789012345")]
    [InlineData("abcdefghijklmn")]
    [InlineData("1234567890123a")]
    public async Task Inn_WhenInvalidFormat_ShouldFail(string inn)
    {
        var dto = ValidDto();
        dto.Inn = inn;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Inn");
    }

    [Fact]
    public async Task Inn_WhenValid14Digits_ShouldPass()
    {
        var dto = ValidDto();
        dto.Inn = "12345678901234";

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Inn");
    }

    [Fact]
    public async Task Inn_WhenNullOrEmpty_ShouldPass()
    {
        var dto = ValidDto();
        dto.Inn = null;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Inn");
    }

    // ── Email field ─────────────────────────────────────────────────────────

    [Fact]
    public async Task Email_WhenInvalid_ShouldFail()
    {
        var dto = ValidDto();
        dto.Email = "not-an-email";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Fact]
    public async Task Email_WhenNullOrEmpty_ShouldPass()
    {
        var dto = ValidDto();
        dto.Email = null;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Email");
    }

    // ── BankAccounts child rules ────────────────────────────────────────────

    [Fact]
    public async Task BankAccount_WhenBankNameEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.BankAccounts[0].BankName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("BankName"));
    }

    [Fact]
    public async Task BankAccount_WhenAccountNumberEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.BankAccounts[0].BankAccount = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("BankAccount"));
    }

    [Fact]
    public async Task BankAccount_WhenAccountNumberExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.BankAccounts[0].BankAccount = new string('1', 501);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName.Contains("BankAccount"));
    }

    // ── BankAccounts primary rule ───────────────────────────────────────────

    [Fact]
    public async Task BankAccounts_WhenMultipleWithNoPrimary_ShouldFail()
    {
        var dto = ValidDto();
        dto.BankAccounts = new List<BankAccountUpdateDto>
        {
            new() { BankName = "Банк 1", BankAccount = "111", IsPrimary = false },
            new() { BankName = "Банк 2", BankAccount = "222", IsPrimary = false }
        };

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "BankAccounts");
    }

    [Fact]
    public async Task BankAccounts_WhenMultipleWithTwoPrimary_ShouldFail()
    {
        var dto = ValidDto();
        dto.BankAccounts = new List<BankAccountUpdateDto>
        {
            new() { BankName = "Банк 1", BankAccount = "111", IsPrimary = true },
            new() { BankName = "Банк 2", BankAccount = "222", IsPrimary = true }
        };

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "BankAccounts");
    }

    [Fact]
    public async Task BankAccounts_WhenOneAccountMarkedPrimary_ShouldPass()
    {
        var dto = ValidDto();
        dto.BankAccounts = new List<BankAccountUpdateDto>
        {
            new() { BankName = "Банк 1", BankAccount = "111", IsPrimary = true },
            new() { BankName = "Банк 2", BankAccount = "222", IsPrimary = false }
        };

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "BankAccounts");
    }
}
