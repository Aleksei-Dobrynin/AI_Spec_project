-- ============================================================================
-- ArchiCRM Migration 0002: Seed data (Phase 0)
-- Date: 2026-03-17
-- Depends on: archCRM_migration_0000.sql, archCRM_migration_0001.sql
-- ============================================================================

BEGIN;

-- ─── 1. Tenant ──────────────────────────────────────────────────────────────

INSERT INTO sys_tenant (id, name, code, domain, is_active, created_at, updated_at)
VALUES (1, 'ArchiCRM', 'archcrm', 'localhost', true, NOW(), NOW());

SELECT setval('sys_tenant_id_seq', 1);

-- ─── 2. Roles (5 записей) ──────────────────────────────────────────────────

INSERT INTO auth_role (id, tenant_id, name, code, description, is_system, is_active, created_at, updated_at) VALUES
(1, 1, 'Администратор',    'admin',     'Полный доступ к системе',                           true, true, NOW(), NOW()),
(2, 1, 'Руководитель',     'manager',   'Руководство проектами, доступ ко всем данным',      true, true, NOW(), NOW()),
(3, 1, 'Архитектор',       'architect',  'Проектирование объектов, задачи',                   true, true, NOW(), NOW()),
(4, 1, 'Офис-менеджер',    'office',     'Управление документами, сотрудниками, контрагентами', true, true, NOW(), NOW()),
(5, 1, 'Менеджер продаж',  'sales',      'Работа с клиентами, контрактами, объектами',        true, true, NOW(), NOW());

SELECT setval('auth_role_id_seq', 5);

-- ─── 3. Permissions (26 записей) ───────────────────────────────────────────

INSERT INTO auth_permission (id, name, code, resource, action, description, created_at, updated_at) VALUES
-- objects (4)
( 1, 'Просмотр объектов',       'objects.read',           'objects',        'read',    'Просмотр списка и карточек объектов',         NOW(), NOW()),
( 2, 'Создание объектов',       'objects.create',         'objects',        'create',  'Создание новых объектов',                     NOW(), NOW()),
( 3, 'Редактирование объектов', 'objects.update',         'objects',        'update',  'Редактирование объектов',                     NOW(), NOW()),
( 4, 'Удаление объектов',       'objects.delete',         'objects',        'delete',  'Удаление объектов',                           NOW(), NOW()),
-- contracts (4)
( 5, 'Просмотр контрактов',     'contracts.read',         'contracts',      'read',    'Просмотр контрактов и доп. соглашений',       NOW(), NOW()),
( 6, 'Создание контрактов',     'contracts.create',       'contracts',      'create',  'Создание новых контрактов',                   NOW(), NOW()),
( 7, 'Редактирование контрактов','contracts.update',      'contracts',      'update',  'Редактирование контрактов',                   NOW(), NOW()),
( 8, 'Удаление контрактов',     'contracts.delete',       'contracts',      'delete',  'Удаление контрактов',                         NOW(), NOW()),
-- counterparties (4)
( 9, 'Просмотр контрагентов',   'counterparties.read',    'counterparties', 'read',    'Просмотр контрагентов',                       NOW(), NOW()),
(10, 'Создание контрагентов',   'counterparties.create',  'counterparties', 'create',  'Создание контрагентов',                       NOW(), NOW()),
(11, 'Редактирование контрагентов','counterparties.update','counterparties', 'update',  'Редактирование контрагентов',                 NOW(), NOW()),
(12, 'Удаление контрагентов',   'counterparties.delete',  'counterparties', 'delete',  'Удаление контрагентов',                       NOW(), NOW()),
-- finance (3)
(13, 'Просмотр финансов',       'finance.read',           'finance',        'read',    'Просмотр платежей, счетов, графиков',         NOW(), NOW()),
(14, 'Создание финансов',       'finance.create',         'finance',        'create',  'Создание платежей и счетов',                  NOW(), NOW()),
(15, 'Утверждение финансов',    'finance.approve',        'finance',        'approve', 'Утверждение платежей',                        NOW(), NOW()),
-- tasks (4)
(16, 'Просмотр задач',          'tasks.read',             'tasks',          'read',    'Просмотр задач и совещаний',                  NOW(), NOW()),
(17, 'Создание задач',          'tasks.create',           'tasks',          'create',  'Создание задач',                              NOW(), NOW()),
(18, 'Редактирование задач',    'tasks.update',           'tasks',          'update',  'Редактирование задач',                        NOW(), NOW()),
(19, 'Назначение задач',        'tasks.assign',           'tasks',          'assign',  'Назначение исполнителей',                     NOW(), NOW()),
-- employees (3)
(20, 'Просмотр сотрудников',    'employees.read',         'employees',      'read',    'Просмотр сотрудников',                       NOW(), NOW()),
(21, 'Создание сотрудников',    'employees.create',       'employees',      'create',  'Создание карточек сотрудников',               NOW(), NOW()),
(22, 'Редактирование сотрудников','employees.update',     'employees',      'update',  'Редактирование карточек сотрудников',         NOW(), NOW()),
-- users (4)
(23, 'Просмотр пользователей',  'users.read',             'users',          'read',    'Просмотр учётных записей',                   NOW(), NOW()),
(24, 'Создание пользователей',  'users.create',           'users',          'create',  'Создание учётных записей',                   NOW(), NOW()),
(25, 'Редактирование пользователей','users.update',       'users',          'update',  'Редактирование учётных записей и ролей',     NOW(), NOW()),
(26, 'Удаление пользователей',  'users.delete',           'users',          'delete',  'Деактивация учётных записей',                NOW(), NOW());

