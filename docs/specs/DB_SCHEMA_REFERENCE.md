# ArchiCRM — Справочник схемы БД (компактный)

> **Source of truth:** `docs/specs/DB_Migration/archCRM_migration_0000.sql` (157 KB)
> **Дата генерации:** 2026-03-19
> **Всего таблиц:** 89 (PostgreSQL 16)
>
> **⚠️ НИКОГДА не читать `archCRM_migration_0000.sql` напрямую (157 KB = ~40K токенов)!**
> Этот файл — **единственная справка** для агента (~300 строк).
> Для написания seed-данных (Step 1) достаточно этого файла: колонки, типы, FK, NOT NULL указаны.
> Если нужны точные CHECK constraints или DEFAULT — спросить пользователя.

---

## ⚠️ DB-First — ОБЯЗАТЕЛЬНЫЕ ПРАВИЛА

1. **Перед реализацией бэкенда** — прочитать этот файл + проверить нужные таблицы
2. **Если таблицы/поля нет** — СТОП. Сообщить пользователю, предложить миграцию, дождаться подтверждения
3. **Без разрешения пользователя НЕЛЬЗЯ:** создавать/менять таблицы, добавлять колонки, менять типы
4. **Новая миграция** = новый файл `archCRM_migration_NNNN.sql`, обёрнутый в `BEGIN; ... COMMIT;`
5. **Существующие миграции** НЕ РЕДАКТИРОВАТЬ — только добавлять новые

---

## Стандартные колонки (опущены в таблицах ниже)

Почти все таблицы содержат:
- `tenant_id INTEGER NOT NULL` — мультитенантность
- `created_at TIMESTAMPTZ`, `created_by INTEGER` — аудит создания
- `updated_at TIMESTAMPTZ`, `updated_by INTEGER` — аудит обновления

Основные сущности также имеют:
- `is_deleted BOOLEAN`, `deleted_at TIMESTAMPTZ`, `deleted_by INTEGER` — soft delete

Справочники (`*_ref_*`) обычно имеют:
- `is_active BOOLEAN`, `code VARCHAR(100)`, `sort_order INTEGER`

---

## auth_ — Авторизация (5 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `auth_user_account` | login, password_hash, email, is_active, last_login, **refresh_token** *(мигр.0001)*, refresh_token_expires_at | UNIQUE(tenant_id, login) |
| `auth_role` | name, code, description, is_system, is_active | — |
| `auth_permission` | name, code, resource, action, description | — |
| `auth_role_permission` | role_id, permission_id | → auth_role, → auth_permission |
| `auth_user_role` | user_account_id, role_id, assigned_at, assigned_by | → auth_user_account, → auth_role, → org_employee |

## org_ — Организация (8 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `org_company` | name, short_name, legal_form_id, address, inn, okpo, phone, email, logo_path, **head_of_org_id** *(мигр.0003)*, is_active | → org_ref_legal_form |
| `org_department` | company_id, parent_id *(self-ref)*, name, code, head_employee_id, sort_order, is_active | → org_company, → org_department, → org_employee |
| `org_employee` | company_id, department_id, position_id, **user_account_id**, last_name, first_name, middle_name, phone, email, hire_date, **dismiss_date** *(НЕ fire_date!)*, is_active, idphoto | → org_company, → org_department, → org_ref_employee_position, → auth_user_account, → fs_file |
| `org_employee_specialization` | employee_id, specialization_id, is_primary, certificate_series/number/issued/expires | → org_employee, → org_ref_specialization |
| `org_bank_account` | company_id, bank_name, bank_account, bik, currency_id, is_primary, is_active | → org_company, → fin_ref_currency |
| `org_ref_employee_position` | name, code, is_active | — (справочник) |
| `org_ref_legal_form` | name, code, is_active | — (справочник) |
| `org_ref_specialization` | name, code, description, is_active | — (справочник) |

## cpty_ — Контрагенты (4 таблицы)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `cpty_organization` | name, short_name, legal_form_id, address, inn, okpo, director_name, phone, email, is_active | → org_ref_legal_form |
| `cpty_person` | last_name, first_name, middle_name, patronymic_variant, birth_date, passport_id/issued_by/issued_date, inn, phone, email, address | — |
| `cpty_org_bank_account` | organization_id, bank_name, bank_account, bik, currency_id, is_primary, is_active | → cpty_organization, → fin_ref_currency |
| `cpty_ref_customer_type` | name, code, is_active | — (справочник) |

