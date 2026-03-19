using System.Data;
using Dapper;
using ArchiCRM.Application.DTOs.Common;
using ArchiCRM.Application.DTOs.Templates;
using ArchiCRM.Application.Interfaces;

namespace ArchiCRM.Infrastructure.Persistence.Repositories;

public class TemplateRepository : ITemplateRepository
{
    private readonly IDapperContext _db;

    public TemplateRepository(IDapperContext db) => _db = db;

    public async Task<PagedResponse<TemplateListDto>> GetList(TemplateFilterDto filter, int tenantId)
    {
        using var conn = _db.CreateConnection();
        var offset = (filter.Page - 1) * filter.PageSize;
        var conditions = new List<string> { "t.tenant_id = @TenantId" };
        var parameters = new DynamicParameters();
        parameters.Add("TenantId", tenantId);
        parameters.Add("PageSize", filter.PageSize);
        parameters.Add("Offset", offset);

        if (!string.IsNullOrEmpty(filter.Search))
        {
            conditions.Add("(t.name ILIKE @Search OR t.code ILIKE @Search)");
            parameters.Add("Search", $"%{filter.Search}%");
        }

        if (filter.IsActive.HasValue)
        {
            conditions.Add("t.is_active = @IsActive");
            parameters.Add("IsActive", filter.IsActive.Value);
        }

        if (filter.ContractTypeId.HasValue)
        {
            conditions.Add("t.contract_type_id = @ContractTypeId");
            parameters.Add("ContractTypeId", filter.ContractTypeId.Value);
        }

        var where = "WHERE " + string.Join(" AND ", conditions);

        var orderBy = "ORDER BY t.sort_order, t.name";
        if (!string.IsNullOrEmpty(filter.Sort))
        {
            var parts = filter.Sort.Split(':');
            var col = parts[0] switch
            {
                "name" => "t.name",
                "code" => "t.code",
                "sortOrder" => "t.sort_order",
                _ => "t.sort_order"
            };
            var dir = parts.Length > 1 && parts[1].Equals("desc", StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
            orderBy = $"ORDER BY {col} {dir}";
        }

        var total = await conn.ExecuteScalarAsync<int>(
            $"SELECT COUNT(*) FROM tmpl_service t {where}", parameters);

        var rows = await conn.QueryAsync(
            $@"SELECT t.id, t.name, t.code, t.contract_type_id, ct.name AS contract_type_name,
                      ct.color AS contract_type_color, t.is_active,
                      (SELECT COUNT(*) FROM tmpl_stage_group g WHERE g.service_template_id = t.id) AS group_count,
                      (SELECT COUNT(*) FROM tmpl_stage_item si
                       JOIN tmpl_stage_group g2 ON g2.id = si.stage_group_template_id
                       WHERE g2.service_template_id = t.id) AS item_count,
                      (SELECT COUNT(*) FROM tmpl_required_doc rd
                       JOIN tmpl_stage_item si2 ON si2.id = rd.stage_item_template_id
                       JOIN tmpl_stage_group g3 ON g3.id = si2.stage_group_template_id
                       WHERE g3.service_template_id = t.id) AS doc_count,
                      (SELECT COUNT(*) FROM tmpl_payment_schedule ps WHERE ps.service_template_id = t.id) AS payment_schedule_count
               FROM tmpl_service t
               LEFT JOIN cont_ref_contract_type ct ON ct.id = t.contract_type_id
               {where}
               {orderBy}
               LIMIT @PageSize OFFSET @Offset", parameters);

        var items = rows.Select(row =>
        {
            var d = (IDictionary<string, object>)row;
            return new TemplateListDto
            {
                Id = (int)d["id"],
                Name = (string)d["name"],
                Code = (string)d["code"],
                ContractTypeId = (int)d["contract_type_id"],
                ContractTypeName = d["contract_type_name"] as string,
                ContractTypeColor = d["contract_type_color"] as string,
                IsActive = (bool)d["is_active"],
                GroupCount = Convert.ToInt32(d["group_count"]),
                ItemCount = Convert.ToInt32(d["item_count"]),
                DocCount = Convert.ToInt32(d["doc_count"]),
                PaymentScheduleCount = Convert.ToInt32(d["payment_schedule_count"])
            };
        }).ToList();

        return new PagedResponse<TemplateListDto>
        {
            Items = items,
            Total = total,
            Page = filter.Page,
            PageSize = filter.PageSize
        };
    }

    public async Task<TemplateDetailDto?> GetById(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();

        // 1. Template header
        var tRow = await conn.QueryFirstOrDefaultAsync(
            @"SELECT t.id, t.name, t.code, t.contract_type_id, ct.name AS contract_type_name,
                     t.description, t.is_active, t.sort_order
              FROM tmpl_service t
              LEFT JOIN cont_ref_contract_type ct ON ct.id = t.contract_type_id
              WHERE t.id = @Id AND t.tenant_id = @TenantId",
            new { Id = id, TenantId = tenantId });

        if (tRow == null) return null;

        var td = (IDictionary<string, object>)tRow;
        var template = new TemplateDetailDto
        {
            Id = (int)td["id"],
            Name = (string)td["name"],
            Code = (string)td["code"],
            ContractTypeId = (int)td["contract_type_id"],
            ContractTypeName = td["contract_type_name"] as string,
            Description = (string)td["description"],
            IsActive = (bool)td["is_active"],
            SortOrder = (int)td["sort_order"]
        };

        // 2. Stage groups
        var groupRows = await conn.QueryAsync(
            @"SELECT id, name, sort_order, description
              FROM tmpl_stage_group
              WHERE service_template_id = @TemplateId AND tenant_id = @TenantId
              ORDER BY sort_order",
            new { TemplateId = id, TenantId = tenantId });

        var groups = new List<StageGroupDetailDto>();
        var groupIds = new List<int>();
        foreach (var gr in groupRows)
        {
            var gd = (IDictionary<string, object>)gr;
            var gId = (int)gd["id"];
            groupIds.Add(gId);
            groups.Add(new StageGroupDetailDto
            {
                Id = gId,
                Name = (string)gd["name"],
                SortOrder = (int)gd["sort_order"],
                Description = (string)gd["description"]
            });
        }

        if (groupIds.Count > 0)
        {
            // 3. Stage items
            var itemRows = await conn.QueryAsync(
                @"SELECT si.id, si.stage_group_template_id, si.name, si.code,
                         si.planned_duration_days, si.offset_days, si.offset_reference,
                         si.specialization_id, s.name AS specialization_name,
                         si.sort_order, si.description
                  FROM tmpl_stage_item si
                  LEFT JOIN org_ref_specialization s ON s.id = si.specialization_id
                  WHERE si.stage_group_template_id = ANY(@GroupIds) AND si.tenant_id = @TenantId
                  ORDER BY si.sort_order",
                new { GroupIds = groupIds.ToArray(), TenantId = tenantId });

            var itemsByGroup = new Dictionary<int, List<StageItemDetailDto>>();
            var itemIds = new List<int>();

            foreach (var ir in itemRows)
            {
                var id2 = (IDictionary<string, object>)ir;
                var itemId = (int)id2["id"];
                var groupId = (int)id2["stage_group_template_id"];
                itemIds.Add(itemId);

                var item = new StageItemDetailDto
                {
                    Id = itemId,
                    Name = (string)id2["name"],
                    Code = (string)id2["code"],
                    PlannedDurationDays = (int)id2["planned_duration_days"],
                    OffsetDays = (int)id2["offset_days"],
                    OffsetReference = (string)id2["offset_reference"],
                    SpecializationId = (int)id2["specialization_id"],
                    SpecializationName = id2["specialization_name"] as string,
                    SortOrder = (int)id2["sort_order"],
                    Description = (string)id2["description"]
                };

                if (!itemsByGroup.ContainsKey(groupId))
                    itemsByGroup[groupId] = new List<StageItemDetailDto>();
                itemsByGroup[groupId].Add(item);
            }

            foreach (var g in groups)
            {
                if (itemsByGroup.TryGetValue(g.Id, out var gItems))
                    g.StageItems = gItems;
            }

            // 4. Required docs
            if (itemIds.Count > 0)
            {
                var docRows = await conn.QueryAsync(
                    @"SELECT rd.id, rd.stage_item_template_id, rd.doc_name,
                             rd.doc_type_id, dt.name AS doc_type_name,
                             rd.doc_purpose_id, dp.name AS doc_purpose_name,
                             rd.authority_id, au.name AS authority_name,
                             rd.is_mandatory, rd.has_expiry, rd.default_notify_days, rd.sort_order
                      FROM tmpl_required_doc rd
                      LEFT JOIN exec_ref_doc_type dt ON dt.id = rd.doc_type_id
                      LEFT JOIN exec_ref_doc_purpose dp ON dp.id = rd.doc_purpose_id
                      LEFT JOIN exec_ref_authority au ON au.id = rd.authority_id
                      WHERE rd.stage_item_template_id = ANY(@ItemIds) AND rd.tenant_id = @TenantId
                      ORDER BY rd.sort_order",
                    new { ItemIds = itemIds.ToArray(), TenantId = tenantId });

                var docsByItem = new Dictionary<int, List<RequiredDocDetailDto>>();
                foreach (var dr in docRows)
                {
                    var dd = (IDictionary<string, object>)dr;
                    var itemId = (int)dd["stage_item_template_id"];
                    var doc = new RequiredDocDetailDto
                    {
                        Id = (int)dd["id"],
                        DocName = (string)dd["doc_name"],
                        DocTypeId = (int)dd["doc_type_id"],
                        DocTypeName = dd["doc_type_name"] as string,
                        DocPurposeId = (int)dd["doc_purpose_id"],
                        DocPurposeName = dd["doc_purpose_name"] as string,
                        AuthorityId = dd["authority_id"] as int?,
                        AuthorityName = dd["authority_name"] as string,
                        IsMandatory = (bool)dd["is_mandatory"],
                        HasExpiry = (bool)dd["has_expiry"],
                        DefaultNotifyDays = dd["default_notify_days"] as int?,
                        SortOrder = (int)dd["sort_order"]
                    };

                    if (!docsByItem.ContainsKey(itemId))
                        docsByItem[itemId] = new List<RequiredDocDetailDto>();
                    docsByItem[itemId].Add(doc);
                }

                foreach (var g in groups)
                    foreach (var item in g.StageItems)
                        if (docsByItem.TryGetValue(item.Id, out var docs))
                            item.RequiredDocs = docs;
            }
        }

        template.StageGroups = groups;

        // 5. Payment schedule
        var payRows = await conn.QueryAsync(
            @"SELECT ps.id, ps.item_type_id, it.name AS item_type_name,
                     ps.amount_mode_id, am.name AS amount_mode_name,
                     ps.amount_value, ps.trigger_stage_group_id, ps.trigger_stage_item_id,
                     ps.offset_days_from_contract, ps.payment_term_days,
                     ps.sort_order, ps.description
              FROM tmpl_payment_schedule ps
              LEFT JOIN fin_ref_schedule_item_type it ON it.id = ps.item_type_id
              LEFT JOIN fin_ref_amount_mode am ON am.id = ps.amount_mode_id
              WHERE ps.service_template_id = @TemplateId AND ps.tenant_id = @TenantId
              ORDER BY ps.sort_order",
            new { TemplateId = id, TenantId = tenantId });

        template.PaymentSchedule = payRows.Select(pr =>
        {
            var pd = (IDictionary<string, object>)pr;
            return new PaymentScheduleDetailDto
            {
                Id = (int)pd["id"],
                ItemTypeId = (int)pd["item_type_id"],
                ItemTypeName = pd["item_type_name"] as string,
                AmountModeId = (int)pd["amount_mode_id"],
                AmountModeName = pd["amount_mode_name"] as string,
                AmountValue = (decimal)pd["amount_value"],
                TriggerStageGroupId = pd["trigger_stage_group_id"] as int?,
                TriggerStageItemId = pd["trigger_stage_item_id"] as int?,
                OffsetDaysFromContract = pd["offset_days_from_contract"] as int?,
                PaymentTermDays = (int)pd["payment_term_days"],
                SortOrder = (int)pd["sort_order"],
                Description = (string)pd["description"]
            };
        }).ToList();

        return template;
    }

    public async Task<int> Create(TemplateSaveDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            // Insert template
            var templateId = await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO tmpl_service (tenant_id, name, code, contract_type_id, description, is_active, sort_order,
                                            created_at, created_by, updated_at, updated_by)
                  VALUES (@TenantId, @Name, @Code, @ContractTypeId, @Description, @IsActive, @SortOrder,
                          NOW(), @UserId, NOW(), @UserId)
                  RETURNING id",
                new { TenantId = tenantId, dto.Name, dto.Code, dto.ContractTypeId, dto.Description, dto.IsActive, dto.SortOrder, UserId = userId },
                tx);

            await InsertChildren(conn, tx, templateId, dto, tenantId, userId);

            tx.Commit();
            return templateId;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task Update(int id, TemplateSaveDto dto, int tenantId, int userId)
    {
        using var conn = _db.CreateConnection();
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            // Update template header
            await conn.ExecuteAsync(
                @"UPDATE tmpl_service SET
                    name = @Name, code = @Code, contract_type_id = @ContractTypeId,
                    description = @Description, is_active = @IsActive, sort_order = @SortOrder,
                    updated_at = NOW(), updated_by = @UserId
                  WHERE id = @Id AND tenant_id = @TenantId",
                new { dto.Name, dto.Code, dto.ContractTypeId, dto.Description, dto.IsActive, dto.SortOrder, UserId = userId, Id = id, TenantId = tenantId },
                tx);

            // Delete all children (reverse hierarchy order)
            await DeleteChildren(conn, tx, id, tenantId);

            // Re-insert children
            await InsertChildren(conn, tx, id, dto, tenantId, userId);

            tx.Commit();
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }

    public async Task Delete(int id, int tenantId)
    {
        using var conn = _db.CreateConnection();
        await conn.ExecuteAsync(
            @"UPDATE tmpl_service SET is_active = false, updated_at = NOW()
              WHERE id = @Id AND tenant_id = @TenantId",
            new { Id = id, TenantId = tenantId });
    }

    public async Task<bool> CodeExists(string code, int tenantId, int? excludeId = null)
    {
        using var conn = _db.CreateConnection();
        var sql = "SELECT COUNT(*) FROM tmpl_service WHERE code = @Code AND tenant_id = @TenantId";
        var parameters = new DynamicParameters();
        parameters.Add("Code", code);
        parameters.Add("TenantId", tenantId);

        if (excludeId.HasValue)
        {
            sql += " AND id != @ExcludeId";
            parameters.Add("ExcludeId", excludeId.Value);
        }

        return await conn.ExecuteScalarAsync<int>(sql, parameters) > 0;
    }

    // ── Private helpers ──────────────────────────────────────────────────

    private static async Task InsertChildren(IDbConnection conn, IDbTransaction tx, int templateId, TemplateSaveDto dto, int tenantId, int userId)
    {
        foreach (var group in dto.StageGroups)
        {
            var groupId = await conn.ExecuteScalarAsync<int>(
                @"INSERT INTO tmpl_stage_group (tenant_id, service_template_id, name, sort_order, description,
                                                created_at, created_by, updated_at, updated_by)
                  VALUES (@TenantId, @TemplateId, @Name, @SortOrder, @Description,
                          NOW(), @UserId, NOW(), @UserId)
                  RETURNING id",
                new { TenantId = tenantId, TemplateId = templateId, group.Name, group.SortOrder, group.Description, UserId = userId },
                tx);

            foreach (var item in group.StageItems)
            {
                var itemId = await conn.ExecuteScalarAsync<int>(
                    @"INSERT INTO tmpl_stage_item (tenant_id, stage_group_template_id, name, code,
                                                   planned_duration_days, offset_days, offset_reference,
                                                   specialization_id, sort_order, description,
                                                   created_at, created_by, updated_at, updated_by)
                      VALUES (@TenantId, @GroupId, @Name, @Code,
                              @PlannedDurationDays, @OffsetDays, @OffsetReference,
                              @SpecializationId, @SortOrder, @Description,
                              NOW(), @UserId, NOW(), @UserId)
                      RETURNING id",
                    new
                    {
                        TenantId = tenantId, GroupId = groupId,
                        item.Name, item.Code, item.PlannedDurationDays, item.OffsetDays, item.OffsetReference,
                        item.SpecializationId, item.SortOrder, item.Description, UserId = userId
                    },
                    tx);

                foreach (var doc in item.RequiredDocs)
                {
                    await conn.ExecuteAsync(
                        @"INSERT INTO tmpl_required_doc (tenant_id, stage_item_template_id, doc_name,
                                                         doc_type_id, doc_purpose_id, authority_id,
                                                         is_mandatory, has_expiry, default_notify_days, sort_order,
                                                         created_at, created_by, updated_at, updated_by)
                          VALUES (@TenantId, @ItemId, @DocName,
                                  @DocTypeId, @DocPurposeId, @AuthorityId,
                                  @IsMandatory, @HasExpiry, @DefaultNotifyDays, @SortOrder,
                                  NOW(), @UserId, NOW(), @UserId)",
                        new
                        {
                            TenantId = tenantId, ItemId = itemId,
                            doc.DocName, doc.DocTypeId, doc.DocPurposeId, doc.AuthorityId,
                            doc.IsMandatory, doc.HasExpiry, doc.DefaultNotifyDays, doc.SortOrder, UserId = userId
                        },
                        tx);
                }
            }
        }

