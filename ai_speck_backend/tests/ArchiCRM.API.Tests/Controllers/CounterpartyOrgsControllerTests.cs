using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Domain.Exceptions;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace ArchiCRM.API.Tests.Controllers;

[Collection("API")]
public class CounterpartyOrgsControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CounterpartyOrgsControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
        TestAuthHandler.Reset();
        TestAuthHandler.Permissions =
        [
            "counterparties.read", "counterparties.create",
            "counterparties.update", "counterparties.delete"
        ];
    }

    public void Dispose() => _client.Dispose();

    // ── GET /api/counterparties/orgs ─────────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        var paged = new PagedResponse<CptyOrgListDto>
        {
            Items = [new CptyOrgListDto { Id = 1, Name = "Алтын Строй", IsActive = true }],
            Total = 1, Page = 1, PageSize = 20
        };

        _factory.MockCptyOrganizationService
            .GetList(Arg.Any<CptyOrgFilterDto>())
            .Returns(paged);

        var response = await _client.GetAsync("/api/counterparties/orgs");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResponse<CptyOrgListDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
    }

    // ── GET /api/counterparties/orgs/{id} ────────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        var org = new CptyOrgDetailDto
        {
            Id = 1, Name = "Алтын Строй", Inn = "01234567890123", IsActive = true
        };

        _factory.MockCptyOrganizationService.GetById(1).Returns(org);

        var response = await _client.GetAsync("/api/counterparties/orgs/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CptyOrgDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        _factory.MockCptyOrganizationService
            .GetById(999)
            .Throws(new EntityNotFoundException("Организация", 999));

        var response = await _client.GetAsync("/api/counterparties/orgs/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── POST /api/counterparties/orgs ────────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        TestAuthHandler.UserId = 1;

        var created = new CptyOrgDetailDto
        {
            Id = 10, Name = "Новая Компания", Inn = "09999999999999", IsActive = true
        };

        _factory.MockCptyOrganizationService
            .Create(Arg.Any<CptyOrgCreateDto>(), 1)
            .Returns(created);

        var body = new CptyOrgCreateDto
        {
            Name = "Новая Компания", ShortName = "НовКомп", LegalFormId = 1,
            Address = "г. Бишкек", Inn = "09999999999999",
            DirectorName = "Иванов И.И.", Phone = "+996 312 00-00-00",
            Email = "info@example.kg"
        };

        var response = await _client.PostAsJsonAsync("/api/counterparties/orgs", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/counterparties/orgs/10", response.Headers.Location?.ToString() ?? "");
    }

    [Fact]
    public async Task Create_DuplicateInn_Returns409()
    {
        TestAuthHandler.UserId = 1;

        _factory.MockCptyOrganizationService
            .Create(Arg.Any<CptyOrgCreateDto>(), 1)
            .Throws(new ConflictException("Контрагент с таким ИНН уже существует"));

        var body = new CptyOrgCreateDto
        {
            Name = "Дубль", ShortName = "Дубль", LegalFormId = 1,
            Address = "г. Бишкек", Inn = "01234567890123",
            DirectorName = "Директор", Phone = "+996 312 00-00-01", Email = "dup@example.kg"
        };

        var response = await _client.PostAsJsonAsync("/api/counterparties/orgs", body);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    // ── PUT /api/counterparties/orgs/{id} ────────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        TestAuthHandler.UserId = 1;

        var updated = new CptyOrgDetailDto
        {
            Id = 1, Name = "Алтын Строй (обновлено)", Inn = "01234567890123", IsActive = true
        };

        _factory.MockCptyOrganizationService
            .Update(1, Arg.Any<CptyOrgUpdateDto>(), 1)
            .Returns(updated);

        var body = new CptyOrgUpdateDto
        {
            Name = "Алтын Строй (обновлено)", ShortName = "Алтын", LegalFormId = 1,
            Address = "г. Бишкек", Inn = "01234567890123", IsActive = true,
            DirectorName = "Асанов М.Ж.", Phone = "+996 312 60-10-21", Email = "info2@altyn.kg"
        };

        var response = await _client.PutAsJsonAsync("/api/counterparties/orgs/1", body);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ── DELETE /api/counterparties/orgs/{id} ─────────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        var response = await _client.DeleteAsync("/api/counterparties/orgs/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockCptyOrganizationService.Received(1).Delete(1);
    }

    // ── Auth / Permission ────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_NotAuthenticated_Returns401()
    {
        TestAuthHandler.IsAuthenticated = false;
        var response = await _client.GetAsync("/api/counterparties/orgs");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        TestAuthHandler.Permissions = ["employees.read"];
        var response = await _client.GetAsync("/api/counterparties/orgs");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
