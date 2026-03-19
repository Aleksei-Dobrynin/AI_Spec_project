using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class DepartmentServiceTests
{
    private const int TenantId = 1;
    private const int CompanyId = 1;
    private const int UserId = 10;

    private readonly IDepartmentRepository _deptRepo;
    private readonly DepartmentService _sut;

    public DepartmentServiceTests()
    {
        _deptRepo = Substitute.For<IDepartmentRepository>();
        _sut = new DepartmentService(_deptRepo);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static List<DepartmentNodeDto> FlatNodesWithHierarchy() => new()
    {
        new DepartmentNodeDto
        {
            Id = 1,
            Name = "Руководство",
            Code = "MGMT",
            ParentId = null,
            HeadEmployeeId = 10,
            HeadEmployeeName = "Иванов И.И.",
            EmployeeCount = 3
        },
        new DepartmentNodeDto
        {
            Id = 2,
            Name = "Проектный отдел",
            Code = "PROJ",
            ParentId = 1,
            HeadEmployeeId = 20,
            HeadEmployeeName = "Петров П.П.",
            EmployeeCount = 8
        },
        new DepartmentNodeDto
        {
            Id = 3,
            Name = "ГИП группа",
            Code = "GIP",
            ParentId = 2,
            HeadEmployeeId = 30,
            HeadEmployeeName = "Сидоров С.С.",
            EmployeeCount = 5
        },
        new DepartmentNodeDto
        {
            Id = 4,
            Name = "Бухгалтерия",
            Code = "ACC",
            ParentId = 1,
            HeadEmployeeId = null,
            HeadEmployeeName = null,
            EmployeeCount = 2
        }
    };

    private static DepartmentFlatDto SampleFlatDto(int id = 1) => new()
    {
        Id = id,
        Name = "Проектный отдел",
        Code = "PROJ",
        ParentId = null
    };

    private static DepartmentCreateDto SampleCreateDto() => new()
    {
        Name = "Новый отдел",
        ParentId = 1,
        Code = "NEW"
    };

    private static DepartmentUpdateDto SampleUpdateDto() => new()
    {
        Name = "Обновлённый отдел",
        Code = "UPD"
    };

    // ── GetTree ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetTree_ReturnsDepartmentTree()
    {
        // Arrange
        var flat = FlatNodesWithHierarchy();
        _deptRepo.GetTree(TenantId).Returns(flat);

        // Act
        var result = await _sut.GetTree(TenantId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1, "only root node (Id=1) should be at the top level");
        result[0].Name.Should().Be("Руководство");
    }

    [Fact]
    public async Task GetTree_BuildsTreeCorrectly()
    {
        // Arrange
        var flat = FlatNodesWithHierarchy();
        _deptRepo.GetTree(TenantId).Returns(flat);

        // Act
        var result = await _sut.GetTree(TenantId);

        // Assert — root has 2 children: "Проектный отдел" and "Бухгалтерия"
        var root = result[0];
        root.Children.Should().HaveCount(2);
        root.Children.Select(c => c.Name).Should()
            .Contain(new[] { "Проектный отдел", "Бухгалтерия" });

        // "Проектный отдел" has 1 child: "ГИП группа"
        var projDept = root.Children.First(c => c.Name == "Проектный отдел");
        projDept.Children.Should().HaveCount(1);
        projDept.Children[0].Name.Should().Be("ГИП группа");
        projDept.Children[0].Children.Should().BeEmpty();

        // "Бухгалтерия" has no children
        var accDept = root.Children.First(c => c.Name == "Бухгалтерия");
        accDept.Children.Should().BeEmpty();
    }

    [Fact]
    public async Task GetTree_EmptyList_ReturnsEmptyTree()
    {
        // Arrange
        _deptRepo.GetTree(TenantId).Returns(new List<DepartmentNodeDto>());

        // Act
        var result = await _sut.GetTree(TenantId);

        // Assert
        result.Should().BeEmpty();
    }

    // ── GetFlatList ────────────────────────────────────────────────────────

    [Fact]
    public async Task GetFlatList_ReturnsAllDepartments()
    {
        // Arrange
        var expected = new List<DepartmentFlatDto>
        {
            SampleFlatDto(1),
            SampleFlatDto(2),
            SampleFlatDto(3)
        };
        _deptRepo.GetFlatList(TenantId).Returns(expected);

        // Act
        var result = await _sut.GetFlatList(TenantId);

        // Assert
        result.Should().HaveCount(3);
        result.Should().BeSameAs(expected);
        await _deptRepo.Received(1).GetFlatList(TenantId);
    }

    // ── Create ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_Valid_CreatesDepartment()
    {
        // Arrange
        var dto = SampleCreateDto();
        var createdId = 99;
        var createdDto = SampleFlatDto(createdId);

        _deptRepo.NameExists(dto.Name, dto.ParentId, TenantId).Returns(false);
        _deptRepo.CodeExists(dto.Code!, TenantId).Returns(false);
        _deptRepo.Create(dto, CompanyId, TenantId, UserId).Returns(createdId);
        _deptRepo.GetById(createdId, TenantId).Returns(createdDto);

        // Act
        var result = await _sut.Create(dto, TenantId, UserId);

        // Assert
        result.Should().BeSameAs(createdDto);
        await _deptRepo.Received(1).Create(dto, CompanyId, TenantId, UserId);
    }

    [Fact]
    public async Task Create_DuplicateName_ThrowsConflictException()
    {
        // Arrange
        var dto = SampleCreateDto();
        _deptRepo.NameExists(dto.Name, dto.ParentId, TenantId).Returns(true);

        // Act
        var act = () => _sut.Create(dto, TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*названием*");
    }

    [Fact]
    public async Task Create_DuplicateCode_ThrowsConflictException()
    {
        // Arrange
        var dto = SampleCreateDto();
        _deptRepo.NameExists(dto.Name, dto.ParentId, TenantId).Returns(false);
        _deptRepo.CodeExists(dto.Code!, TenantId).Returns(true);

        // Act
        var act = () => _sut.Create(dto, TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*Код*");
    }

    [Fact]
    public async Task Create_NullCode_SkipsCodeCheck()
    {
        // Arrange
        var dto = SampleCreateDto();
        dto.Code = null;
        var createdId = 50;

        _deptRepo.NameExists(dto.Name, dto.ParentId, TenantId).Returns(false);
        _deptRepo.Create(dto, CompanyId, TenantId, UserId).Returns(createdId);
        _deptRepo.GetById(createdId, TenantId).Returns(SampleFlatDto(createdId));

        // Act
        await _sut.Create(dto, TenantId, UserId);

        // Assert — CodeExists should NOT be called when code is null
        await _deptRepo.DidNotReceive().CodeExists(Arg.Any<string>(), Arg.Any<int>(), Arg.Any<int?>());
    }

    // ── Update ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Valid_UpdatesDepartment()
    {
        // Arrange
        var id = 5;
        var existing = SampleFlatDto(id);
        var dto = SampleUpdateDto();
        var updatedDto = SampleFlatDto(id);
        updatedDto.Name = dto.Name;

        _deptRepo.GetById(id, TenantId).Returns(existing, updatedDto);

        // Act
        var result = await _sut.Update(id, dto, TenantId, UserId);

        // Assert
        await _deptRepo.Received(1).Update(id, dto, TenantId, UserId);
        result.Name.Should().Be(dto.Name);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var id = 999;
        _deptRepo.GetById(id, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Update(id, SampleUpdateDto(), TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── Delete ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_Valid_DeletesDepartment()
    {
        // Arrange
        var id = 5;
        _deptRepo.GetById(id, TenantId).Returns(SampleFlatDto(id));
        _deptRepo.HasChildren(id, TenantId).Returns(false);
        _deptRepo.HasEmployees(id, TenantId).Returns(false);

        // Act
        await _sut.Delete(id, TenantId);

        // Assert
        await _deptRepo.Received(1).Delete(id, TenantId);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        var id = 999;
        _deptRepo.GetById(id, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Delete(id, TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task Delete_HasChildren_ThrowsConflictException()
    {
        // Arrange
        var id = 5;
        _deptRepo.GetById(id, TenantId).Returns(SampleFlatDto(id));
        _deptRepo.HasChildren(id, TenantId).Returns(true);

        // Act
        var act = () => _sut.Delete(id, TenantId);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*дочерними*");
    }

    [Fact]
    public async Task Delete_HasEmployees_ThrowsConflictException()
    {
        // Arrange
        var id = 5;
        _deptRepo.GetById(id, TenantId).Returns(SampleFlatDto(id));
        _deptRepo.HasChildren(id, TenantId).Returns(false);
        _deptRepo.HasEmployees(id, TenantId).Returns(true);

        // Act
        var act = () => _sut.Delete(id, TenantId);

        // Assert
        await act.Should().ThrowAsync<ConflictException>()
            .WithMessage("*сотрудниками*");
    }
}