        // Payment schedule
        foreach (var pay in dto.PaymentSchedule)
        {
            await conn.ExecuteAsync(
                @"INSERT INTO tmpl_payment_schedule (tenant_id, service_template_id, item_type_id, amount_mode_id,
                                                     amount_value, trigger_stage_group_id, trigger_stage_item_id,
                                                     offset_days_from_contract, payment_term_days, sort_order, description,
                                                     created_at, created_by, updated_at, updated_by)
                  VALUES (@TenantId, @TemplateId, @ItemTypeId, @AmountModeId,
                          @AmountValue, @TriggerStageGroupId, @TriggerStageItemId,
                          @OffsetDaysFromContract, @PaymentTermDays, @SortOrder, @Description,
                          NOW(), @UserId, NOW(), @UserId)",
                new
                {
                    TenantId = tenantId, TemplateId = templateId,
                    pay.ItemTypeId, pay.AmountModeId, pay.AmountValue,
                    pay.TriggerStageGroupId, pay.TriggerStageItemId,
                    pay.OffsetDaysFromContract, pay.PaymentTermDays, pay.SortOrder, pay.Description,
                    UserId = userId
                },
                tx);
        }
    }

    private static async Task DeleteChildren(IDbConnection conn, IDbTransaction tx, int templateId, int tenantId)
    {
        // Delete in reverse hierarchy: docs → items → groups, then payment schedule
        await conn.ExecuteAsync(
            @"DELETE FROM tmpl_required_doc
              WHERE tenant_id = @TenantId
                AND stage_item_template_id IN (
                    SELECT si.id FROM tmpl_stage_item si
                    JOIN tmpl_stage_group sg ON sg.id = si.stage_group_template_id
                    WHERE sg.service_template_id = @TemplateId AND si.tenant_id = @TenantId)",
            new { TenantId = tenantId, TemplateId = templateId }, tx);

        await conn.ExecuteAsync(
            @"DELETE FROM tmpl_stage_item
              WHERE tenant_id = @TenantId
                AND stage_group_template_id IN (
                    SELECT id FROM tmpl_stage_group WHERE service_template_id = @TemplateId AND tenant_id = @TenantId)",
            new { TenantId = tenantId, TemplateId = templateId }, tx);

        await conn.ExecuteAsync(
            "DELETE FROM tmpl_stage_group WHERE service_template_id = @TemplateId AND tenant_id = @TenantId",
            new { TemplateId = templateId, TenantId = tenantId }, tx);

        await conn.ExecuteAsync(
            "DELETE FROM tmpl_payment_schedule WHERE service_template_id = @TemplateId AND tenant_id = @TenantId",
            new { TemplateId = templateId, TenantId = tenantId }, tx);
    }
}
