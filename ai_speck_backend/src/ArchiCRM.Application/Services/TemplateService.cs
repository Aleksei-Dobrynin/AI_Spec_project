using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class TemplateService : ITemplateService
{
    private const int TenantId = 1;

    private readonly ITemplateRepository _repo;

    public TemplateService(ITemplateRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResponse<TemplateListDto>> GetList(TemplateFilterDto filter, int tenantId)
    {
        return await _repo.GetList(filter, TenantId);
    }

    public async Task<TemplateDetailDto> GetById(int id, int tenantId)
    {
        return await _repo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Шаблон услуги", id);
    }

    public async Task<TemplateDetailDto> Create(TemplateSaveDto dto, int tenantId, int userId)
    {
        if (await _repo.CodeExists(dto.Code, TenantId))
            throw new ConflictException($"Шаблон с кодом '{dto.Code}' уже существует");

        var id = await _repo.Create(dto, TenantId, userId);
        return await GetById(id, TenantId);
    }

    public async Task<TemplateDetailDto> Update(int id, TemplateSaveDto dto, int tenantId, int userId)
    {
        _ = await _repo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Шаблон услуги", id);

        if (await _repo.CodeExists(dto.Code, TenantId, id))
            throw new ConflictException($"Шаблон с кодом '{dto.Code}' уже существует");

        await _repo.Update(id, dto, TenantId, userId);
        return await GetById(id, TenantId);
    }

    public async Task Delete(int id, int tenantId)
    {
        _ = await _repo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Шаблон услуги", id);

        await _repo.Delete(id, TenantId);
    }
}
