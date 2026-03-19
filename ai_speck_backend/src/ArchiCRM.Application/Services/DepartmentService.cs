using ArchiCRM.Application.DTOs.Organization;
using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class DepartmentService : IDepartmentService
{
    private const int TenantId = 1;
    private const int CompanyId = 1;

    private readonly IDepartmentRepository _deptRepo;

    public DepartmentService(IDepartmentRepository deptRepo)
    {
        _deptRepo = deptRepo;
    }

    public async Task<List<DepartmentNodeDto>> GetTree(int tenantId)
    {
        var flat = await _deptRepo.GetTree(TenantId);
        return BuildTree(flat);
    }

    public async Task<List<DepartmentFlatDto>> GetFlatList(int tenantId)
    {
        return await _deptRepo.GetFlatList(TenantId);
    }

    public async Task<DepartmentFlatDto> Create(DepartmentCreateDto dto, int tenantId, int userId)
    {
        if (await _deptRepo.NameExists(dto.Name, dto.ParentId, TenantId))
            throw new ConflictException("Подразделение с таким названием уже существует");

        if (!string.IsNullOrWhiteSpace(dto.Code) && await _deptRepo.CodeExists(dto.Code, TenantId))
            throw new ConflictException("Код подразделения уже используется");

        var id = await _deptRepo.Create(dto, CompanyId, TenantId, userId);
        return await _deptRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Подразделение", id);
    }

    public async Task<DepartmentFlatDto> Update(int id, DepartmentUpdateDto dto, int tenantId, int userId)
    {
        _ = await _deptRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Подразделение", id);

        await _deptRepo.Update(id, dto, TenantId, userId);
        return await _deptRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Подразделение", id);
    }

    public async Task Delete(int id, int tenantId)
    {
        _ = await _deptRepo.GetById(id, TenantId)
            ?? throw new EntityNotFoundException("Подразделение", id);

        if (await _deptRepo.HasChildren(id, TenantId))
            throw new ConflictException("Невозможно удалить подразделение с дочерними подразделениями");

        if (await _deptRepo.HasEmployees(id, TenantId))
            throw new ConflictException("Невозможно удалить подразделение с сотрудниками");

        await _deptRepo.Delete(id, TenantId);
    }

    private static List<DepartmentNodeDto> BuildTree(List<DepartmentNodeDto> flat)
    {
        var lookup = flat.ToDictionary(d => d.Id);
        var roots = new List<DepartmentNodeDto>();

        foreach (var node in flat)
        {
            node.Children = new List<DepartmentNodeDto>();
        }

        foreach (var node in flat)
        {
            if (node.ParentId.HasValue && lookup.TryGetValue(node.ParentId.Value, out var parent))
            {
                parent.Children.Add(node);
            }
            else
            {
                roots.Add(node);
            }
        }

        return roots;
    }
}