## obj_ — Объекты строительства (3 таблицы)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `obj_object` | name, address, city, object_type_id, status_id, primary_customer_org_id, primary_customer_person_id, responsible_employee_id, start_date, planned_end_date, description, latitude, longitude, is_active | → obj_ref_object_type, → obj_ref_object_status, → cpty_organization, → cpty_person, → org_employee |
| `obj_ref_object_type` | name, code, description, is_active | — (справочник) |
| `obj_ref_object_status` | name, code, color, sort_order, is_active | — (справочник) |

## cont_ — Контракты (11 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `cont_contract` | contract_number, contract_date, contract_type_id, service_template_id, company_id, customer_type_id, customer_org_id, customer_person_id, object_id, responsible_employee_id, total_amount, currency_id, prepayment_percent, court_id, force_majeure_limit_days, template_id, status_id | → cont_ref_contract_type, → tmpl_service, → org_company, → cpty_ref_customer_type, → cpty_organization, → cpty_person, → obj_object, → org_employee, → fin_ref_currency, → cont_ref_court, → cont_template, → cont_ref_contract_status |
| `cont_amendment` | contract_id, amendment_number, amendment_date, subject, new_total_amount, new_planned_end_date, new_force_majeure_limit_days, changes_description, status_id, file_id | → cont_contract, → cont_ref_contract_status, → fs_file |
| `cont_acceptance_act` | contract_id, stage_group_id, act_date, act_number, executor_signatory_id, customer_signatory_person_id, customer_signatory_org_id, status_id | → cont_contract, → exec_stage_group, → org_employee, → cpty_person, → cpty_organization, → cont_ref_act_status |
| `cont_act_deliverable` | act_id, item_number, deliverable_name, quantity, notes | → cont_acceptance_act |
| `cont_supervision` | contract_id, supervisor_id, supervisor_specialization_id, prepayment_percent, force_majeure_notify_days, force_majeure_termination_months | → cont_contract, → org_employee, → org_employee_specialization |
| `cont_contract_status_history` | contract_id, from_status_id, to_status_id, comment | → cont_contract, → cont_ref_contract_status ×2 |
| `cont_template` | template_key, contract_type_id, html_content, version, is_active | → cont_ref_contract_type |
| `cont_ref_contract_type` | name, code, description, is_active | — (справочник) |
| `cont_ref_contract_status` | name, code, color, sort_order, is_active | — (справочник) |
| `cont_ref_act_status` | name, code, color, sort_order, is_active | — (справочник) |
| `cont_ref_court` | name, code, city, is_active | — (справочник) |

## tmpl_ — Шаблоны услуг (5 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `tmpl_service` | name, code, contract_type_id, description, is_active, sort_order | → cont_ref_contract_type |
| `tmpl_stage_group` | service_template_id, name, sort_order, description | → tmpl_service |
| `tmpl_stage_item` | stage_group_template_id, name, code, planned_duration_days, offset_days, offset_reference, specialization_id, sort_order, description | → tmpl_stage_group, → org_ref_specialization |
| `tmpl_required_doc` | stage_item_template_id, doc_name, doc_type_id, doc_purpose_id, authority_id, is_mandatory, has_expiry, default_notify_days, sort_order | → tmpl_stage_item, → exec_ref_doc_type, → exec_ref_doc_purpose, → exec_ref_authority |
| `tmpl_payment_schedule` | service_template_id, item_type_id, amount_mode_id, amount_value, trigger_stage_group_id, trigger_stage_item_id, offset_days_from_contract, payment_term_days, sort_order, description | → tmpl_service, → fin_ref_schedule_item_type, → fin_ref_amount_mode, → tmpl_stage_group, → tmpl_stage_item |

