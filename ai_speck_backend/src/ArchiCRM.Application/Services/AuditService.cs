using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _auditRepo;

    public AuditService(IAuditRepository auditRepo)
    {
        _auditRepo = auditRepo;
    }

    public async Task Log(AuditEntry entry)
    {
        await _auditRepo.InsertAsync(entry);
    }

    public async Task<PagedResponse<AuditEntryDto>> GetList(AuditFilterDto filter)
    {
        return await _auditRepo.GetListAsync(filter);
    }
}
