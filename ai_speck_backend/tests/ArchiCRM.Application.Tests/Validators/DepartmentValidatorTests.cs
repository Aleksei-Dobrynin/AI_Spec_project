using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Validators;
using FluentAssertions;

namespace ArchiCRM.Application.Tests.Validators;

public class DepartmentCreateValidatorTests
{
    private readonly DepartmentCreateValidator _validator = new();

    private static DepartmentCreateDto ValidDto() => new()
    {
        Name = "Отдел проектирования",
        Code = "PROJ",
        ParentId = null
    };

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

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
}

public class DepartmentUpdateValidatorTests
{
    private readonly DepartmentUpdateValidator _validator = new();

    private static DepartmentUpdateDto ValidDto() => new()
    {
        Name = "Отдел проектирования",
        Code = "PROJ"
    };

    [Fact]
    public async Task Validate_WhenAllFieldsValid_ShouldPass()
    {
        var result = await _validator.ValidateAsync(ValidDto());

        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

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
}