SELECT setval('auth_permission_id_seq', 26);

-- ─── 4. Role → Permission mappings ─────────────────────────────────────────

-- Администратор: ВСЕ 26 разрешений
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 1, id, NOW(), NOW() FROM auth_permission;

-- Руководитель: ВСЕ кроме users.create, users.update, users.delete
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 2, id, NOW(), NOW() FROM auth_permission WHERE code NOT IN ('users.create', 'users.update', 'users.delete');

-- Архитектор: objects.read/create/update, tasks.*, contracts.read, counterparties.read
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 3, id, NOW(), NOW() FROM auth_permission WHERE code IN (
    'objects.read', 'objects.create', 'objects.update',
    'tasks.read', 'tasks.create', 'tasks.update', 'tasks.assign',
    'contracts.read', 'counterparties.read'
);

-- Офис-менеджер: employees.*, tasks.read/create, finance.read, contracts.read, counterparties.read/create/update
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 4, id, NOW(), NOW() FROM auth_permission WHERE code IN (
    'employees.read', 'employees.create', 'employees.update',
    'tasks.read', 'tasks.create',
    'finance.read',
    'contracts.read',
    'counterparties.read', 'counterparties.create', 'counterparties.update'
);

-- Менеджер продаж: objects.read, contracts.read/create, counterparties.read/create/update, finance.read, tasks.read/create
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 5, id, NOW(), NOW() FROM auth_permission WHERE code IN (
    'objects.read',
    'contracts.read', 'contracts.create',
    'counterparties.read', 'counterparties.create', 'counterparties.update',
    'finance.read',
    'tasks.read', 'tasks.create'
);

-- ─── 4.5. Организационно-правовые формы ───────────────────────────────────

INSERT INTO org_ref_legal_form (id, tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 1, 'ОсОО',  'ooo',  true, NOW(), NOW()),
(2, 1, 'ИП',    'ip',   true, NOW(), NOW()),
(3, 1, 'ОАО',   'oao',  true, NOW(), NOW()),
(4, 1, 'ЗАО',   'zao',  true, NOW(), NOW());

SELECT setval('org_ref_legal_form_id_seq', 4);

-- ─── 5. Компания ───────────────────────────────────────────────────────────