## exec_ — Исполнение: этапы и документы (10 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `exec_stage_group` | contract_id, source_template_id, name, sort_order, status_id | → cont_contract, → tmpl_stage_group, → exec_ref_stage_status |
| `exec_stage_item` | stage_group_id, source_template_id, name, code, planned_duration_days, planned_start/end, actual_start/end, status_id, executor_id, approver_id, specialization_id, outgoing_number, notes, sort_order | → exec_stage_group, → tmpl_stage_item, → exec_ref_stage_status, → org_employee ×2, → org_ref_specialization |
| `exec_document` | stage_item_id, source_template_id, doc_name, doc_type_id, doc_purpose_id, authority_id, is_mandatory, has_expiry, notify_days_before, current_version_id, sort_order, status_id | → exec_stage_item, → tmpl_required_doc, → exec_ref_doc_type, → exec_ref_doc_purpose, → exec_ref_authority, → exec_document_version, → exec_ref_doc_status |
| `exec_document_version` | document_id, version_number, doc_number, doc_date, valid_from/until, file_id, change_description, change_reason, status_id | → exec_document, → fs_file, → exec_ref_doc_status |
| `exec_document_status_history` | document_id, version_id, comment, to_status_id, from_status_id | → exec_document, → exec_document_version, → exec_ref_doc_status ×2 |
| `exec_ref_stage_status` | name, code, color, sort_order, is_active | — (справочник) |
| `exec_ref_doc_type` | name, code, is_active | — (справочник) |
| `exec_ref_doc_purpose` | name, code, description, is_active | — (справочник) |
| `exec_ref_doc_status` | name, code, color, sort_order, is_active | — (справочник) |
| `exec_ref_authority` | name, short_name, code, address, phone, email, contact_person, description, is_active | — (справочник) |

## fin_ — Финансы (9 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `fin_schedule_item` | contract_id, source_template_id, item_type_id, amount_mode_id, amount_value, computed_amount, trigger_stage_group_id, trigger_stage_item_id, planned_date, is_trigger_based, payment_term_days, status_id, sort_order, description | → cont_contract, → tmpl_payment_schedule, → fin_ref_schedule_item_type, → fin_ref_amount_mode, → exec_stage_group, → exec_stage_item, → fin_ref_schedule_item_status |
| `fin_invoice` | contract_id, schedule_item_id, invoice_number, invoice_date, due_date, amount, currency_id, status_id, file_id, issued_by_id, sent_date, is_cancelled, cancellation_reason, notes | → cont_contract, → fin_schedule_item, → fin_ref_currency, → fin_ref_invoice_status, → fs_file, → org_employee |
| `fin_payment` | invoice_id, contract_id, payment_date, amount, payment_currency_id, exchange_rate, payment_method_id, reference_number, file_id, recorded_by_id, is_cancelled, cancellation_reason, notes | → fin_invoice, → cont_contract, → fin_ref_currency, → fin_ref_payment_method, → fs_file, → org_employee |
| `fin_ref_currency` | code, name, symbol, is_active | — (справочник) |
| `fin_ref_schedule_item_type` | name, code, description, is_active | — (справочник) |
| `fin_ref_schedule_item_status` | name, code, color, sort_order, is_active | — (справочник) |
| `fin_ref_amount_mode` | name, code, is_active | — (справочник) |
| `fin_ref_invoice_status` | name, code, color, sort_order, is_active | — (справочник) |
| `fin_ref_payment_method` | name, code, is_active | — (справочник) |

## task_ — Задачи и совещания (8 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `task_task` | title, description, object_id, contract_id, stage_item_id, meeting_id, status_id, priority_id, deadline, notify_days_before, status_note | → obj_object, → cont_contract, → exec_stage_item, → task_meeting, → task_ref_task_status, → task_ref_task_priority |
| `task_assignee` | task_id, employee_id, is_responsible, assigned_at | → task_task, → org_employee |
| `task_comment` | task_id, author_id, body, meeting_id | → task_task, → org_employee, → task_meeting |
| `task_comment_file` | comment_id, file_id, sort_order | → task_comment, → fs_file |
| `task_meeting` | meeting_type_id, title, meeting_date, meeting_time, duration_minutes, zoom_meeting_id, zoom_join_url, zoom_password, video_file_id, audio_file_id, notes | → task_ref_meeting_type, → fs_file ×2 |
| `task_status_history` | task_id, from_status_id, to_status_id, comment | → task_task, → task_ref_task_status ×2 |
| `task_ref_task_status` | name, code, color, sort_order, is_active | — (справочник) |
| `task_ref_task_priority` | name, code, color, sort_order, is_active | — (справочник) |
| `task_ref_meeting_type` | name, code, is_active | — (справочник) |

