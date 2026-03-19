using ArchiCRM.Application.Interfaces;
using ArchiCRM.Domain.Exceptions;

namespace ArchiCRM.Application.Services;

public class ReferenceService : IReferenceService
{
    private const int TenantId = 1;

    private static readonly HashSet<string> AllowedTables = new(StringComparer.OrdinalIgnoreCase)
    {
        "obj_ref_object_type",
        "obj_ref_object_status",
        "obj_ref_construction_type",
        "cpty_ref_org_type",
        "cpty_ref_contact_type",
        "cont_ref_contract_type",
        "cont_ref_contract_status",
        "cont_ref_amendment_type",
        "fin_ref_payment_type",
        "fin_ref_invoice_status",
        "task_ref_priority",
        "task_ref_task_status",
        "sys_ref_currency",
        "org_ref_specialization",
        "org_ref_employee_position",
        "org_ref_legal_form",
        "fin_ref_currency"
    };

    private readonly IReferenceRepository _refRepo;

    public ReferenceService(IReferenceRepository refRepo)
    {
        _refRepo = refRepo;
    }

    public async Task<List<Dictionary<string, object?>>> GetAll(string tableName)
    {
        ValidateTableName(tableName);
        return await _refRepo.GetAll(tableName, TenantId);
    }

    public async Task<int> Create(string tableName, Dictionary<string, object?> data)
    {
        ValidateTableName(tableName);
        return await _refRepo.Create(tableName, data, TenantId);
    }

    public async Task Update(string tableName, int id, Dictionary<string, object?> data)
    {
        ValidateTableName(tableName);
        await _refRepo.Update(tableName, id, data, TenantId);
    }

    public async Task Delete(string tableName, int id)
    {
        ValidateTableName(tableName);
        await _refRepo.Deactivate(tableName, id, TenantId);
    }

    private static void ValidateTableName(string tableName)
    {
        if (!AllowedTables.Contains(tableName))
            throw new DomainException($"Таблица '{tableName}' не разрешена", "INVALID_TABLE");
    }
}
