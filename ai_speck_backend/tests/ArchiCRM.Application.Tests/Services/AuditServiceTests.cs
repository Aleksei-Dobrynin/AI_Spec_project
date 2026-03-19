using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using FluentAssertions;
using NSubstitute;

namespace ArchiCRM.Application.Tests.Services;

public class AuditServiceTests
{
    private readonly IAuditRepository _auditRepo;
    private readonly AuditService _sut;

    public AuditServiceTests()
    {
        _auditRepo = Substitute.For<IAuditRepository>();
        _sut = new AuditService(_auditRepo);
    }

    // ── Log ─────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Log_ValidEntry_CallsInsertAsync()
    {
        // Arrange
        var entry = new AuditEntry
        {
            TenantId = 1,
            UserId = 10,
            Action = "CREATE",
            EntityTable = "org_employee",
            EntityId = 5,
            NewValues = "{\"name\":\"Иванов\"}",
            IpAddress = "192.168.1.1",
            UserAgent = "Mozilla/5.0"
        };

        // Act
        await _sut.Log(entry);

        // Assert
        await _auditRepo.Received(1).InsertAsync(entry);
    }

    [Fact]
    public async Task Log_MinimalEntry_CallsInsertAsync()
    {
        // Arrange
        var entry = new AuditEntry
        {
            Action = "DELETE",
            EntityTable = "cont_contract",
            EntityId = 99
        };

        // Act
        await _sut.Log(entry);

        // Assert
        await _auditRepo.Received(1).InsertAsync(Arg.Is<AuditEntry>(e =>
            e.Action == "DELETE" &&
            e.EntityTable == "cont_contract" &&
            e.EntityId == 99));
    }

    // ── GetList ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_DefaultFilter_ReturnsPagedResponse()
    {
        // Arrange
        var filter = new AuditFilterDto { Page = 1, PageSize = 20 };
        var expected = new PagedResponse<AuditEntryDto>
        {
            Items = new List<AuditEntryDto>
            {
                new()
                {
                    Id = 1,
                    UserId = 10,
                    UserLogin = "admin",
                    Action = "CREATE",
                    EntityTable = "org_employee",
                    EntityId = 5,
                    CreatedAt = DateTime.UtcNow
                },
                new()
                {
                    Id = 2,
                    UserId = 10,
                    UserLogin = "admin",
                    Action = "UPDATE",
                    EntityTable = "org_employee",
                    EntityId = 5,
                    CreatedAt = DateTime.UtcNow
                }
            },
            Total = 2,
            Page = 1,
            PageSize = 20
        };

        _auditRepo.GetListAsync(filter).Returns(expected);

        // Act
        var result = await _sut.GetList(filter);

        // Assert
        result.Should().BeSameAs(expected);
        result.Items.Should().HaveCount(2);
        result.Total.Should().Be(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(20);
        await _auditRepo.Received(1).GetListAsync(filter);
    }

    [Fact]
    public async Task GetList_WithActionFilter_PassesFilterToRepository()
    {
        // Arrange
        var filter = new AuditFilterDto
        {
            Action = "CREATE",
            Page = 1,
            PageSize = 10
        };

        var expected = new PagedResponse<AuditEntryDto>
        {
            Items = new List<AuditEntryDto>
            {
                new()
                {
                    Id = 1,
                    Action = "CREATE",
                    EntityTable = "org_employee",
                    EntityId = 5,
                    CreatedAt = DateTime.UtcNow
                }
            },
            Total = 1,
            Page = 1,
            PageSize = 10
        };

        _auditRepo.GetListAsync(filter).Returns(expected);

        // Act
        var result = await _sut.GetList(filter);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items[0].Action.Should().Be("CREATE");
        await _auditRepo.Received(1).GetListAsync(Arg.Is<AuditFilterDto>(f =>
            f.Action == "CREATE" && f.Page == 1 && f.PageSize == 10));
    }

    [Fact]
    public async Task GetList_WithDateAndUserFilters_PassesAllFiltersToRepository()
    {
        // Arrange
        var dateFrom = new DateTime(2025, 1, 1);
        var dateTo = new DateTime(2025, 12, 31);
        var filter = new AuditFilterDto
        {
            UserId = 10,
            EntityTable = "org_employee",
            DateFrom = dateFrom,
            DateTo = dateTo,
            Page = 2,
            PageSize = 5
        };

        var expected = new PagedResponse<AuditEntryDto>
        {
            Items = new List<AuditEntryDto>(),
            Total = 15,
            Page = 2,
            PageSize = 5
        };

        _auditRepo.GetListAsync(filter).Returns(expected);

        // Act
        var result = await _sut.GetList(filter);

        // Assert
        result.Total.Should().Be(15);
        result.Page.Should().Be(2);
        result.Items.Should().BeEmpty();
        await _auditRepo.Received(1).GetListAsync(Arg.Is<AuditFilterDto>(f =>
            f.UserId == 10 &&
            f.EntityTable == "org_employee" &&
            f.DateFrom == dateFrom &&
            f.DateTo == dateTo &&
            f.Page == 2 &&
            f.PageSize == 5));
    }

    [Fact]
    public async Task GetList_EmptyResult_ReturnsEmptyPagedResponse()
    {
        // Arrange
        var filter = new AuditFilterDto { Page = 1, PageSize = 20 };
        var expected = new PagedResponse<AuditEntryDto>
        {
            Items = new List<AuditEntryDto>(),
            Total = 0,
            Page = 1,
            PageSize = 20
        };

        _auditRepo.GetListAsync(filter).Returns(expected);

        // Act
        var result = await _sut.GetList(filter);

        // Assert
        result.Items.Should().BeEmpty();
        result.Total.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }
}
