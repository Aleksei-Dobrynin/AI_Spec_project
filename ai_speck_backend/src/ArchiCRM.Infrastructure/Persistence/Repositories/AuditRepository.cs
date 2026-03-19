using Dapper;
using ArchiCRM.Application.DTOs.Auth;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly IDapperContext _db;

    public AuditRepository(IDapperContext db) => _db = db;

    public async Task InsertAsync(AuditEntry entry)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"INSERT INTO sys_audit_log (tenant_id, user_id, action, entity_table, entity_id, old_values, new_values, ip_address, user_agent, created_at)
              VALUES (@TenantId, @UserId, @Action, @EntityTable, @EntityId, @OldValues, @NewValues, @IpAddress, @UserAgent, NOW())",
            new
            {
                entry.TenantId,
                entry.UserId,
                entry.Action,
                entry.EntityTable,
                entry.EntityId,
                entry.OldValues,
                entry.NewValues,
                entry.IpAddress,
                entry.UserAgent
            });
    }

    public async Task<PagedResponse<AuditEntryDto>> GetListAsync(AuditFilterDto filter)
    {
        const int tenantId = 1;
        using var conn = _db.CreateConnection();
        var conditions = new List<string> { "a.tenant_id = @TenantId" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);

        if (!string.IsNullOrEmpty(filter.Action))
        {
            conditions.Add("a.action = @Action");
            parameters.Add("Action", filter.Action);
        }
        if (!string.IsNullOrEmpty(filter.EntityTable))
        {
            conditions.Add("a.entity_table = @EntityTable");
            parameters.Add("EntityTable", filter.EntityTable);
        }
        if (filter.UserId.HasValue)
        {
            conditions.Add("a.user_id = @UserId");
            parameters.Add("UserId", filter.UserId.Value);
        }
        if (filter.DateFrom.HasValue)
        {
            conditions.Add("a.created_at >= @DateFrom");
            parameters.Add("DateFrom", filter.DateFrom.Value);
        }
        if (filter.DateTo.HasValue)
        {
            conditions.Add("a.created_at <= @DateTo");
            parameters.Add("DateTo", filter.DateTo.Value);
        }

        var where = "WHERE " + string.Join(" AND ", conditions);
        var offset = (filter.Page - 1) * filter.PageSize;

        parameters.Add("PageSize", filter.PageSize);
        parameters.Add("Offset", offset);

        var total = await conn.ExecuteScalarAsync<int>($"SELECT COUNT(*) FROM sys_audit_log a {where}", parameters);

        var items = await conn.QueryAsync<AuditEntryDto>(
            $@"SELECT a.id, a.user_id AS UserId, u.login AS UserLogin, a.action,
                      a.entity_table AS EntityTable,
                      a.entity_id AS EntityId, a.old_values AS OldValues, a.new_values AS NewValues,
                      a.ip_address AS IpAddress, a.created_at AS CreatedAt
               FROM sys_audit_log a
               LEFT JOIN auth_user_account u ON u.id = a.user_id
               {where}
               ORDER BY a.created_at DESC
               LIMIT @PageSize OFFSET @Offset", parameters);

        return new PagedResponse<AuditEntryDto>
        {
            Items = items.ToList(),
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }
}
