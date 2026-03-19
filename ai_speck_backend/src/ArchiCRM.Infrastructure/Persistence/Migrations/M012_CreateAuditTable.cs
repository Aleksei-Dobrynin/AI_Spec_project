using FluentMigrator;

namespace ArchiCRM.Infrastructure.Persistence.Migrations;

[Migration(12)]
public class M012_CreateAuditTable : Migration
{
    public override void Up()
    {
        Create.Table("sys_audit_log")
            .WithColumn("id").AsInt64().PrimaryKey().Identity()
            .WithColumn("user_id").AsInt32().Nullable().ForeignKey("fk_audit_user", "auth_user_account", "id")
            .WithColumn("action").AsString(10).NotNullable()
            .WithColumn("table_name").AsString(100).NotNullable()
            .WithColumn("entity_id").AsInt32().NotNullable()
            .WithColumn("old_values").AsCustom("jsonb").Nullable()
            .WithColumn("new_values").AsCustom("jsonb").Nullable()
            .WithColumn("ip_address").AsString(45).Nullable()
            .WithColumn("user_agent").AsString(500).Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Index("idx_audit_table").OnTable("sys_audit_log").OnColumn("table_name").Ascending().OnColumn("created_at").Descending();
        Create.Index("idx_audit_user").OnTable("sys_audit_log").OnColumn("user_id").Ascending().OnColumn("created_at").Descending();
        Create.Index("idx_audit_entity").OnTable("sys_audit_log").OnColumn("table_name").Ascending().OnColumn("entity_id").Ascending();
    }

    public override void Down()
    {
        Delete.Table("sys_audit_log");
    }
}
