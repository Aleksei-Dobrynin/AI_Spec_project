using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class EmployeeService : IEmployeeService
{
    private const int TenantId = 1;
    private const int CompanyId = 1;

    private readonly IEmployeeRepository _empRepo;

    public EmployeeService(IEmployeeRepository empRepo)
    {
        _empRepo = empRepo;
    }

    public async Task<PagedResponse<EmployeeListDto>> GetList(EmployeeFilterDto filter, int tenantId)
    {
        return await _empRepo.GetList(filter, TenantId);
    }

    public async Task<EmployeeDetailDto> GetById(int id, int tenantId)
    {
        return await _empRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Сотрудник", id);
    }

    public async Task<EmployeeDetailDto> Create(EmployeeCreateDto dto, int tenantId, int userId)
    {
        var id = await _empRepo.Create(dto, CompanyId, TenantId, userId);

        if (dto.Specializations.Count > 0)
            await _empRepo.SaveSpecializations(id, dto.Specializations, TenantId);

        return await GetById(id, TenantId);
    }

    public async Task<EmployeeDetailDto> Update(int id, EmployeeUpdateDto dto, int tenantId, int userId)
    {
        _ = await _empRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Сотрудник", id);

        await _empRepo.Update(id, dto, TenantId, userId);
        await _empRepo.SaveSpecializations(id, dto.Specializations, TenantId);

        return await GetById(id, TenantId);
    }

    public async Task Delete(int id, int tenantId)
    {
        var employee = await _empRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Сотрудник", id);

        // Clear head_employee_id references in departments
        await _empRepo.ClearHeadEmployee(id, TenantId);

        // Clear user_account_id binding
        if (employee.UserAccountId.HasValue)
            await _empRepo.ClearUserAccount(id, TenantId);

        await _empRepo.Delete(id, TenantId);
    }

    public async Task<List<EmployeeLookupDto>> GetLookup(string? search, bool onlyUnlinked, int tenantId)
    {
        return await _empRepo.GetLookup(search, onlyUnlinked, TenantId);
    }
}