## ntf_ — Уведомления (8 таблиц)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `ntf_notification` | employee_id, event_id, priority_id, template_id, title, body, contract_id, stage_item_id, document_id, invoice_id, task_id, meeting_id, is_read, read_at | → org_employee, → ntf_ref_event, → ntf_ref_priority, → ntf_template, → cont_contract, → exec_stage_item, → exec_document, → fin_invoice, → task_task, → task_meeting |
| `ntf_delivery` | notification_id, channel_id, status_id, address, error_message, retry_count, sent_at, delivered_at | → ntf_notification, → ntf_ref_channel, → ntf_ref_status |
| `ntf_employee_channel` | employee_id, channel_id, address, is_verified, is_active | → org_employee, → ntf_ref_channel |
| `ntf_employee_pref` | employee_id, event_id, channel_id, is_enabled, is_quiet_hours, quiet_from, quiet_to | → org_employee, → ntf_ref_event, → ntf_ref_channel |
| `ntf_template` | event_id, channel_id, subject, body_template, language, is_active | → ntf_ref_event, → ntf_ref_channel |
| `ntf_ref_channel` | name, code, icon, is_active | — (справочник) |
| `ntf_ref_event` | name, code, description, is_active | — (справочник) |
| `ntf_ref_priority` | name, code, sort_order, is_active | — (справочник) |
| `ntf_ref_status` | name, code, sort_order, is_active | — (справочник) |

## fs_ — Файловое хранилище (3 таблицы)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `fs_file` | original_name, stored_path, mime_type, size_bytes, sha256_hash, category_id | → fs_ref_file_category |
| `fs_file_usage` | file_id, document_version_id, invoice_id, payment_id, amendment_id, meeting_video_id, meeting_audio_id, comment_id, usage_type | → fs_file, → exec_document_version, → fin_invoice, → fin_payment, → cont_amendment, → task_meeting ×2, → task_comment |
| `fs_ref_file_category` | name, code, is_active | — (справочник) |

## sys_ — Системные (2 таблицы)

| Таблица | Ключевые колонки | FK |
|---------|-----------------|-----|
| `sys_tenant` | name, code, domain, is_active | — *(нет tenant_id — это сама таблица тенантов)* |
| `sys_audit_log` | user_id, entity_table, entity_id, action, old_values, new_values, ip_address, user_agent | → auth_user_account |

## s_ — Legacy: шаблоны документов (10 таблиц)

> ⚠️ Legacy-подсистема, перенесённая из SQL Server. Все колонки VARCHAR(20). Не используется в новых фазах.

| Таблица | Назначение |
|---------|-----------|
| `s_dbms` | Справочник СУБД |
| `s_querytype` | Типы запросов |
| `s_query` | SQL-запросы для подстановок |
| `s_placeholdergroup` | Группы плейсхолдеров |
| `s_placeholdergroupsmtm` | M2M: группы ↔ плейсхолдеры |
| `s_placeholdertemplate` | Шаблоны плейсхолдеров |
| `s_documenttempaltetype` | Типы шаблонов документов |
| `s_documenttemplate` | Шаблоны документов |
| `s_documenttemplatetranslation` | Переводы шаблонов |
| `s_queriesdocumenttemplate` | M2M: запросы ↔ шаблоны |

## language (1 таблица)

| Таблица | Ключевые колонки |
|---------|-----------------|
| `language` | name, description, code |

---

## Миграции (изменения поверх 0000)

| Миграция | Что меняет |
|----------|-----------|
| `0001` | `auth_user_account` + refresh_token, refresh_token_expires_at |
| `0002_seed` | Seed: admin user, roles (admin/manager/architect/viewer), permissions (1-26), справочники |
| `0003` | `org_company` + head_of_org_id → org_employee |
| `0004` | Permissions 27-30 (templates.*), seed: fin_ref_schedule_item_type, fin_ref_amount_mode, exec_ref_doc_type, exec_ref_doc_purpose, exec_ref_authority |

---

## Частые ловушки (FAQ)

| Вопрос | Правильный ответ |
|--------|-----------------|
| Где связь User ↔ Employee? | `org_employee.user_account_id` → `auth_user_account.id` (НЕ наоборот!) |
| Правовая форма — строка? | Нет, FK: `org_company.legal_form_id` → `org_ref_legal_form` |
| Валюта — enum? | Нет, FK: `*.currency_id` → `fin_ref_currency` |
| Должности — org_ref_position? | Нет, таблица `org_ref_employee_position` |
| Увольнение — fire_date? | Нет, поле `dismiss_date` |
| refresh_token в auth_user_account? | Да, добавлен в миграции 0001 |
| FK автоматически индексируются? | Нет! PostgreSQL НЕ создаёт индексы на FK — создавать явно |
