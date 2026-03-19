using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class EmployeeServiceTests
{
    private const int TenantId = 1;
    private const int CompanyId = 1;
    private const int UserId = 10;

    private readonly IEmployeeRepository _empRepo;
    private readonly EmployeeService _sut;

    public EmployeeServiceTests()
    {
        _empRepo = Substitute.For<IEmployeeRepository>();
        _sut = new EmployeeService(_empRepo);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static EmployeeDetailDto SampleDetailDto(int id = 1, int? userAccountId = null) => new()
    {
        Id = id,
        FirstName = "Иван",
        LastName = "Иванов",
        MiddleName = "Иванович",
        Position = "Главный архитектор",
        PositionId = 1,
        Email = "ivanov@archiproject.kg",
        Phone = "+996555111111",
        DepartmentId = 2,
        DepartmentName = "Проектный отдел",
        AvatarUrl = null,
        HireDate = new DateTime(2023, 1, 15),
        DismissDate = null,
        IsActive = true,
        UserAccountId = userAccountId,
        Specializations = new List<SpecializationItemDto>
        {
            new()
            {
                Id = 1,
                Name = "Архитектура",
                Code = "ARCH",
                CertificateNumber = "A-12345",
                CertificateIssued = new DateTime(2022, 6, 1),
                CertificateExpires = new DateTime(2027, 6, 1)
            }
        }
    };

    private static EmployeeListDto SampleListDto(int id = 1) => new()
    {
        Id = id,
        FirstName = "Иван",
        LastName = "Иванов",
        MiddleName = "Иванович",
        Position = "Главный архитектор",
        PositionId = 1,
        Email = "ivanov@archiproject.kg",
        Phone = "+996555111111",
        DepartmentId = 2,
        DepartmentName = "Проектный отдел",
        HireDate = new DateTime(2023, 1, 15),
        IsActive = true
    };

    private static EmployeeCreateDto SampleCreateDto() => new()
    {
        FirstName = "Пётр",
        LastName = "Петров",
        MiddleName = "Петрович",
        PositionId = 2,
        Email = "petrov@archiproject.kg",
        Phone = "+996555222222",
        DepartmentId = 2,
        HireDate = new DateTime(2024, 3, 1),
        IsActive = true,
        Specializations = new List<SpecializationCreateDto>()
    };

    private static EmployeeUpdateDto SampleUpdateDto() => new()
    {
        FirstName = "Иван",
        LastName = "Иванов",
        MiddleName = "Иванович",
        PositionId = 1,
        Email = "ivanov-updated@archiproject.kg",
        Phone = "+996555111111",
        DepartmentId = 2,
        HireDate = new DateTime(2023, 1, 15),
        IsActive = true,
        Specializations = new List<SpecializationCreateDto>()
    };

    private static EmployeeFilterDto DefaultFilter() => new()
    {
        Page = 1,
        PageSize = 20
    };

    private static PagedResponse<EmployeeListDto> SamplePagedResponse(int count = 2) => new()
    {
        Items = Enumerable.Range(1, count).Select(i => SampleListDto(i)).ToList(),
        Total = count,
        Page = 1,
        PageSize = 20
    };

    // ── GetList ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_ReturnsPagedResponse()
    {
        // Arrange
        var filter = DefaultFilter();
        var expected = SamplePagedResponse(3);
        _empRepo.GetList(filter, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(filter, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Items.Should().HaveCount(3);
        result.Total.Should().Be(3);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        await _empRepo.Received(1).GetList(filter, TenantId);
    }

    [Fact]
    public async Task GetList_WithFilters_AppliesFilters()
    {
        // Arrange
        var filter = new EmployeeFilterDto
        {
            Search = "Иванов",
            DepartmentId = 2,
            IsActive = true,
            Page = 1,
            PageSize = 10,
            Sort = "lastName"
        };
        var expected = SamplePagedResponse(1);
        _empRepo.GetList(filter, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(filter, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        await _empRepo.Received(1).GetList(
            Arg.Is<EmployeeFilterDto>(f =>
                f.Search == "Иванов" &&
                f.DepartmentId == 2 &&
                f.IsActive == true &&
                f.PageSize == 10 &&
                f.Sort == "lastName"),
            TenantId);
    }

    // ── GetById ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Found_ReturnsEmployeeDetail()
    {
        // Arrange
        var id = 5;
        var expected = SampleDetailDto(id);
        _empRepo.GetById(id, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetById(id, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Id.Should().Be(id);
        result.Specializations.Should().HaveCount(1);
        await _empRepo.Received(1).GetById(id, TenantId);
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var id = 999;
        _empRepo.GetById(id, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.GetById(id, TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Сотрудник*");
    }

    // ── Create ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Valid_CreatesEmployee()
    {
        // Arrange
        var dto = SampleCreateDto();
        var createdId = 42;
        var createdDetail = SampleDetailDto(createdId);

        _empRepo.Create(dto, CompanyId, TenantId, UserId).Returns(createdId);
        _empRepo.GetById(createdId, TenantId).Returns(createdDetail);

        // Act
        var result = await _sut.Create(dto, TenantId, UserId);

        // Assert
        result.Should().BeSameAs(createdDetail);
        await _empRepo.Received(1).Create(dto, CompanyId, TenantId, UserId);
        // Specializations is empty, so SaveSpecializations should NOT be called
        await _empRepo.DidNotReceive().SaveSpecializations(
            Arg.Any<int>(), Arg.Any<List<SpecializationCreateDto>>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Create_WithSpecializations_SavesSpecializations()
    {
        // Arrange
        var dto = SampleCreateDto();
        dto.Specializations = new List<SpecializationCreateDto>
        {
            new()
            {
                SpecializationId = 1,
                IsPrimary = true,
                CertificateNumber = "A-99999",
                CertificateIssued = new DateTime(2023, 1, 1),
                CertificateExpires = new DateTime(2028, 1, 1)
            },
            new()
            {
                SpecializationId = 2,
                IsPrimary = false,
                CertificateNumber = "B-88888"
            }
        };

        var createdId = 42;
        var createdDetail = SampleDetailDto(createdId);

        _empRepo.Create(dto, CompanyId, TenantId, UserId).Returns(createdId);
        _empRepo.GetById(createdId, TenantId).Returns(createdDetail);

        // Act
        var result = await _sut.Create(dto, TenantId, UserId);

        // Assert
        await _empRepo.Received(1).SaveSpecializations(
            createdId,
            Arg.Is<List<SpecializationCreateDto>>(s => s.Count == 2),
            TenantId);
    }

    // ── Update ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Valid_UpdatesEmployee()
    {
        // Arrange
        var id = 5;
        var existing = SampleDetailDto(id);
        var dto = SampleUpdateDto();
        var updatedDetail = SampleDetailDto(id);
        updatedDetail.Email = dto.Email;

        // First GetById returns existing (check), second returns updated (after update)
        _empRepo.GetById(id, TenantId).Returns(existing, updatedDetail);

        // Act
        var result = await _sut.Update(id, dto, TenantId, UserId);

        // Assert
        await _empRepo.Received(1).Update(id, dto, TenantId, UserId);
        await _empRepo.Received(1).SaveSpecializations(id, dto.Specializations, TenantId);
        result.Email.Should().Be(dto.Email);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var id = 999;
        _empRepo.GetById(id, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Update(id, SampleUpdateDto(), TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Сотрудник*");
    }

    // ── Delete ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ClearsHeadEmployee()
    {
        // Arrange
        var id = 5;
        var employee = SampleDetailDto(id, userAccountId: null);
        _empRepo.GetById(id, TenantId).Returns(employee);

        // Act
        await _sut.Delete(id, TenantId);

        // Assert
        await _empRepo.Received(1).ClearHeadEmployee(id, TenantId);
    }

    [Fact]
    public async Task Delete_ClearsUserAccount()
    {
        // Arrange
        var id = 5;
        var employee = SampleDetailDto(id, userAccountId: 100);
        _empRepo.GetById(id, TenantId).Returns(employee);

        // Act
        await _sut.Delete(id, TenantId);

        // Assert
        await _empRepo.Received(1).ClearUserAccount(id, TenantId);
    }

    [Fact]
    public async Task Delete_WithoutUserAccount_DoesNotClearUserAccount()
    {
        // Arrange
        var id = 5;
        var employee = SampleDetailDto(id, userAccountId: null);
        _empRepo.GetById(id, TenantId).Returns(employee);

        // Act
        await _sut.Delete(id, TenantId);

        // Assert
        await _empRepo.DidNotReceive().ClearUserAccount(Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Delete_SoftDeletes()
    {
        // Arrange
        var id = 5;
        var employee = SampleDetailDto(id, userAccountId: null);
        _empRepo.GetById(id, TenantId).Returns(employee);

        // Act
        await _sut.Delete(id, TenantId);

        // Assert
        await _empRepo.Received(1).Delete(id, TenantId);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var id = 999;
        _empRepo.GetById(id, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Delete(id, TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Сотрудник*");
    }

    // ── GetLookup ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetLookup_ReturnsLookupList()
    {
        // Arrange
        var expected = new List<EmployeeLookupDto>
        {
            new() { Id = 1, Label = "Иванов И.И.", Position = "Архитектор", DepartmentName = "Проектный отдел" },
            new() { Id = 2, Label = "Петров П.П.", Position = "Инженер", DepartmentName = "Проектный отдел" },
            new() { Id = 3, Label = "Сидоров С.С.", Position = "ГИП", DepartmentName = "ГИП группа" }
        };
        _empRepo.GetLookup(null, false, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetLookup(null, false, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Should().HaveCount(3);
        await _empRepo.Received(1).GetLookup(null, false, TenantId);
    }

    [Fact]
    public async Task GetLookup_WithSearch_FiltersResults()
    {
        // Arrange
        var searchTerm = "Иванов";
        var expected = new List<EmployeeLookupDto>
        {
            new() { Id = 1, Label = "Иванов И.И.", Position = "Архитектор" }
        };
        _empRepo.GetLookup(searchTerm, false, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetLookup(searchTerm, false, TenantId);

        // Assert
        result.Should().HaveCount(1);
        result[0].Label.Should().Contain("Иванов");
        await _empRepo.Received(1).GetLookup(searchTerm, false, TenantId);
    }

    [Fact]
    public async Task GetLookup_OnlyUnlinked_PassesParameter()
    {
        // Arrange
        var expected = new List<EmployeeLookupDto>
        {
            new() { Id = 2, Label = "Петров П.П." }
        };
        _empRepo.GetLookup(null, true, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetLookup(null, true, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        await _empRepo.Received(1).GetLookup(null, true, TenantId);
    }
}
