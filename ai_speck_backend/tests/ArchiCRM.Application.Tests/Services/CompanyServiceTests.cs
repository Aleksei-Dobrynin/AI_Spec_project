using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Application.Services;
using ArchiCRM.Domain.Exceptions;
using FluentAssertions;
using NSubstitute;
using NSubstitute.ReturnsExtensions;

namespace ArchiCRM.Application.Tests.Services;

public class CompanyServiceTests
{
    private const int TenantId = 1;
    private const int UserId = 10;

    private readonly ICompanyRepository _companyRepo;
    private readonly IFileStorageService _fileStorage;
    private readonly CompanyService _sut;

    public CompanyServiceTests()
    {
        _companyRepo = Substitute.For<ICompanyRepository>();
        _fileStorage = Substitute.For<IFileStorageService>();
        _sut = new CompanyService(_companyRepo, _fileStorage);
    }

    // ── Helpers ────────────────────────────────────────────────────────────

    private static CompanyDetailDto SampleCompanyDetail() => new()
    {
        Id = 1,
        Name = "ООО АрхиПроект",
        ShortName = "АрхиПроект",
        LegalFormId = 1,
        LegalFormName = "ООО",
        Inn = "12345678901234",
        Okpo = "12345678",
        Address = "г. Бишкек, ул. Строительная, 1",
        HeadOfOrgId = 5,
        HeadOfOrgName = "Иванов И.И.",
        Phone = "+996555123456",
        Email = "info@archiproject.kg",
        LogoUrl = "/uploads/company/logo.png",
        BankAccounts = new List<BankAccountDto>
        {
            new()
            {
                Id = 1,
                BankName = "Оптима Банк",
                BankAccount = "1234567890",
                Bik = "123456",
                CurrencyId = 1,
                CurrencyCode = "KGS",
                IsPrimary = true,
                IsActive = true
            }
        }
    };

    private static CompanyUpdateDto SampleUpdateDto() => new()
    {
        Name = "ООО АрхиПроект Обновлённый",
        ShortName = "АрхиПроект",
        LegalFormId = 1,
        Inn = "12345678901234",
        Okpo = "12345678",
        Address = "г. Бишкек, ул. Новая, 2",
        HeadOfOrgId = 5,
        Phone = "+996555123456",
        Email = "info@archiproject.kg",
        BankAccounts = new List<BankAccountUpdateDto>
        {
            new()
            {
                Id = 1,
                BankName = "Оптима Банк",
                BankAccount = "1234567890",
                Bik = "123456",
                CurrencyId = 1,
                IsPrimary = true
            }
        }
    };

    // ── Get ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Get_Found_ReturnsCompanyDetail()
    {
        // Arrange
        var expected = SampleCompanyDetail();
        _companyRepo.GetByTenant(TenantId).Returns(expected);

        // Act
        var result = await _sut.Get(TenantId);

        // Assert
        result.Should().BeSameAs(expected);
        result.Name.Should().Be("ООО АрхиПроект");
        result.BankAccounts.Should().HaveCount(1);
        await _companyRepo.Received(1).GetByTenant(TenantId);
    }

    [Fact]
    public async Task Get_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _companyRepo.GetByTenant(TenantId).ReturnsNull();

        // Act
        var act = () => _sut.Get(TenantId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage("*Компания*");
    }

    // ── Update ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task Update_Valid_UpdatesCompany()
    {
        // Arrange
        var existing = SampleCompanyDetail();
        var dto = SampleUpdateDto();
        var updated = SampleCompanyDetail();
        updated.Name = dto.Name;

        // First call returns existing (for the check), second call returns updated (after update)
        _companyRepo.GetByTenant(TenantId).Returns(existing, updated);

        // Act
        var result = await _sut.Update(dto, TenantId, UserId);

        // Assert
        await _companyRepo.Received(1).Update(dto, existing.Id, TenantId, UserId);
        await _companyRepo.Received(1).UpdateBankAccounts(dto.BankAccounts, existing.Id, TenantId);
        result.Should().BeSameAs(updated);
    }

    [Fact]
    public async Task Update_WithBankAccounts_SavesBankAccounts()
    {
        // Arrange
        var existing = SampleCompanyDetail();
        var dto = SampleUpdateDto();
        dto.BankAccounts = new List<BankAccountUpdateDto>
        {
            new()
            {
                Id = 1,
                BankName = "Оптима Банк",
                BankAccount = "1234567890",
                IsPrimary = true
            },
            new()
            {
                Id = 0,
                BankName = "РСК Банк",
                BankAccount = "0987654321",
                IsPrimary = false
            }
        };

        _companyRepo.GetByTenant(TenantId).Returns(existing);

        // Act
        await _sut.Update(dto, TenantId, UserId);

        // Assert
        await _companyRepo.Received(1).UpdateBankAccounts(
            Arg.Is<List<BankAccountUpdateDto>>(list => list.Count == 2),
            existing.Id,
            TenantId);
    }

    [Fact]
    public async Task Update_NotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _companyRepo.GetByTenant(TenantId).ReturnsNull();
        var dto = SampleUpdateDto();

        // Act
        var act = () => _sut.Update(dto, TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }

    // ── UploadLogo ─────────────────────────────────────────────────────────

    [Fact]
    public async Task UploadLogo_Valid_ReturnsUrl()
    {
        // Arrange
        var existing = SampleCompanyDetail();
        _companyRepo.GetByTenant(TenantId).Returns(existing);

        var expectedPath = "/uploads/company/new-logo.png";
        using var stream = new MemoryStream();
        var fileName = "new-logo.png";
        var contentType = "image/png";

        _fileStorage.SaveFile(stream, fileName, "company").Returns(expectedPath);

        // Act
        var result = await _sut.UploadLogo(stream, fileName, contentType, TenantId, UserId);

        // Assert
        result.Should().Be(expectedPath);
        await _fileStorage.Received(1).SaveFile(stream, fileName, "company");
        await _companyRepo.Received(1).UpdateLogo(existing.Id, expectedPath, TenantId);
    }

    [Fact]
    public async Task UploadLogo_CompanyNotFound_ThrowsEntityNotFoundException()
    {
        // Arrange
        _companyRepo.GetByTenant(TenantId).ReturnsNull();
        using var stream = new MemoryStream();

        // Act
        var act = () => _sut.UploadLogo(stream, "logo.png", "image/png", TenantId, UserId);

        // Assert
        await act.Should().ThrowAsync<EntityNotFoundException>();
    }
}
