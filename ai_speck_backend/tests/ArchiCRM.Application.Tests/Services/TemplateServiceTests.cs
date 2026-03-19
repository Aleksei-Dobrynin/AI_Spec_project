using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class TemplateServiceTests
{
    private const int TenantId = 1;
    private const int UserId = 10;

    private readonly ITemplateRepository _repo;
    private readonly TemplateService _sut;

    public TemplateServiceTests()
    {
        _repo = Substitute.For<ITemplateRepository>();
        _sut = new TemplateService(_repo);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static TemplateDetailDto SampleDetail(int id = 1) => new()
    {
        Id = id,
        Name = "Шаблон проектирования",
        Code = "TPL-001",
        ContractTypeId = 1,
        ContractTypeName = "Проектирование",
        Description = "Шаблон для договоров проектирования",
        IsActive = true,
        SortOrder = 1,
        StageGroups = new List<StageGroupDetailDto>
        {
            new()
            {
                Id = 1,
                Name = "Этап 1 — Концепция",
                SortOrder = 1,
                Description = "Концептуальный этап",
                StageItems = new List<StageItemDetailDto>
                {
                    new()
                    {
                        Id = 1,
                        Name = "Эскизный проект",
                        Code = "STG-001",
                        PlannedDurationDays = 14,
                        OffsetDays = 0,
                        OffsetReference = "contract_start",
                        SpecializationId = 1,
                        SpecializationName = "Архитектура",
                        SortOrder = 1,
                        Description = "Разработка эскизного проекта",
                        RequiredDocs = new List<RequiredDocDetailDto>()
                    }
                }
            }
        },
        PaymentSchedule = new List<PaymentScheduleDetailDto>
        {
            new()
            {
                Id = 1,
                ItemTypeId = 1,
                ItemTypeName = "Аванс",
                AmountModeId = 1,
                AmountModeName = "Процент",
                AmountValue = 30m,
                PaymentTermDays = 5,
                SortOrder = 1,
                Description = "Авансовый платёж"
            }
        }
    };

    private static TemplateSaveDto SampleSaveDto() => new()
    {
        Name = "Шаблон проектирования",
        Code = "TPL-001",
        ContractTypeId = 1,
        Description = "Шаблон для договоров проектирования",
        IsActive = true,
        SortOrder = 1,
        StageGroups = new List<StageGroupSaveDto>
        {
            new()
            {
                Name = "Этап 1 — Концепция",
                SortOrder = 1,
                Description = "Концептуальный этап",
                StageItems = new List<StageItemSaveDto>
                {
                    new()
                    {
                        Name = "Эскизный проект",
                        Code = "STG-001",
                        PlannedDurationDays = 14,
                        OffsetDays = 0,
                        OffsetReference = "contract_start",
                        SpecializationId = 1,
                        SortOrder = 1,
                        Description = "Разработка эскизного проекта",
                        RequiredDocs = new List<RequiredDocSaveDto>()
                    }
                }
            }
        },
        PaymentSchedule = new List<PaymentScheduleSaveDto>
        {
            new()
            {
                ItemTypeId = 1,
                AmountModeId = 1,
                AmountValue = 30m,
                PaymentTermDays = 5,
                SortOrder = 1,
                Description = "Авансовый платёж"
            }
        }
    };

    // ── GetList ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_DefaultFilter_ReturnsPagedResponse()
    {
        // Arrange
        var filter = new TemplateFilterDto { Page = 1, PageSize = 20 };
        var expected = new PagedResponse<TemplateListDto>
        {
            Items = new List<TemplateListDto>
            {
                new()
                {
                    Id = 1,
                    Name = "Шаблон проектирования",
                    Code = "TPL-001",
                    ContractTypeId = 1,
                    ContractTypeName = "Проектирование",
                    GroupCount = 3,
                    ItemCount = 10,
                    DocCount = 5,
                    PaymentScheduleCount = 4,
                    IsActive = true
                }
            },
            Total = 1,
            Page = 1,
            PageSize = 20
        };

        _repo.GetList(filter, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(filter, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Items.Should().HaveCount(1);
        result.Total.Should().Be(1);
        await _repo.Received(1).GetList(filter, TenantId);
    }

    [Fact]
    public async Task GetList_WithFilters_PassesFiltersToRepository()
    {
        // Arrange
        var filter = new TemplateFilterDto
        {
            Search = "проект",
            IsActive = true,
            ContractTypeId = 2,
            Page = 1,
            PageSize = 10,
            Sort = "name"
        };

        var expected = new PagedResponse<TemplateListDto>
        {
            Items = new List<TemplateListDto>(),
            Total = 0,
            Page = 1,
            PageSize = 10
        };

        _repo.GetList(filter, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(filter, TenantId);

        // Assert
        result.Items.Should().BeEmpty();
        await _repo.Received(1).GetList(Arg.Is<TemplateFilterDto>(f =>
            f.Search == "проект" &&
            f.IsActive == true &&
            f.ContractTypeId == 2), TenantId);
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_Found_ReturnsTemplateDetail()
    {
        // Arrange
        var expected = SampleDetail();
        _repo.GetById(1, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetById(1, TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Id.Should().Be(1);
        result.Name.Should().Be("Шаблон проектирования");
        result.Code.Should().Be("TPL-001");
        result.StageGroups.Should().HaveCount(1);
        result.PaymentSchedule.Should().HaveCount(1);
        await _repo.Received(1).GetById(1, TenantId);
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _repo.GetById(999, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.GetById(999, TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Шаблон услуги*");
    }

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_CreatesAndReturnsDetail()
    {
        // Arrange
        var dto = SampleSaveDto();
        var createdDetail = SampleDetail(42);

        _repo.CodeExists(dto.Code, TenantId).Returns(false);
        _repo.Create(dto, TenantId, UserId).Returns(42);
        _repo.GetById(42, TenantId).Returns(createdDetail);

        // Act
        var result = await _sut.Create(dto, TenantId, UserId);

        // Assert
        result.Should().BeSameAs(createdDetail);
        result.Id.Should().Be(42);
        await _repo.Received(1).CodeExists(dto.Code, TenantId);
        await _repo.Received(1).Create(dto, TenantId, UserId);
        await _repo.Received(1).GetById(42, TenantId);
    }

    [Fact]
    public async Task Create_DuplicateCode_ThrowsConflictException()
    {
        // Arrange
        var dto = SampleSaveDto();
        _repo.CodeExists(dto.Code, TenantId).Returns(true);

        // Act
        var act = () => _sut.Create(dto, TenantId, UserId);

        // Assert
        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Message.Should().Contain(dto.Code);
        ex.Which.Code.Should().Be("CONFLICT");
        await _repo.DidNotReceive().Create(Arg.Any<TemplateSaveDto>(), Arg.Any<int>(), Arg.Any<int>());
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_UpdatesAndReturnsDetail()
    {
        // Arrange
        var existing = SampleDetail(1);
        var dto = SampleSaveDto();
        dto.Name = "Обновлённый шаблон";
        var updatedDetail = SampleDetail(1);
        updatedDetail.Name = "Обновлённый шаблон";

        _repo.GetById(1, TenantId).Returns(existing, updatedDetail);
        _repo.CodeExists(dto.Code, TenantId, 1).Returns(false);

        // Act
        var result = await _sut.Update(1, dto, TenantId, UserId);

        // Assert
        result.Name.Should().Be("Обновлённый шаблон");
        await _repo.Received(1).Update(1, dto, TenantId, UserId);
        await _repo.Received(1).CodeExists(dto.Code, TenantId, 1);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _repo.GetById(999, TenantId).ReturnsNull();
        var dto = SampleSaveDto();

        // Act
        var act = () => _sut.Update(999, dto, TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Шаблон услуги*");
        await _repo.DidNotReceive().Update(Arg.Any<int>(), Arg.Any<TemplateSaveDto>(), Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Update_DuplicateCode_ThrowsConflictException()
    {
        // Arrange
        var existing = SampleDetail(1);
        var dto = SampleSaveDto();
        dto.Code = "TPL-DUPLICATE";

        _repo.GetById(1, TenantId).Returns(existing);
        _repo.CodeExists("TPL-DUPLICATE", TenantId, 1).Returns(true);

        // Act
        var act = () => _sut.Update(1, dto, TenantId, UserId);

        // Assert
        var ex = await act.Should().ThrowAsync<ConflictException>();
        ex.Which.Message.Should().Contain("TPL-DUPLICATE");
        await _repo.DidNotReceive().Update(Arg.Any<int>(), Arg.Any<TemplateSaveDto>(), Arg.Any<int>(), Arg.Any<int>());
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_Existing_CallsRepositoryDelete()
    {
        // Arrange
        var existing = SampleDetail(1);
        _repo.GetById(1, TenantId).Returns(existing);

        // Act
        await _sut.Delete(1, TenantId);

        // Assert
        await _repo.Received(1).Delete(1, TenantId);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _repo.GetById(999, TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Delete(999, TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Шаблон услуги*");
        await _repo.DidNotReceive().Delete(Arg.Any<int>(), Arg.Any<int>());
    }

    [Fact]
    public async Task Create_CodeExistsCheckUsesNoExcludeId()
    {
        // Arrange
        var dto = SampleSaveDto();
        _repo.CodeExists(dto.Code, TenantId).Returns(false);
        _repo.Create(dto, TenantId, UserId).Returns(1);
        _repo.GetById(1, TenantId).Returns(SampleDetail(1));

        // Act
        await _sut.Create(dto, TenantId, UserId);

        // Assert — Create calls CodeExists without excludeId (default null)
        await _repo.Received(1).CodeExists(dto.Code, TenantId);
    }

    [Fact]
    public async Task Update_CodeExistsCheckUsesExcludeId()
    {
        // Arrange
        var existing = SampleDetail(5);
        var dto = SampleSaveDto();

        _repo.GetById(5, TenantId).Returns(existing);
        _repo.CodeExists(dto.Code, TenantId, 5).Returns(false);

        // Act
        await _sut.Update(5, dto, TenantId, UserId);

        // Assert — Update calls CodeExists with excludeId = id being updated
        await _repo.Received(1).CodeExists(dto.Code, TenantId, 5);
    }

    [Fact]
    public async Task GetList_EmptyResult_ReturnsEmptyPagedResponse()
    {
        // Arrange
        var filter = new TemplateFilterDto { Page = 1, PageSize = 20 };
        var expected = new PagedResponse<TemplateListDto>
        {
            Items = new List<TemplateListDto>(),
            Total = 0,
            Page = 1,
            PageSize = 20
        };

        _repo.GetList(filter, TenantId).Returns(expected);

        // Act
        var result = await _sut.GetList(filter, TenantId);

        // Assert
        result.Items.Should().BeEmpty();
        result.Total.Should().Be(0);
        result.TotalPages.Should().Be(0);
    }
}
