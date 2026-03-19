using FluentMigrator;

namespace ArchiCRM.Infrastructure.Persistence.Migrations;

[Migration(13)]
public class M013_SeedReferenceData : Migration
{
    public override void Up()
    {
        // ===== ROLES =====
        Execute.Sql(@"
            INSERT INTO auth_role (name, color, is_system) VALUES
            ('Администратор', '#ef4444', true),
            ('Руководитель', '#4f8cff', true),
            ('Архитектор', '#22c55e', true),
            ('Офис-менеджер', '#f59e0b', true),
            ('Менеджер продаж', '#7c5cfc', true);
        ");

        // ===== PERMISSIONS (7 resources × 3-4 actions = 22) =====
        Execute.Sql(@"
            INSERT INTO auth_permission (resource, action, description) VALUES
            ('objects', 'read', 'Просмотр объектов'),
            ('objects', 'create', 'Создание объектов'),
            ('objects', 'update', 'Редактирование объектов'),
            ('objects', 'delete', 'Удаление объектов'),
            ('contracts', 'read', 'Просмотр договоров'),
            ('contracts', 'create', 'Создание договоров'),
            ('contracts', 'update', 'Редактирование договоров'),
            ('contracts', 'delete', 'Удаление договоров'),
            ('counterparties', 'read', 'Просмотр контрагентов'),
            ('counterparties', 'create', 'Создание контрагентов'),
            ('counterparties', 'update', 'Редактирование контрагентов'),
            ('counterparties', 'delete', 'Удаление контрагентов'),
            ('finance', 'read', 'Просмотр финансов'),
            ('finance', 'create', 'Создание финансовых записей'),
            ('finance', 'approve', 'Утверждение платежей'),
            ('tasks', 'read', 'Просмотр задач'),
            ('tasks', 'create', 'Создание задач'),
            ('tasks', 'update', 'Редактирование задач'),
            ('tasks', 'assign', 'Назначение задач'),
            ('employees', 'read', 'Просмотр сотрудников'),
            ('employees', 'create', 'Создание сотрудников'),
            ('employees', 'update', 'Редактирование сотрудников'),
            ('users', 'read', 'Просмотр пользователей'),
            ('users', 'create', 'Создание пользователей'),
            ('users', 'update', 'Редактирование пользователей'),
            ('users', 'delete', 'Удаление пользователей');
        ");

        // Администратор = ALL permissions
        Execute.Sql(@"
            INSERT INTO auth_role_permission (role_id, permission_id)
            SELECT 1, id FROM auth_permission;
        ");

        // Руководитель = ALL except users.create/update/delete
        Execute.Sql(@"
            INSERT INTO auth_role_permission (role_id, permission_id)
            SELECT 2, id FROM auth_permission
            WHERE NOT (resource = 'users' AND action IN ('create', 'update', 'delete'));
        ");

        // Архитектор
        Execute.Sql(@"
            INSERT INTO auth_role_permission (role_id, permission_id)
            SELECT 3, id FROM auth_permission
            WHERE (resource = 'objects' AND action IN ('read', 'create', 'update'))
               OR (resource = 'tasks' AND action IN ('read', 'create', 'update', 'assign'))
               OR (resource = 'contracts' AND action = 'read')
               OR (resource = 'counterparties' AND action = 'read');
        ");

        // Офис-менеджер
        Execute.Sql(@"
            INSERT INTO auth_role_permission (role_id, permission_id)
            SELECT 4, id FROM auth_permission
            WHERE (resource = 'employees' AND action IN ('read', 'create', 'update'))
               OR (resource = 'tasks' AND action IN ('read', 'create'))
               OR (resource = 'finance' AND action = 'read')
               OR (resource = 'contracts' AND action = 'read')
               OR (resource = 'counterparties' AND action IN ('read', 'create', 'update'));
        ");

        // Менеджер продаж
        Execute.Sql(@"
            INSERT INTO auth_role_permission (role_id, permission_id)
            SELECT 5, id FROM auth_permission
            WHERE (resource = 'objects' AND action = 'read')
               OR (resource = 'contracts' AND action IN ('read', 'create'))
               OR (resource = 'counterparties' AND action IN ('read', 'create', 'update'))
               OR (resource = 'finance' AND action = 'read')
               OR (resource = 'tasks' AND action IN ('read', 'create'));
        ");

        // ===== COMPANY =====
        Execute.Sql(@"
            INSERT INTO org_company (name, short_name, legal_form, inn)
            VALUES ('ТМА-Чынгыз.С.', 'ТМА-ЧС', 'ОсОО', '12345678901234');
        ");

        // ===== POSITIONS =====
        Execute.Sql(@"
            INSERT INTO org_ref_position (name, sort_order) VALUES
            ('Директор', 1),
            ('ГИП', 2),
            ('Архитектор', 3),
            ('Инженер-конструктор', 4),
            ('Менеджер проекта', 5),
            ('Офис-менеджер', 6),
            ('Бухгалтер', 7);
        ");

        // ===== SPECIALIZATIONS =====
        Execute.Sql(@"
            INSERT INTO org_ref_specialization (name, code, sort_order) VALUES
            ('Архитектурные решения', 'АР', 1),
            ('Конструктивные решения', 'КР', 2),
            ('Отопление и вентиляция', 'ОВ', 3),
            ('Водоснабжение и канализация', 'ВК', 4),
            ('Электроснабжение', 'ЭС', 5),
            ('Генеральный план', 'ГС', 6),
            ('Проект организации строительства', 'ПОС', 7),
            ('Главный инженер проекта', 'ГИП', 8);
        ");

        // ===== DEPARTMENTS =====
        Execute.Sql(@"
            INSERT INTO org_department (name, sort_order) VALUES
            ('Архитектурный отдел', 1),
            ('Конструкторский отдел', 2),
            ('Инженерный отдел', 3),
            ('Финансово-учётный отдел', 4),
            ('Отдел продаж', 5),
            ('Административный отдел', 6);
        ");

        // ===== EMPLOYEES =====
        Execute.Sql(@"
            INSERT INTO org_employee (last_name, first_name, middle_name, department_id, position_id, phone, email, hire_date) VALUES
            ('Иванов', 'Александр', 'Петрович', 6, 1, '+996700100001', 'ivanov@tmacs.kg', '2020-01-15'),
            ('Петров', 'Пётр', 'Иванович', 1, 2, '+996700100002', 'petrov@tmacs.kg', '2020-03-01'),
            ('Сидорова', 'Анна', 'Владимировна', 1, 3, '+996700100003', 'sidorova@tmacs.kg', '2021-06-15'),
            ('Козлов', 'Дмитрий', 'Сергеевич', 2, 4, '+996700100004', 'kozlov@tmacs.kg', '2021-09-01'),
            ('Мамытова', 'Айгуль', NULL, 5, 5, '+996700100005', 'mamytova@tmacs.kg', '2022-01-10'),
            ('Усенов', 'Кубаныч', 'Алмазович', 3, 4, '+996700100006', 'usenov@tmacs.kg', '2022-04-20'),
            ('Джусупова', 'Гүлнара', NULL, 6, 6, '+996700100007', 'dzhusupova@tmacs.kg', '2023-02-01'),
            ('Назаров', 'Бакыт', 'Токтогулович', 4, 7, '+996700100008', 'nazarov@tmacs.kg', '2023-05-15');
        ");

        // ===== USER ACCOUNTS =====
        // Passwords: admin → admin123, a.ivanov → pass123, p.petrov → pass123
        var adminHash = BCrypt.Net.BCrypt.HashPassword("admin123", workFactor: 12);
        var userHash = BCrypt.Net.BCrypt.HashPassword("pass123", workFactor: 12);

        Execute.Sql($@"
            INSERT INTO auth_user_account (login, email, password_hash, employee_id) VALUES
            ('admin', 'admin@tmacs.kg', '{adminHash}', 1),
            ('a.ivanov', 'petrov@tmacs.kg', '{userHash}', 2),
            ('p.petrov', 'sidorova@tmacs.kg', '{userHash}', 3);
        ");

        Execute.Sql(@"
            INSERT INTO auth_user_role (user_id, role_id) VALUES
            (1, 1),
            (2, 2),
            (3, 3);
        ");

        // ===== REFERENCE DATA =====
        Execute.Sql(@"
            INSERT INTO obj_ref_object_type (name, code, sort_order) VALUES
            ('Жилой дом', 'residential', 1),
            ('Коммерческий объект', 'commercial', 2),
            ('Инфраструктура', 'infrastructure', 3),
            ('Общественное здание', 'public', 4);
        ");

        Execute.Sql(@"
            INSERT INTO obj_ref_object_status (name, color, sort_order) VALUES
            ('Новый', '#4f8cff', 1),
            ('В работе', '#f59e0b', 2),
            ('Завершён', '#22c55e', 3),
            ('Приостановлен', '#ef4444', 4);
        ");

        Execute.Sql(@"
            INSERT INTO obj_ref_construction_type (name, sort_order) VALUES
            ('Новое строительство', 1),
            ('Реконструкция', 2),
            ('Капитальный ремонт', 3);
        ");

        Execute.Sql(@"
            INSERT INTO cont_ref_contract_type (name, code, sort_order) VALUES
            ('Генподряд', 'general', 1),
            ('Субподряд', 'sub', 2),
            ('Проектирование', 'design', 3),
            ('Авторский надзор', 'supervision', 4),
            ('Технический надзор', 'tech_supervision', 5);
        ");

        Execute.Sql(@"
            INSERT INTO cont_ref_contract_status (name, color, sort_order) VALUES
            ('Черновик', '#94a3b8', 1),
            ('Активный', '#22c55e', 2),
            ('Завершён', '#4f8cff', 3),
            ('Расторгнут', '#ef4444', 4);
        ");

        Execute.Sql(@"
            INSERT INTO fin_ref_payment_type (name, sort_order) VALUES
            ('Аванс', 1),
            ('Промежуточный', 2),
            ('Окончательный расчёт', 3);
        ");

        Execute.Sql(@"
            INSERT INTO task_ref_priority (name, color, sort_order) VALUES
            ('Низкий', '#94a3b8', 1),
            ('Средний', '#4f8cff', 2),
            ('Высокий', '#f59e0b', 3),
            ('Критический', '#ef4444', 4);
        ");

        Execute.Sql(@"
            INSERT INTO task_ref_task_status (name, color, sort_order) VALUES
            ('Новая', '#94a3b8', 1),
            ('В работе', '#4f8cff', 2),
            ('На проверке', '#f59e0b', 3),
            ('Выполнена', '#22c55e', 4),
            ('Отменена', '#ef4444', 5);
        ");

        Execute.Sql(@"
            INSERT INTO sys_ref_currency (code, name, symbol) VALUES
            ('KGS', 'Кыргызский сом', 'С'),
            ('USD', 'Доллар США', '$'),
            ('EUR', 'Евро', '€');
        ");
    }

    public override void Down()
    {
        Execute.Sql("DELETE FROM auth_user_role");
        Execute.Sql("DELETE FROM auth_user_account");
        Execute.Sql("DELETE FROM org_employee_specialization");
        Execute.Sql("DELETE FROM org_employee");
        Execute.Sql("DELETE FROM org_department");
        Execute.Sql("DELETE FROM org_company");
        Execute.Sql("DELETE FROM auth_role_permission");
        Execute.Sql("DELETE FROM auth_permission");
        Execute.Sql("DELETE FROM auth_role");
        Execute.Sql("DELETE FROM org_ref_specialization");
        Execute.Sql("DELETE FROM org_ref_position");
        Execute.Sql("DELETE FROM sys_ref_currency");
        Execute.Sql("DELETE FROM task_ref_task_status");
        Execute.Sql("DELETE FROM task_ref_priority");
        Execute.Sql("DELETE FROM fin_ref_payment_type");
        Execute.Sql("DELETE FROM cont_ref_contract_status");
        Execute.Sql("DELETE FROM cont_ref_contract_type");
        Execute.Sql("DELETE FROM obj_ref_construction_type");
        Execute.Sql("DELETE FROM obj_ref_object_status");
        Execute.Sql("DELETE FROM obj_ref_object_type");
    }
}
