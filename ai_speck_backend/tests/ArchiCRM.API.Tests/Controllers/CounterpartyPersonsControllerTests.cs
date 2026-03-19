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
public class CounterpartyPersonsControllerTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNameCaseInsensitive = true };
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CounterpartyPersonsControllerTests(CustomWebApplicationFactory factory)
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

    // ── GET /api/counterparties/persons ──────────────────────────────────────

    [Fact]
    public async Task GetList_Returns200WithPagedResponse()
    {
        var paged = new PagedResponse<CptyPersonListDto>
        {
            Items =
            [
                new CptyPersonListDto
                {
                    Id = 1, LastName = "Асанов", FirstName = "Марат", MiddleName = "Бекович",
                    Inn = "11111111111111", BirthDate = new DateTime(1985, 4, 12)
                }
            ],
            Total = 1, Page = 1, PageSize = 20
        };

        _factory.MockCptyPersonService
            .GetList(Arg.Any<CptyPersonFilterDto>())
            .Returns(paged);

        var response = await _client.GetAsync("/api/counterparties/persons");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<PagedResponse<CptyPersonListDto>>(JsonOpts);
        Assert.NotNull(result);
        Assert.Single(result.Items);
    }

    // ── GET /api/counterparties/persons/{id} ─────────────────────────────────

    [Fact]
    public async Task GetById_ExistingId_Returns200()
    {
        var person = new CptyPersonDetailDto
        {
            Id = 1, LastName = "Асанов", FirstName = "Марат", MiddleName = "Бекович",
            Inn = "11111111111111", BirthDate = new DateTime(1985, 4, 12),
            PassportId = "AN1234567", PassportIssuedBy = "МВД КР",
            PassportIssuedDate = new DateTime(2010, 6, 15),
            Phone = "+996 700 11-11-11", Email = "marat@mail.ru",
            Address = "г. Бишкек, ул. Садовая, 5"
        };

        _factory.MockCptyPersonService.GetById(1).Returns(person);

        var response = await _client.GetAsync("/api/counterparties/persons/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<CptyPersonDetailDto>(JsonOpts);
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Асанов", result.LastName);
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        _factory.MockCptyPersonService
            .GetById(999)
            .Throws(new EntityNotFoundException("Физлицо", 999));

        var response = await _client.GetAsync("/api/counterparties/persons/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── POST /api/counterparties/persons ─────────────────────────────────────

    [Fact]
    public async Task Create_ValidDto_Returns201()
    {
        TestAuthHandler.UserId = 1;

        var created = new CptyPersonDetailDto
        {
            Id = 20, LastName = "Новый", FirstName = "Пользователь", MiddleName = "",
            Inn = "88888888888888", BirthDate = new DateTime(1990, 1, 15),
            PassportId = "XN0000001", PassportIssuedBy = "МВД КР",
            PassportIssuedDate = new DateTime(2015, 5, 20),
            Phone = "+996 700 88-88-88", Email = "test@example.kg",
            Address = "г. Бишкек, ул. Тестовая, 1"
        };

        _factory.MockCptyPersonService
            .Create(Arg.Any<CptyPersonCreateDto>(), 1)
            .Returns(created);

        var body = new CptyPersonCreateDto
        {
            LastName = "Новый", FirstName = "Пользователь", MiddleName = "",
            BirthDate = new DateTime(1990, 1, 15),
            PassportId = "XN0000001", PassportIssuedBy = "МВД КР",
            PassportIssuedDate = new DateTime(2015, 5, 20),
            Inn = "88888888888888", Phone = "+996 700 88-88-88",
            Email = "test@example.kg", Address = "г. Бишкек, ул. Тестовая, 1"
        };

        var response = await _client.PostAsJsonAsync("/api/counterparties/persons", body);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/counterparties/persons/20", response.Headers.Location?.ToString() ?? "");
    }

    // ── PUT /api/counterparties/persons/{id} ─────────────────────────────────

    [Fact]
    public async Task Update_ValidDto_Returns200()
    {
        TestAuthHandler.UserId = 1;

        var updated = new CptyPersonDetailDto
        {
            Id = 1, LastName = "Асанов", FirstName = "Марат", MiddleName = "Бекович",
            Inn = "11111111111111", BirthDate = new DateTime(1985, 4, 12),
            PassportId = "AN1234567", PassportIssuedBy = "МВД КР",
            PassportIssuedDate = new DateTime(2010, 6, 15),
            Phone = "+996 700 11-11-12", Email = "marat2@mail.ru",
            Address = "г. Бишкек, ул. Садовая, 6"
        };

        _factory.MockCptyPersonService
            .Update(1, Arg.Any<CptyPersonCreateDto>(), 1)
            .Returns(updated);

        var body = new CptyPersonCreateDto
        {
            LastName = "Асанов", FirstName = "Марат", MiddleName = "Бекович",
            BirthDate = new DateTime(1985, 4, 12),
            PassportId = "AN1234567", PassportIssuedBy = "МВД КР",
            PassportIssuedDate = new DateTime(2010, 6, 15),
            Inn = "11111111111111", Phone = "+996 700 11-11-12",
            Email = "marat2@mail.ru", Address = "г. Бишкек, ул. Садовая, 6"
        };

        var response = await _client.PutAsJsonAsync("/api/counterparties/persons/1", body);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    // ── DELETE /api/counterparties/persons/{id} ──────────────────────────────

    [Fact]
    public async Task Delete_ExistingId_Returns204()
    {
        var response = await _client.DeleteAsync("/api/counterparties/persons/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await _factory.MockCptyPersonService.Received(1).Delete(1);
    }

    [Fact]
    public async Task Delete_NotFound_Returns404()
    {
        _factory.MockCptyPersonService
            .Delete(999)
            .Throws(new EntityNotFoundException("Физлицо", 999));

        var response = await _client.DeleteAsync("/api/counterparties/persons/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    // ── Auth / Permission ────────────────────────────────────────────────────

    [Fact]
    public async Task GetList_NotAuthenticated_Returns401()
    {
        TestAuthHandler.IsAuthenticated = false;
        var response = await _client.GetAsync("/api/counterparties/persons");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetList_NoPermission_Returns403()
    {
        TestAuthHandler.Permissions = ["employees.read"];
        var response = await _client.GetAsync("/api/counterparties/persons");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
