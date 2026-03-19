using FluentMigrator;

namespace ArchiCRM.Infrastructure.Persistence.Migrations;

[Migration(2)]
public class M002_CreateOrgTables : Migration
{
    public override void Up()
    {
        Create.Table("org_company")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("short_name").AsString(100).Nullable()
            .WithColumn("legal_form").AsString(50).Nullable()
            .WithColumn("inn").AsString(14).Nullable().Unique()
            .WithColumn("address").AsString().Nullable()
            .WithColumn("director_name").AsString(255).Nullable()
            .WithColumn("phone").AsString(20).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("org_bank_account")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("company_id").AsInt32().NotNullable().ForeignKey("fk_ba_company", "org_company", "id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("bank_name").AsString(255).NotNullable()
            .WithColumn("account_number").AsString(34).NotNullable()
            .WithColumn("bik").AsString(12).Nullable()
            .WithColumn("currency_code").AsString(3).NotNullable().WithDefaultValue("KGS")
            .WithColumn("is_primary").AsBoolean().NotNullable().WithDefaultValue(false);

        Create.Table("org_ref_specialization")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("code").AsString(10).NotNullable().Unique()
            .WithColumn("sort_order").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.Table("org_ref_position")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("name").AsString(100).NotNullable()
            .WithColumn("sort_order").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true);

        Create.Table("org_department")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("parent_id").AsInt32().Nullable().ForeignKey("fk_dept_parent", "org_department", "id")
            .WithColumn("name").AsString(255).NotNullable()
            .WithColumn("head_employee_id").AsInt32().Nullable()
            .WithColumn("sort_order").AsInt32().NotNullable().WithDefaultValue(0)
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("org_employee")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("last_name").AsString(100).NotNullable()
            .WithColumn("first_name").AsString(100).NotNullable()
            .WithColumn("middle_name").AsString(100).Nullable()
            .WithColumn("department_id").AsInt32().Nullable().ForeignKey("fk_emp_dept", "org_department", "id")
            .WithColumn("position_id").AsInt32().Nullable().ForeignKey("fk_emp_pos", "org_ref_position", "id")
            .WithColumn("phone").AsString(20).Nullable()
            .WithColumn("email").AsString(255).Nullable()
            .WithColumn("hire_date").AsDate().Nullable()
            .WithColumn("is_active").AsBoolean().NotNullable().WithDefaultValue(true)
            .WithColumn("avatar_url").AsString().Nullable()
            .WithColumn("created_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("updated_at").AsDateTimeOffset().NotNullable().WithDefault(SystemMethods.CurrentUTCDateTime);

        Create.Table("org_employee_specialization")
            .WithColumn("id").AsInt32().PrimaryKey().Identity()
            .WithColumn("employee_id").AsInt32().NotNullable().ForeignKey("fk_es_emp", "org_employee", "id").OnDelete(System.Data.Rule.Cascade)
            .WithColumn("specialization_id").AsInt32().NotNullable().ForeignKey("fk_es_spec", "org_ref_specialization", "id")
            .WithColumn("is_primary").AsBoolean().NotNullable().WithDefaultValue(false)
            .WithColumn("cert_series").AsString(20).Nullable()
            .WithColumn("cert_number").AsString(50).Nullable()
            .WithColumn("issued_date").AsDate().Nullable()
            .WithColumn("expiry_date").AsDate().Nullable();

        // Circular FK: department.head_employee_id → employee
        Execute.Sql("ALTER TABLE org_department ADD CONSTRAINT fk_dept_head FOREIGN KEY (head_employee_id) REFERENCES org_employee(id) ON DELETE SET NULL");

        // FK: user_account.employee_id → employee
        Execute.Sql("ALTER TABLE auth_user_account ADD CONSTRAINT fk_user_employee FOREIGN KEY (employee_id) REFERENCES org_employee(id) ON DELETE SET NULL");
    }

    public override void Down()
    {
        Execute.Sql("ALTER TABLE auth_user_account DROP CONSTRAINT IF EXISTS fk_user_employee");
        Execute.Sql("ALTER TABLE org_department DROP CONSTRAINT IF EXISTS fk_dept_head");
        Delete.Table("org_employee_specialization");
        Delete.Table("org_employee");
        Delete.Table("org_department");
        Delete.Table("org_ref_position");
        Delete.Table("org_ref_specialization");
        Delete.Table("org_bank_account");
        Delete.Table("org_company");
    }
}
