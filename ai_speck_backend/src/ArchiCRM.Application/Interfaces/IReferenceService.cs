namespace ArchiCRM.Application.Interfaces;

public interface IReferenceService
{
    Task<List<Dictionary<string, object?>>> GetAll(string tableName);
    Task<int> Create(string tableName, Dictionary<string, object?> data);
    Task Update(string tableName, int id, Dictionary<string, object?> data);
    Task Delete(string tableName, int id);
}
