using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class EmployeeCreateValidatorTests
{
    private readonly EmployeeCreateValidator _validator = new();

    private static EmployeeCreateDto ValidDto() => new()
    {
        FirstName = "Иван",
        LastName = "Петров",
        MiddleName = "Сергеевич",
        PositionId = 1,
        Email = "ivan@example.com",
        Phone = "+996555123456",
        DepartmentId = 1,
        HireDate = new DateTime(2024, 1, 15)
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
    public async Task Validate_WhenOptionalFieldsNull_ShouldPass()
    {
        var dto = ValidDto();
        dto.Email = null;
        dto.Phone = null;
        dto.MiddleName = null;
        dto.DepartmentId = null;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeTrue();
    }

    // ── FirstName field ─────────────────────────────────────────────────────

    [Fact]
    public async Task FirstName_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.FirstName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public async Task FirstName_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.FirstName = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    // ── LastName field ──────────────────────────────────────────────────────

    [Fact]
    public async Task LastName_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.LastName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    [Fact]
    public async Task LastName_WhenExceedsMaxLength_ShouldFail()
    {
        var dto = ValidDto();
        dto.LastName = new string('А', 256);

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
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

    [Fact]
    public async Task Email_WhenEmpty_ShouldPass()
    {
        var dto = ValidDto();
        dto.Email = "";

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "Email");
    }

    // ── PositionId field ────────────────────────────────────────────────────

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public async Task PositionId_WhenZeroOrNegative_ShouldFail(int positionId)
    {
        var dto = ValidDto();
        dto.PositionId = positionId;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PositionId");
    }

    [Fact]
    public async Task PositionId_WhenPositive_ShouldPass()
    {
        var dto = ValidDto();
        dto.PositionId = 1;

        var result = await _validator.ValidateAsync(dto);

        result.Errors.Should().NotContain(e => e.PropertyName == "PositionId");
    }
}

public class EmployeeUpdateValidatorTests
{
    private readonly EmployeeUpdateValidator _validator = new();

    private static EmployeeUpdateDto ValidDto() => new()
    {
        FirstName = "Иван",
        LastName = "Петров",
        MiddleName = "Сергеевич",
        PositionId = 1,
        Email = "ivan@example.com",
        Phone = "+996555123456",
        DepartmentId = 1,
        HireDate = new DateTime(2024, 1, 15)
    };

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public async Task FirstName_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.FirstName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "FirstName");
    }

    [Fact]
    public async Task LastName_WhenEmpty_ShouldFail()
    {
        var dto = ValidDto();
        dto.LastName = "";

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "LastName");
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("missing@")]
    public async Task Email_WhenInvalidFormat_ShouldFail(string email)
    {
        var dto = ValidDto();
        dto.Email = email;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task PositionId_WhenZeroOrNegative_ShouldFail(int positionId)
    {
        var dto = ValidDto();
        dto.PositionId = positionId;

        var result = await _validator.ValidateAsync(dto);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "PositionId");
    }
}
