using Dapper;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class ReferenceRepository : IReferenceRepository
{
    private readonly IDapperContext _db;

    public ReferenceRepository(IDapperContext db) => _db = db;

    public async Task<List<Dictionary<string, object?>>> GetAll(string tableName, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var rows = await conn.QueryAsync(
            $"SELECT * FROM {tableName} WHERE is_active = true AND tenant_id = @TenantId ORDER BY id",
            new { TenantId = tenantId });
        return rows.Select(r => (IDictionary<string, object>)r)
                   .Select(r => r.ToDictionary(kv => kv.Key, kv => (object?)kv.Value))
                   .ToList();
    }

    public async Task<int> Create(string tableName, Dictionary<string, object?> data, int tenantId)
    {
        using var conn = _db.CreateConnection();
        data.Remove("id");
        data["tenant_id"] = tenantId;
        data["created_at"] = DateTime.UtcNow;
        data["updated_at"] = DateTime.UtcNow;

        var columns = string.Join(", ", data.Keys);
        var values = string.Join(", ", data.Keys.Select(k => $"@{k}"));
        var parameters = new DynamicParameters();
        foreach (var kv in data)
            parameters.Add(kv.Key, kv.Value);

        return await conn.ExecuteScalarAsync<int>(
            $"INSERT INTO {tableName} ({columns}) VALUES ({values}) RETURNING id", parameters);
    }

    public async Task Update(string tableName, int id, Dictionary<string, object?> data, int tenantId)
    {
        using var conn = _db.CreateConnection();
        data.Remove("id");
        data.Remove("tenant_id");
        data["updated_at"] = DateTime.UtcNow;

        var sets = string.Join(", ", data.Keys.Select(k => $"{k} = @{k}"));
        var parameters = new DynamicParameters();
        parameters.Add("id", id);
        parameters.Add("tenant_id", tenantId);
        foreach (var kv in data)
            parameters.Add(kv.Key, kv.Value);

        await conn.ExecuteAsync($"UPDATE {tableName} SET {sets} WHERE id = @id AND tenant_id = @tenant_id", parameters);
    }

    public async Task Deactivate(string tableName, int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            $"UPDATE {tableName} SET is_active = false, updated_at = NOW() WHERE id = @id AND tenant_id = @tenant_id",
            new { id, tenant_id = tenantId });
    }
}
