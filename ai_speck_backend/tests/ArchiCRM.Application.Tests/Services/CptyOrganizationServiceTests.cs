using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class CptyOrganizationServiceTests
{
    private const int TenantId = 1;
    private const int UserId = 10;

    private readonly ICptyOrganizationRepository _orgRepo;
    private readonly CptyOrganizationService _sut;

    public CptyOrganizationServiceTests()
    {
        _orgRepo = Substitute.For<ICptyOrganizationRepository>();
        _sut = new CptyOrganizationService(_orgRepo);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static CptyOrgDetailDto SampleDetail(int id = 1) => new()
    {
        Id = id,
        Name = "Алтын Строй",
        ShortName = "Алтын Строй",
        LegalFormId = 1,
        LegalFormName = "ОсОО",
        Address = "г. Бишкек, ул. Московская, 154",
        Inn = "01234567890123",
        Okpo = "12345678",
        DirectorName = "Асанов Мирбек Жолдошович",
        Phone = "+996 312 60-10-20",
        Email = "info@altyn-stroy.kg",
        IsActive = true,
        BankAccounts = []
    };

    private static CptyOrgCreateDto SampleCreate() => new()
    {
        Name = "Новая Компания",
        ShortName = "НовКомп",
        LegalFormId = 1,
        Address = "г. Бишкек, ул. Примерная, 1",
        Inn = "09999999999999",
        Okpo = "99999999",
        DirectorName = "Иванов И.И.",
        Phone = "+996 312 00-00-00",
        Email = "info@example.kg",
        BankAccounts = []
    };

    private static CptyOrgUpdateDto SampleUpdate() => new()
    {
        Name = "Алтын Строй (обновлено)",
        ShortName = "Алтын Строй",
        LegalFormId = 1,
        Address = "г. Бишкек, ул. Московская, 154, оф. 13",
        Inn = "01234567890123",
        Okpo = "12345678",
        DirectorName = "Новый Директор",
        Phone = "+996 312 60-10-21",
        Email = "info2@altyn-stroy.kg",
        IsActive = true,
        BankAccounts = []
    };

    // ── GetList ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_ReturnsPagedResponse()
    {
        var paged = new PagedResponse<CptyOrgListDto>
        {
            Items = [new CptyOrgListDto { Id = 1, Name = "Алтын Строй" }],
            Total = 1, Page = 1, PageSize = 20
        };

        _orgRepo.GetList(Arg.Any<CptyOrgFilterDto>(), TenantId).Returns(paged);

        var result = await _sut.GetList(new CptyOrgFilterDto());

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_ReturnsDetail()
    {
        _orgRepo.GetById(1, TenantId).Returns(SampleDetail());

        var result = await _sut.GetById(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.Name.Should().Be("Алтын Строй");
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        _orgRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.GetById(999);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_ReturnsCreatedOrg()
    {
        var dto = SampleCreate();
        _orgRepo.ExistsByInn(dto.Inn, TenantId, null).Returns(false);
        _orgRepo.Create(dto, TenantId, UserId).Returns(10);
        _orgRepo.GetById(10, TenantId).Returns(SampleDetail(10));

        var result = await _sut.Create(dto, UserId);

        result.Should().NotBeNull();
        result.Id.Should().Be(10);
    }

    [Fact]
    public async Task Create_DuplicateInn_ThrowsConflictException()
    {
        var dto = SampleCreate();
        _orgRepo.ExistsByInn(dto.Inn, TenantId, null).Returns(true);

        Func<Task> act = () => _sut.Create(dto, UserId);

        await act.Should().ThrowAsync<ConflictException>();
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_ReturnsUpdatedOrg()
    {
        var dto = SampleUpdate();
        _orgRepo.GetById(1, TenantId).Returns(SampleDetail());
        _orgRepo.ExistsByInn(dto.Inn, TenantId, 1).Returns(false);
        _orgRepo.GetById(1, TenantId).Returns(SampleDetail());

        var result = await _sut.Update(1, dto, UserId);

        result.Should().NotBeNull();
        await _orgRepo.Received(1).Update(1, dto, TenantId, UserId);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        _orgRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.Update(999, SampleUpdate(), UserId);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    [Fact]
    public async Task Update_DuplicateInn_ThrowsConflictException()
    {
        var dto = SampleUpdate();
        _orgRepo.GetById(1, TenantId).Returns(SampleDetail());
        _orgRepo.ExistsByInn(dto.Inn, TenantId, 1).Returns(true);

        Func<Task> act = () => _sut.Update(1, dto, UserId);

        await act.Should().ThrowAsync<ConflictException>();
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_CallsRepository()
    {
        _orgRepo.GetById(1, TenantId).Returns(SampleDetail());

        await _sut.Delete(1);

        await _orgRepo.Received(1).Delete(1, TenantId);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsEntityNotFoundException()
    {
        _orgRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.Delete(999);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }
}