INSERT INTO org_company (id, tenant_id, name, short_name, legal_form_id, inn, okpo, address, phone, email, is_active, created_at, updated_at)
VALUES (1, 1, 'ТМА-Чынгыз.С.', 'ТМА-ЧС', 1, '12345678901234', '00000000', 'г. Бишкек, ул. Примерная, 1', '+996 312 00-00-00', 'info@tma-cs.kg', true, NOW(), NOW());

SELECT setval('org_company_id_seq', 1);

-- ─── 6. Должности ──────────────────────────────────────────────────────────

INSERT INTO org_ref_employee_position (id, tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 1, 'Генеральный директор',  'director',            true, NOW(), NOW()),
(2, 1, 'ГИП',                   'gip',                 true, NOW(), NOW()),
(3, 1, 'Архитектор',            'architect',            true, NOW(), NOW()),
(4, 1, 'Инженер-конструктор',   'structural_engineer',  true, NOW(), NOW()),
(5, 1, 'Менеджер проекта',      'project_manager',      true, NOW(), NOW()),
(6, 1, 'Офис-менеджер',         'office_manager',       true, NOW(), NOW()),
(7, 1, 'Бухгалтер',             'accountant',           true, NOW(), NOW());

SELECT setval('org_ref_employee_position_id_seq', 7);

-- ─── 7. Специализации ──────────────────────────────────────────────────────

