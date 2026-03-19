using FluentMigrator;

namespace ArchiCRM.Infrastructure.Persistence.Migrations;

[Migration(1)]
public class M001_CreateAuthTables : Migration
{
    public override void Up()
    {
        Create.Table("auth_role")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(50).NotNullable().Unique()
            .WithColumn("description").AsString().Nullable()
            .WithColumn("color").AsString(7).Nullable()
            .WithColumn("is_system").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("auth_permission")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("resource").AsString(50).NotNullable()
            .WithColumn("action").AsString(20).NotNullable()
            .WithColumn("description").AsString().Nullable();

        Create.UniqueConstraint("uq_permission_resource_action")
            .OnTable("auth_permission").Columns("resource", "action");

        Create.Table("auth_role_permission")
            .WithColumn("role_id").AsInt32().NotNullable().ForeignKey("fk_rp_role", "auth_role", "id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("permission_id").AsInt32().NotNullable().ForeignKey("fk_rp_perm", "auth_permission", "id").OnDelete(System.Data.Rule.Cascade);

        Create.PrimaryKey("pk_auth_role_permission").OnTable("auth_role_permission").Columns("role_id", "permission_id");

        Create.Table("auth_user_account")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("login").AsString(100).NotNullable().Unique()
            .WithColumn("email").AsString(255).Nullable().Unique()
            .WithColumn("password_hash").AsString(255).NotNullable()
            .WithColumn("employee_id").AsInt32().Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("refresh_token").AsString(500).Nullable()
            .WithColumn("refresh_token_expires").AsDateTimeOffset().Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("auth_user_role")
            .WithColumn("user_id").AsInt32().NotNullable().ForeignKey("fk_ur_user", "auth_user_account", "id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("role_id").AsInt32().NotNullable().ForeignKey("fk_ur_role", "auth_role", "id").OnDelete(System.Data.Rule.Cascade);

        Create.PrimaryKey("pk_auth_user_role").OnTable("auth_user_role").Columns("user_id", "role_id");

        Create.Index("idx_user_login").OnTable("auth_user_account").OnColumn("login");
        Create.Index("idx_user_refresh_token").OnTable("auth_user_account").OnColumn("refresh_token");
    }

    public override void Down()
    {
        Delete.Table("auth_user_role");
        Delete.Table("auth_user_account");
        Delete.Table("auth_role_permission");
        Delete.Table("auth_permission");
        Delete.Table("auth_role");
    }
}
