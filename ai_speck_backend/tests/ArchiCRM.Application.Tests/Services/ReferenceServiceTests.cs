using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;

namespace ArchiCRM.Application.Tests.Services;

public class ReferenceServiceTests
{
    private const int TenantId = 1;

    private readonly IReferenceRepository _refRepo;
    private readonly ReferenceService _sut;

    public ReferenceServiceTests()
    {
        _refRepo = Substitute.For<IReferenceRepository>();
        _sut = new ReferenceService(_refRepo);
    }

    // ── GetAll ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAll_ValidTable_ReturnsItems()
    {
        // Arrange
        var tableName = "obj_ref_object_type";
        var expected = new List<Dictionary<string, object?>>
        {
            new() { { "id", 1 }, { "name", "Жилой дом" }, { "is_active", true } },
            new() { { "id", 2 }, { "name", "Офисное здание" }, { "is_active", true } }
        };

        _refRepo.GetAll(tableName, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetAll(tableName);

        // Assert
        result.Should().BeSameAs(expected);
        result.Should().HaveCount(2);
        await _refRepo.Received(1).GetAll(tableName, TenantId);
    }

    [Fact]
    public async Task GetAll_InvalidTable_ThrowsDomainException()
    {
        // Arrange
        var tableName = "some_unknown_table";

        // Act
        var act = () => _sut.GetAll(tableName);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_TABLE");
        ex.Which.Message.Should().Contain(tableName);
    }

    [Theory]
    [InlineData("obj_ref_object_type")]
    [InlineData("obj_ref_object_status")]
    [InlineData("obj_ref_construction_type")]
    [InlineData("cpty_ref_org_type")]
    [InlineData("cpty_ref_contact_type")]
    [InlineData("cont_ref_contract_type")]
    [InlineData("cont_ref_contract_status")]
    [InlineData("cont_ref_amendment_type")]
    [InlineData("fin_ref_payment_type")]
    [InlineData("fin_ref_invoice_status")]
    [InlineData("task_ref_priority")]
    [InlineData("task_ref_task_status")]
    [InlineData("sys_ref_currency")]
    [InlineData("org_ref_specialization")]
    [InlineData("org_ref_employee_position")]
    public async Task GetAll_AllowedTable_DoesNotThrow(string tableName)
    {
        // Arrange
        _refRepo.GetAll(tableName, TenantId).Returns(new List<Dictionary<string, object?>>());

        // Act
        var act = () => _sut.GetAll(tableName);

        // Assert
        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("auth_user_account")]
    [InlineData("org_employee")]
    [InlineData("sys_audit_log")]
    [InlineData("DROP TABLE users; --")]
    public async Task GetAll_ForbiddenTable_ThrowsDomainException(string tableName)
    {
        // Act
        var act = () => _sut.GetAll(tableName);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_TABLE");
    }

    [Fact]
    public async Task GetAll_CaseInsensitive_DoesNotThrow()
    {
        // Arrange
        var tableName = "OBJ_REF_OBJECT_TYPE";
        _refRepo.GetAll(tableName, TenantId).Returns(new List<Dictionary<string, object?>>());

        // Act
        var act = () => _sut.GetAll(tableName);

        // Assert
        await act.Should().NotThrowAsync();
    }

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidTable_ReturnsNewId()
    {
        // Arrange
        var tableName = "obj_ref_object_type";
        var data = new Dictionary<string, object?> { { "name", "Новый тип" }, { "code", "NEW" } };
        _refRepo.Create(tableName, data, TenantId).Returns(42);

        // Act
        var result = await _sut.Create(tableName, data);

        // Assert
        result.Should().Be(42);
        await _refRepo.Received(1).Create(tableName, data, TenantId);
    }

    [Fact]
    public async Task Create_InvalidTable_ThrowsDomainException()
    {
        // Arrange
        var data = new Dictionary<string, object?> { { "name", "Test" } };

        // Act
        var act = () => _sut.Create("forbidden_table", data);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_TABLE");
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidTable_CallsRepository()
    {
        // Arrange
        var tableName = "obj_ref_object_type";
        var data = new Dictionary<string, object?> { { "name", "Обновлённый тип" } };

        // Act
        await _sut.Update(tableName, 1, data);

        // Assert
        await _refRepo.Received(1).Update(tableName, 1, data, TenantId);
    }

    [Fact]
    public async Task Update_InvalidTable_ThrowsDomainException()
    {
        // Arrange
        var data = new Dictionary<string, object?> { { "name", "Test" } };

        // Act
        var act = () => _sut.Update("forbidden_table", 1, data);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_TABLE");
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ValidTable_CallsDeactivate()
    {
        // Arrange
        var tableName = "obj_ref_object_type";

        // Act
        await _sut.Delete(tableName, 5);

        // Assert
        await _refRepo.Received(1).Deactivate(tableName, 5, TenantId);
    }

    [Fact]
    public async Task Delete_InvalidTable_ThrowsDomainException()
    {
        // Act
        var act = () => _sut.Delete("forbidden_table", 1);

        // Assert
        var ex = await act.Should().ThrowAsync<DomainException>();
        ex.Which.Code.Should().Be("INVALID_TABLE");
    }
}
