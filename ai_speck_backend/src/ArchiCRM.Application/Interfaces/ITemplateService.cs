using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;

namespace ArchiCRM.Application.Interfaces;

public interface ITemplateService
{
    Task<PagedResponse<TemplateListDto>> GetList(TemplateFilterDto filter, int tenantId);
    Task<TemplateDetailDto> GetById(int id, int tenantId);
    Task<TemplateDetailDto> Create(TemplateSaveDto dto, int tenantId, int userId);
    Task<TemplateDetailDto> Update(int id, TemplateSaveDto dto, int tenantId, int userId);
    Task Delete(int id, int tenantId);
}
