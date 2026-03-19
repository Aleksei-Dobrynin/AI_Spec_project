using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;

namespace ArchiCRM.Application.Interfaces;

public interface IAuditRepository
{
    Task InsertAsync(AuditEntry entry);
    Task<PagedResponse<AuditEntryDto>> GetListAsync(AuditFilterDto filter);
}
