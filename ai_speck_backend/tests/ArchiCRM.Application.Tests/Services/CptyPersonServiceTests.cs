using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class CptyPersonServiceTests
{
    private const int TenantId = 1;
    private const int UserId = 10;

    private readonly ICptyPersonRepository _personRepo;
    private readonly CptyPersonService _sut;

    public CptyPersonServiceTests()
    {
        _personRepo = Substitute.For<ICptyPersonRepository>();
        _sut = new CptyPersonService(_personRepo);
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private static CptyPersonDetailDto SampleDetail(int id = 1) => new()
    {
        Id = id,
        LastName = "Асанов",
        FirstName = "Марат",
        MiddleName = "Бекович",
        BirthDate = new DateTime(1985, 4, 12),
        PassportId = "AN1234567",
        PassportIssuedBy = "МВД КР, Первомайский район",
        PassportIssuedDate = new DateTime(2010, 6, 15),
        Inn = "11111111111111",
        Phone = "+996 700 11-11-11",
        Email = "marat.asanov@mail.ru",
        Address = "г. Бишкек, ул. Садовая, 5, кв. 22"
    };

    private static CptyPersonCreateDto SampleCreate() => new()
    {
        LastName = "Новый",
        FirstName = "Пользователь",
        MiddleName = "",
        BirthDate = new DateTime(1990, 1, 15),
        PassportId = "XN0000001",
        PassportIssuedBy = "МВД КР, Ленинский район",
        PassportIssuedDate = new DateTime(2015, 5, 20),
        Inn = "88888888888888",
        Phone = "+996 700 88-88-88",
        Email = "test@example.kg",
        Address = "г. Бишкек, ул. Тестовая, 1"
    };

    // ── GetList ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_ReturnsPagedResponse()
    {
        var paged = new PagedResponse<CptyPersonListDto>
        {
            Items = [new CptyPersonListDto { Id = 1, LastName = "Асанов", FirstName = "Марат" }],
            Total = 1, Page = 1, PageSize = 20
        };

        _personRepo.GetList(Arg.Any<CptyPersonFilterDto>(), TenantId).Returns(paged);

        var result = await _sut.GetList(new CptyPersonFilterDto());

        result.Should().NotBeNull();
        result.Items.Should().HaveCount(1);
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_ReturnsDetail()
    {
        _personRepo.GetById(1, TenantId).Returns(SampleDetail());

        var result = await _sut.GetById(1);

        result.Should().NotBeNull();
        result.Id.Should().Be(1);
        result.LastName.Should().Be("Асанов");
    }

    [Fact]
    public async Task GetById_NotFound_ThrowsEntityNotFoundException()
    {
        _personRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.GetById(999);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_ReturnsCreatedPerson()
    {
        var dto = SampleCreate();
        _personRepo.Create(dto, TenantId, UserId).Returns(20);
        _personRepo.GetById(20, TenantId).Returns(SampleDetail(20));

        var result = await _sut.Create(dto, UserId);

        result.Should().NotBeNull();
        result.Id.Should().Be(20);
    }

    [Fact]
    public async Task Create_NullMiddleName_NormalizesToEmptyString()
    {
        var dto = SampleCreate();
        dto.MiddleName = null!;

        _personRepo.Create(Arg.Any<CptyPersonCreateDto>(), TenantId, UserId).Returns(20);
        _personRepo.GetById(20, TenantId).Returns(SampleDetail(20));

        await _sut.Create(dto, UserId);

        dto.MiddleName.Should().Be(string.Empty);
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_ReturnsUpdatedPerson()
    {
        var dto = SampleCreate();
        _personRepo.GetById(1, TenantId).Returns(SampleDetail());
        _personRepo.GetById(1, TenantId).Returns(SampleDetail());

        var result = await _sut.Update(1, dto, UserId);

        result.Should().NotBeNull();
        await _personRepo.Received(1).Update(1, dto, TenantId, UserId);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        _personRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.Update(999, SampleCreate(), UserId);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_CallsRepository()
    {
        _personRepo.GetById(1, TenantId).Returns(SampleDetail());

        await _sut.Delete(1);

        await _personRepo.Received(1).Delete(1, TenantId);
    }

    [Fact]
    public async Task Delete_NotFound_ThrowsEntityNotFoundException()
    {
        _personRepo.GetById(999, TenantId).ReturnsNull();

        Func<Task> act = () => _sut.Delete(999);

        await act.Should().ThrowAsync<EntityNotFoundException>();
    }
}
