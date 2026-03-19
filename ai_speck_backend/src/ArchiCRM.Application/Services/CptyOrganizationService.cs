using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class CptyOrganizationService : ICptyOrganizationService
{
    private const int TenantId = 1;

    private readonly ICptyOrganizationRepository _orgRepo;

    public CptyOrganizationService(ICptyOrganizationRepository orgRepo)
    {
        _orgRepo = orgRepo;
    }

    public async Task<PagedResponse<CptyOrgListDto>> GetList(CptyOrgFilterDto filter)
    {
        return await _orgRepo.GetList(filter, TenantId);
    }

    public async Task<CptyOrgDetailDto> GetById(int id)
    {
        return await _orgRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Организация", id);
    }

    public async Task<CptyOrgDetailDto> Create(CptyOrgCreateDto dto, int userId)
    {
        var duplicate = await _orgRepo.ExistsByInn(dto.Inn, TenantId);
        if (duplicate)
            throw new ConflictException($"Контрагент с ИНН '{dto.Inn}' уже существует");

        var id = await _orgRepo.Create(dto, TenantId, userId);

        if (dto.BankAccounts.Count > 0)
            await _orgRepo.SaveBankAccounts(id, dto.BankAccounts, TenantId, userId);

        return await GetById(id);
    }

    public async Task<CptyOrgDetailDto> Update(int id, CptyOrgUpdateDto dto, int userId)
    {
        _ = await _orgRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Организация", id);

        var duplicate = await _orgRepo.ExistsByInn(dto.Inn, TenantId, excludeId: id);
        if (duplicate)
            throw new ConflictException($"Контрагент с ИНН '{dto.Inn}' уже существует");

        await _orgRepo.Update(id, dto, TenantId, userId);
        await _orgRepo.SaveBankAccounts(id, dto.BankAccounts, TenantId, userId);

        return await GetById(id);
    }

    public async Task Delete(int id)
    {
        _ = await _orgRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Организация", id);

        await _orgRepo.Delete(id, TenantId);
    }
}
