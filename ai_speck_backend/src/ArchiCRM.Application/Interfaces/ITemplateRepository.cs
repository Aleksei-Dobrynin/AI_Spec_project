using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;

namespace ArchiCRM.Application.Interfaces;

public interface ITemplateRepository
{
    Task<PagedResponse<TemplateListDto>> GetList(TemplateFilterDto filter, int tenantId);
    Task<TemplateDetailDto?> GetById(int id, int tenantId);
    Task<int> Create(TemplateSaveDto dto, int tenantId, int userId);
    Task Update(int id, TemplateSaveDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
    Task<bool> CodeExists(string code, int tenantId, int? excludeId = null);
}
