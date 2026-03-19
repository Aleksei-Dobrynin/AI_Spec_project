using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Counterparty;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class CptyPersonService : ICptyPersonService
{
    private const int TenantId = 1;

    private readonly ICptyPersonRepository _personRepo;

    public CptyPersonService(ICptyPersonRepository personRepo)
    {
        _personRepo = personRepo;
    }

    public async Task<PagedResponse<CptyPersonListDto>> GetList(CptyPersonFilterDto filter)
    {
        return await _personRepo.GetList(filter, TenantId);
    }

    public async Task<CptyPersonDetailDto> GetById(int id)
    {
        return await _personRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Физлицо", id);
    }

    public async Task<CptyPersonDetailDto> Create(CptyPersonCreateDto dto, int userId)
    {
        // Ensure middleName is never null (NOT NULL in DB)
        dto.MiddleName = dto.MiddleName ?? string.Empty;

        var id = await _personRepo.Create(dto, TenantId, userId);
        return await GetById(id);
    }

    public async Task<CptyPersonDetailDto> Update(int id, CptyPersonCreateDto dto, int userId)
    {
        _ = await _personRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Физлицо", id);

        dto.MiddleName = dto.MiddleName ?? string.Empty;

        await _personRepo.Update(id, dto, TenantId, userId);
        return await GetById(id);
    }

    public async Task Delete(int id)
    {
        _ = await _personRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Физлицо", id);

        await _personRepo.Delete(id, TenantId);
    }
}
