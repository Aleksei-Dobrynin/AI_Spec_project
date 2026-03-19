using FluentAssertions;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Domain.Tests.Exceptions;

public class DomainExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_SetsMessageAndDefaultCode()
    {
        var exception = new DomainException("Произошла ошибка");

        exception.Message.Should().Be("Произошла ошибка");
        exception.Code.Should().Be("BUSINESS_ERROR");
    }

    [Fact]
    public void Constructor_WithMessageAndCode_SetsBothProperties()
    {
        var exception = new DomainException("Ошибка валидации", "VALIDATION_ERROR");

        exception.Message.Should().Be("Ошибка валидации");
        exception.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public void DomainException_InheritsFromException()
    {
        var exception = new DomainException("test");

        exception.Should().BeAssignableTo<Exception>();
    }
}

public class EntityNotFoundExceptionTests
{
    [Fact]
    public void Constructor_WithEntityNameAndId_SetsFormattedMessage()
    {
        var exception = new EntityNotFoundException("Employee", 42);

        exception.Message.Should().Be("Employee с ID=42 не найден");
    }

    [Fact]
    public void Constructor_WithEntityNameAndId_SetsNotFoundCode()
    {
        var exception = new EntityNotFoundException("Company", 1);

        exception.Code.Should().Be("NOT_FOUND");
    }

    [Fact]
    public void EntityNotFoundException_InheritsFromDomainException()
    {
        var exception = new EntityNotFoundException("Role", 5);

        exception.Should().BeAssignableTo<DomainException>();
    }

    [Theory]
    [InlineData("UserAccount", 1, "UserAccount с ID=1 не найден")]
    [InlineData("Department", 99, "Department с ID=99 не найден")]
    [InlineData("ServiceTemplate", 0, "ServiceTemplate с ID=0 не найден")]
    public void Constructor_VariousEntities_FormatsMessageCorrectly(
        string entityName, int id, string expectedMessage)
    {
        var exception = new EntityNotFoundException(entityName, id);

        exception.Message.Should().Be(expectedMessage);
    }
}

public class ConflictExceptionTests
{
    [Fact]
    public void Constructor_WithMessage_SetsMessageAndConflictCode()
    {
        var exception = new ConflictException("Запись уже существует");

        exception.Message.Should().Be("Запись уже существует");
        exception.Code.Should().Be("CONFLICT");
    }

    [Fact]
    public void ConflictException_InheritsFromDomainException()
    {
        var exception = new ConflictException("duplicate");

        exception.Should().BeAssignableTo<DomainException>();
    }
}

public class ForbiddenExceptionTests
{
    [Fact]
    public void Constructor_NoArgs_SetsDefaultMessageAndForbiddenCode()
    {
        var exception = new ForbiddenException();

        exception.Message.Should().Be("Нет прав доступа");
        exception.Code.Should().Be("FORBIDDEN");
    }

    [Fact]
    public void Constructor_WithCustomMessage_SetsCustomMessage()
    {
        var exception = new ForbiddenException("Доступ запрещён для роли");

        exception.Message.Should().Be("Доступ запрещён для роли");
        exception.Code.Should().Be("FORBIDDEN");
    }

    [Fact]
    public void ForbiddenException_InheritsFromDomainException()
    {
        var exception = new ForbiddenException();

        exception.Should().BeAssignableTo<DomainException>();
    }
}