INSERT INTO org_ref_specialization (id, tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Архитектурные решения',               'AR',  '', true, NOW(), NOW()),
(2, 1, 'Конструктивные решения',              'KR',  '', true, NOW(), NOW()),
(3, 1, 'Отопление и вентиляция',              'OV',  '', true, NOW(), NOW()),
(4, 1, 'Водоснабжение и канализация',         'VK',  '', true, NOW(), NOW()),
(5, 1, 'Электроснабжение',                    'ES',  '', true, NOW(), NOW()),
(6, 1, 'Генеральный план',                    'GS',  '', true, NOW(), NOW()),
(7, 1, 'Проект организации строительства',    'POS', '', true, NOW(), NOW()),
(8, 1, 'Главный инженер проекта',             'GIP', '', true, NOW(), NOW());

SELECT setval('org_ref_specialization_id_seq', 8);

-- ─── 8. Отделы ─────────────────────────────────────────────────────────────

INSERT INTO org_department (id, tenant_id, company_id, name, code, parent_id, sort_order, is_active, created_at, updated_at) VALUES
(1, 1, 1, 'Архитектурный отдел',       'arch',    NULL, 1, true, NOW(), NOW()),
(2, 1, 1, 'Конструкторский отдел',     'struct',  NULL, 2, true, NOW(), NOW()),
(3, 1, 1, 'Инженерный отдел',          'eng',     NULL, 3, true, NOW(), NOW()),
(4, 1, 1, 'Финансово-учётный отдел',   'fin',     NULL, 4, true, NOW(), NOW()),
(5, 1, 1, 'Отдел продаж',              'sales',   NULL, 5, true, NOW(), NOW()),
(6, 1, 1, 'Административный отдел',    'admin',   NULL, 6, true, NOW(), NOW());

SELECT setval('org_department_id_seq', 6);

-- ─── 9. Сотрудники ─────────────────────────────────────────────────────────

INSERT INTO org_employee (id, tenant_id, company_id, department_id, position_id, user_account_id, last_name, first_name, middle_name, phone, email, hire_date, is_active, created_at, updated_at) VALUES
(1, 1, 1, 6, 1, NULL, 'Асанов',     'Бакыт',      'Маратович',     '+996 555 10-10-10', 'b.asanov@tma-cs.kg',    '2018-03-15', true, NOW(), NOW()),
(2, 1, 1, 1, 2, NULL, 'Петров',     'Пётр',       'Иванович',      '+996 555 20-20-20', 'p.petrov@tma-cs.kg',    '2019-06-01', true, NOW(), NOW()),
(3, 1, 1, 1, 3, NULL, 'Сидорова',   'Анна',       'Владимировна',  '+996 555 30-30-30', 'a.sidorova@tma-cs.kg',  '2020-02-10', true, NOW(), NOW()),
(4, 1, 1, 2, 4, NULL, 'Козлов',     'Дмитрий',    'Сергеевич',     '+996 555 40-40-40', 'd.kozlov@tma-cs.kg',    '2020-08-20', true, NOW(), NOW()),
(5, 1, 1, 5, 5, NULL, 'Мамытова',   'Айгуль',     'Бековна',       '+996 555 50-50-50', 'a.mamytova@tma-cs.kg',  '2021-01-15', true, NOW(), NOW()),
(6, 1, 1, 3, 4, NULL, 'Усенов',     'Кубаныч',    'Алмазович',     '+996 555 60-60-60', 'k.usenov@tma-cs.kg',    '2021-05-12', true, NOW(), NOW()),
(7, 1, 1, 6, 6, NULL, 'Джусупова',  'Гүлнара',    'Абдылдаевна',   '+996 555 70-70-70', 'g.djusupova@tma-cs.kg', '2022-03-01', true, NOW(), NOW()),
(8, 1, 1, 4, 7, NULL, 'Назаров',    'Бакыт',      'Токтогулович',  '+996 555 80-80-80', 'b.nazarov@tma-cs.kg',   '2022-07-10', true, NOW(), NOW());

SELECT setval('org_employee_id_seq', 8);

-- ─── 10. Пользователи ──────────────────────────────────────────────────────
-- Пароли: admin=admin123, остальные=pass123 (BCrypt, workFactor=12)

INSERT INTO auth_user_account (id, tenant_id, login, email, password_hash, is_active, created_at, updated_at) VALUES
(1, 1, 'admin',    'b.asanov@tma-cs.kg',   '$2a$12$ZrR37vRr2iacf7X/sxzrEOIaVaGNZpig/FNHsURKz39a4KYhOVdmm', true, NOW(), NOW()),
(2, 1, 'a.ivanov', 'p.petrov@tma-cs.kg',   '$2a$12$vbooUlxjG0M3yMt3EuTipe5ovfaJolNrx4GcN8kl4DwN37XLBRo8e', true, NOW(), NOW()),
(3, 1, 'p.petrov', 'a.sidorova@tma-cs.kg', '$2a$12$vbooUlxjG0M3yMt3EuTipe5ovfaJolNrx4GcN8kl4DwN37XLBRo8e', true, NOW(), NOW());

SELECT setval('auth_user_account_id_seq', 3);

-- Привязка сотрудников к пользователям (обратная FK: org_employee.user_account_id)
UPDATE org_employee SET user_account_id = 1 WHERE id = 1;  -- Асанов → admin
UPDATE org_employee SET user_account_id = 2 WHERE id = 2;  -- Петров → a.ivanov
UPDATE org_employee SET user_account_id = 3 WHERE id = 3;  -- Сидорова → p.petrov

-- ─── 11. Назначение ролей пользователям ─────────────────────────────────────

INSERT INTO auth_user_role (tenant_id, user_account_id, role_id, assigned_at, created_at, updated_at) VALUES
(1, 1, 1, NOW(), NOW(), NOW()),  -- admin → Администратор
(1, 2, 2, NOW(), NOW(), NOW()),  -- a.ivanov → Руководитель
(1, 3, 3, NOW(), NOW(), NOW());  -- p.petrov → Архитектор

-- ─── 12. Справочные данные для других модулей ──────────────────────────────

-- Object types (obj_ref_object_type: code + description NOT NULL)
INSERT INTO obj_ref_object_type (id, tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Жилой дом',            'residential',     '', true, NOW(), NOW()),
(2, 1, 'Коммерческий объект',  'commercial',      '', true, NOW(), NOW()),
(3, 1, 'Инфраструктура',       'infrastructure',  '', true, NOW(), NOW()),
(4, 1, 'Общественное здание',  'public_building', '', true, NOW(), NOW());

-- Object statuses (obj_ref_object_status: code + sort_order NOT NULL)
INSERT INTO obj_ref_object_status (id, tenant_id, name, code, color, sort_order, is_active, created_at, updated_at) VALUES
(1, 1, 'Новый',          'new',        '#4f8cff', 1, true, NOW(), NOW()),
(2, 1, 'В работе',       'in_progress','#f59e0b', 2, true, NOW(), NOW()),
(3, 1, 'Завершён',       'completed',  '#22c55e', 3, true, NOW(), NOW()),
(4, 1, 'Приостановлен',  'suspended',  '#ef4444', 4, true, NOW(), NOW());

-- Contract types (cont_ref_contract_type: description NOT NULL)
INSERT INTO cont_ref_contract_type (id, tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Генподряд',         'general',       '', true, NOW(), NOW()),
(2, 1, 'Субподряд',         'sub',           '', true, NOW(), NOW()),
(3, 1, 'Проектирование',    'design',        '', true, NOW(), NOW()),
(4, 1, 'Авторский надзор',  'supervision',   '', true, NOW(), NOW()),
(5, 1, 'Технический надзор','tech_control',   '', true, NOW(), NOW());

-- Contract statuses (cont_ref_contract_status: code + sort_order NOT NULL)
INSERT INTO cont_ref_contract_status (id, tenant_id, name, code, color, sort_order, is_active, created_at, updated_at) VALUES
(1, 1, 'Черновик',    'draft',      '#94a3b8', 1, true, NOW(), NOW()),
(2, 1, 'Активный',    'active',     '#22c55e', 2, true, NOW(), NOW()),
(3, 1, 'Завершён',    'completed',  '#4f8cff', 3, true, NOW(), NOW()),
(4, 1, 'Расторгнут',  'terminated', '#ef4444', 4, true, NOW(), NOW());

-- Payment methods (fin_ref_payment_method: code NOT NULL; table name corrected)
INSERT INTO fin_ref_payment_method (id, tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 1, 'Аванс',                  'advance',    true, NOW(), NOW()),
(2, 1, 'Промежуточный',          'interim',    true, NOW(), NOW()),
(3, 1, 'Окончательный расчёт',   'final',      true, NOW(), NOW());

-- Task priorities (task_ref_task_priority: code NOT NULL; table name corrected)
INSERT INTO task_ref_task_priority (id, tenant_id, name, code, color, sort_order, is_active, created_at, updated_at) VALUES
(1, 1, 'Низкий',       'low',      '#94a3b8', 1, true, NOW(), NOW()),
(2, 1, 'Средний',      'medium',   '#4f8cff', 2, true, NOW(), NOW()),
(3, 1, 'Высокий',      'high',     '#f59e0b', 3, true, NOW(), NOW()),
(4, 1, 'Критический',  'critical', '#ef4444', 4, true, NOW(), NOW());

-- Task statuses (task_ref_task_status: code NOT NULL; table name corrected)
INSERT INTO task_ref_task_status (id, tenant_id, name, code, color, sort_order, is_active, created_at, updated_at) VALUES
(1, 1, 'Новая',        'new',         '#94a3b8', 1, true, NOW(), NOW()),
(2, 1, 'В работе',     'in_progress', '#4f8cff', 2, true, NOW(), NOW()),
(3, 1, 'На проверке',  'review',      '#f59e0b', 3, true, NOW(), NOW()),
(4, 1, 'Выполнена',    'done',        '#22c55e', 4, true, NOW(), NOW()),
(5, 1, 'Отменена',     'cancelled',   '#ef4444', 5, true, NOW(), NOW());

-- Currencies
INSERT INTO fin_ref_currency (id, tenant_id, name, code, symbol, is_active, created_at, updated_at) VALUES
(1, 1, 'Кыргызский сом', 'KGS', 'С',  true, NOW(), NOW()),
(2, 1, 'Доллар США',     'USD', '$',  true, NOW(), NOW()),
(3, 1, 'Евро',           'EUR', '€',  true, NOW(), NOW());

COMMIT;
