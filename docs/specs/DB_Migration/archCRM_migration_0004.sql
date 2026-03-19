-- ═══════════════════════════════════════════════════════════════════════════
-- Миграция 0004: Permissions для шаблонов + seed reference data
-- Дата: 2026-03-17
-- Описание: Добавляет permissions templates.*, seed data для
--           fin_ref_schedule_item_type, fin_ref_amount_mode,
--           exec_ref_doc_type, exec_ref_doc_purpose, exec_ref_authority
-- Связь: BACKEND_PHASE_03 (Service Templates)
-- ═══════════════════════════════════════════════════════════════════════════

BEGIN;

-- ─── 1. Permissions для шаблонов (templates) ─────────────────────────────

INSERT INTO auth_permission (id, name, code, resource, action, description, created_at, updated_at) VALUES
(27, 'Просмотр шаблонов',       'templates.read',    'templates', 'read',   'Просмотр шаблонов услуг',           NOW(), NOW()),
(28, 'Создание шаблонов',       'templates.create',  'templates', 'create', 'Создание шаблонов услуг',           NOW(), NOW()),
(29, 'Редактирование шаблонов', 'templates.update',  'templates', 'update', 'Редактирование шаблонов услуг',     NOW(), NOW()),
(30, 'Удаление шаблонов',       'templates.delete',  'templates', 'delete', 'Деактивация шаблонов услуг',        NOW(), NOW());

SELECT setval('auth_permission_id_seq', 30);

-- Администратор (role_id=1): все templates permissions
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 1, id, NOW(), NOW() FROM auth_permission WHERE code LIKE 'templates.%';

-- Руководитель (role_id=2): все templates permissions
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 2, id, NOW(), NOW() FROM auth_permission WHERE code LIKE 'templates.%';

-- Архитектор (role_id=3): только чтение шаблонов
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, 3, id, NOW(), NOW() FROM auth_permission WHERE code = 'templates.read';

-- ─── 2. Seed: fin_ref_schedule_item_type ─────────────────────────────────

INSERT INTO fin_ref_schedule_item_type (tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 'Предоплата',        'prepay',   'Предоплата по договору',        TRUE, NOW(), NOW()),
(1, 'Промежуточный',     'interim',  'Промежуточный платёж',          TRUE, NOW(), NOW()),
(1, 'Финальный платёж',  'final',    'Финальный платёж по договору',  TRUE, NOW(), NOW());

-- ─── 3. Seed: fin_ref_amount_mode ────────────────────────────────────────

INSERT INTO fin_ref_amount_mode (tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 'Фиксированная сумма', 'fixed',   TRUE, NOW(), NOW()),
(1, 'Процент',              'percent', TRUE, NOW(), NOW());

-- ─── 4. Seed: exec_ref_doc_type ──────────────────────────────────────────

INSERT INTO exec_ref_doc_type (tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 'Справка',       'certificate', TRUE, NOW(), NOW()),
(1, 'Акт',           'act',         TRUE, NOW(), NOW()),
(1, 'Протокол',      'protocol',    TRUE, NOW(), NOW()),
(1, 'Заключение',    'conclusion',  TRUE, NOW(), NOW()),
(1, 'Разрешение',    'permit',      TRUE, NOW(), NOW()),
(1, 'Чертёж',        'drawing',     TRUE, NOW(), NOW());

-- ─── 5. Seed: exec_ref_doc_purpose ───────────────────────────────────────

INSERT INTO exec_ref_doc_purpose (tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 'Основной',        'primary',       'Основной документ',        TRUE, NOW(), NOW()),
(1, 'Дополнительный',  'supplementary', 'Дополнительный документ',  TRUE, NOW(), NOW()),
(1, 'Архивный',        'archive',       'Архивный документ',        TRUE, NOW(), NOW());

-- ─── 6. Seed: exec_ref_authority ─────────────────────────────────────────

INSERT INTO exec_ref_authority (tenant_id, name, short_name, code, description, is_active, created_at, updated_at) VALUES
(1, 'Государственное агентство строительства и инфраструктуры', 'ГАСИ', 'gasi', 'Контролирующий орган в сфере строительства', TRUE, NOW(), NOW()),
(1, 'Бишкекское городское архитектурное управление',            'БГА',  'bga',  'Городское архитектурное управление',          TRUE, NOW(), NOW()),
(1, 'Земельный отдел',                                           'ЗО',   'land_dept', 'Отдел по земельным вопросам',            TRUE, NOW(), NOW()),
(1, 'Министерство чрезвычайных ситуаций',                        'МЧС',  'mchs', 'Пожарная безопасность',                       TRUE, NOW(), NOW()),
(1, 'Санитарно-эпидемиологическая служба',                       'СЭС',  'ses',  'Санитарные нормы и требования',               TRUE, NOW(), NOW());

COMMIT;
