using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;

namespace ArchiCRM.Application.Interfaces;

public interface IAuditService
{
    Task Log(AuditEntry entry);
    Task<PagedResponse<AuditEntryDto>> GetList(AuditFilterDto filter);
}
