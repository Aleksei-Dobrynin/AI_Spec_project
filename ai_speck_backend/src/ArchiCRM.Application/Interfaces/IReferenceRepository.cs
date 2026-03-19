namespace ArchiCRM.Application.Interfaces;

public interface IReferenceRepository
{
    Task<List<Dictionary<string, object?>>> GetAll(string tableName, int tenantId);
    Task<int> Create(string tableName, Dictionary<string, object?> data, int tenantId);
    Task Update(string tableName, int id, Dictionary<string, object?> data, int tenantId);
    Task Deactivate(string tableName, int id, int tenantId);
}
