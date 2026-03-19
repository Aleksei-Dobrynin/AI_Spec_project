# ArchiCRM Backend — Phase 3: Детальные контракты API — Шаблоны услуг (M4)

> **Дополнение к:** BACKEND_PHASE_03.md
> **Источник:** Анализ фронтенд-кода (TemplateList.tsx, TemplateEdit.tsx) + реальная БД (migration_0000…0003)
> **Дата:** 2026-03-17 (ревизия 3 — актуализация после реализации фронта)
> **Подход:** DB-first — все контракты привязаны к реальной схеме БД
> **Формы:** M4.F01 (Реестр шаблонов), M4.F02 (Редактор шаблона)
> **Миграция для seed:** `archCRM_migration_0004.sql` (0003 занят Phase 1)

---

## Оглавление

0. [Расхождения БД и маппинги (Phase 3)](#0-расхождения-бд-и-маппинги)
1. [Стандартный формат ошибок](#1-стандартный-формат-ошибок)
2. [Templates — CRUD + вложенная структура](#2-templates-endpoints)
3. [Справочники для шаблонов](#3-справочники-для-шаблонов)
4. [Значения offset_reference (tmpl_stage_item)](#4-значения-offset_reference)
5. [Seed-данные (миграция)](#5-seed-данные)
6. [Фронтенд-интеграция](#6-фронтенд-интеграция)
7. [Сводная таблица endpoint-ов Phase 3](#7-сводная-таблица)

---

## 0. Расхождения БД и маппинги

### 0.1 Реальные таблицы (migration_0000) для Phase 3

| Таблица | Ключевые поля | Примечание |
|---------|--------------|------------|
| `tmpl_service` | id, tenant_id, name, code, **contract_type_id** (FK→cont_ref_contract_type), description (TEXT NOT NULL), is_active, sort_order, created_at/by, updated_at/by | Нет `is_deleted` — soft delete через `is_active = false` |
| `tmpl_stage_group` | id, tenant_id, **service_template_id** (FK→tmpl_service), name, sort_order, description (TEXT NOT NULL), created_at/by, updated_at/by | `description` NOT NULL — фронтенд отправляет `""` |
| `tmpl_stage_item` | id, tenant_id, **stage_group_template_id** (FK→tmpl_stage_group), name, code, planned_duration_days, offset_days, **offset_reference** (VARCHAR(255) NOT NULL), **specialization_id** (FK→org_ref_specialization, NOT NULL), sort_order, description (TEXT NOT NULL), created_at/by, updated_at/by | `specialization_id` обязательное! `offset_reference` обязательное! |
| `tmpl_required_doc` | id, tenant_id, **stage_item_template_id** (FK→tmpl_stage_item), doc_name, **doc_type_id** (FK→exec_ref_doc_type, NOT NULL), **doc_purpose_id** (FK→exec_ref_doc_purpose, NOT NULL), **authority_id** (FK→exec_ref_authority, NULLABLE), is_mandatory, has_expiry, default_notify_days (NULLABLE), sort_order, created_at/by, updated_at/by | `authority_id` — единственное nullable FK-поле |
| `tmpl_payment_schedule` | id, tenant_id, **service_template_id** (FK→tmpl_service), **item_type_id** (FK→fin_ref_schedule_item_type, NOT NULL), **amount_mode_id** (FK→fin_ref_amount_mode, NOT NULL), amount_value (NUMERIC(18,2)), trigger_stage_group_id (FK→tmpl_stage_group, NULLABLE), trigger_stage_item_id (FK→tmpl_stage_item, NULLABLE), offset_days_from_contract (NULLABLE), payment_term_days, sort_order, description (TEXT NOT NULL), created_at/by, updated_at/by | `trigger_*` ссылаются на группы/этапы **этого же шаблона** |

### 0.2 Статус реализации фронтенд ↔ реальная БД

| Фронтенд (текущая реализация) | Реальная БД | Статус |
|-------------------------------|-------------|--------|
| `specializationId` — Select из `org_ref_specialization` в каждом подэтапе | `tmpl_stage_item.specialization_id NOT NULL` → FK `org_ref_specialization` | ✅ Реализовано. Mock fallback `MOCK_SPECIALIZATIONS`, API: `GET /api/refs/org_ref_specialization` |
| `offsetDays` (number) + `offsetReference` (Select из 3 значений) | `tmpl_stage_item.offset_days INTEGER NOT NULL`, `offset_reference VARCHAR(255) NOT NULL` | ✅ Реализовано. Default при создании: `0`, `"contract_start"` |
| Required Documents — expand/collapse UI, add/remove, docName/docType/docPurpose/mandatory/hasExpiry | `tmpl_required_doc` — полноценная таблица с FK | ✅ Реализовано. Mock fallback для `exec_ref_doc_type`, `exec_ref_doc_purpose` |
| Payment Type — Select из `fin_ref_schedule_item_type` | `tmpl_payment_schedule.item_type_id NOT NULL` → FK `fin_ref_schedule_item_type` | ✅ Реализовано. Mock fallback `MOCK_SCHEDULE_ITEM_TYPES` |
| Amount Mode — Select из `fin_ref_amount_mode` | `tmpl_payment_schedule.amount_mode_id NOT NULL` → FK `fin_ref_amount_mode` | ✅ Реализовано. Mock fallback `MOCK_AMOUNT_MODES` |
| Group Description — multiline Textarea в Accordion body | `tmpl_stage_group.description TEXT NOT NULL` | ✅ Реализовано |
| Payment Term Days — number input в таблице графика | `tmpl_payment_schedule.payment_term_days INTEGER NOT NULL` | ✅ Реализовано |
| Payment Preview Badges — цветные chips под таблицей | — (чисто UI) | ✅ Реализовано |
| `offsetDaysFromContract` — не отображается в UI | `tmpl_payment_schedule.offset_days_from_contract INTEGER` (nullable) | ⚠️ Не реализовано (MVP — можно добавить позже, nullable) |
| `exec_ref_authority` Select — не отображается в required docs UI | `tmpl_required_doc.authority_id` → FK `exec_ref_authority` (NULLABLE) | ⚠️ Не реализовано (nullable FK, не блокирует сохранение) |
| Reorder (drag-and-drop / ↑↓ стрелки) | `sort_order` на всех уровнях | ⚠️ Не реализовано (UX-улучшение) |
| DELETE кнопка в списке шаблонов | `DELETE /api/templates/{id}` | ⚠️ Не реализовано (soft delete через `is_active = false`) |
| Все справочники загружаются при монтировании | 7 refs-endpoint-ов | ✅ Через `axiosInstance.get("/refs/{table}")` с mock fallback |
| Сохранение через `axiosInstance.post/put` | `POST /api/templates`, `PUT /api/templates/{id}` | ✅ Реализовано с mock-success fallback при отсутствии бэкенда |
| `description TEXT NOT NULL` на 3 таблицах | Пустая строка `""` допустима (NOT NULL ≠ not empty) | ✅ Бэкенд не должен reject пустую строку |

### 0.3 Необходимая миграция: `archCRM_migration_0004.sql`

> **Важно:** файл `archCRM_migration_0003.sql` уже занят (Phase 1 — `head_of_org_id` для `org_company`).

Новые таблицы/колонки не требуются — все `tmpl_*` таблицы уже существуют в `migration_0000`.

Необходимо добавить **seed-данные** в `archCRM_migration_0004.sql` (см. [раздел 5](#5-seed-данные)):

- `fin_ref_schedule_item_type` — пустая таблица, нет seed. Имеет `description TEXT NOT NULL`
- `fin_ref_amount_mode` — пустая таблица, нет seed
- `exec_ref_doc_type` — пустая таблица, нет seed
- `exec_ref_doc_purpose` — пустая таблица, нет seed. Имеет `description TEXT NOT NULL`
- `exec_ref_authority` — пустая таблица, нет seed. Имеет `short_name`, `address`, `phone`, `email`, `contact_person`, `description TEXT NOT NULL`

Также: permissions для `templates.*` и привязка к ролям.

### 0.4 Маппинг DB → JSON (camelCase)

| DB column | JSON field | Примечание |
|-----------|-----------|------------|
| `tmpl_service.contract_type_id` | `contractTypeId` | + JOIN для `contractTypeName` |
| `tmpl_service.is_active` | `isActive` | |
| `tmpl_service.sort_order` | `sortOrder` | |
| `tmpl_stage_group.service_template_id` | — | Внутренний FK, не возвращается |
| `tmpl_stage_item.stage_group_template_id` | — | Внутренний FK, не возвращается |
| `tmpl_stage_item.planned_duration_days` | `plannedDurationDays` | |
| `tmpl_stage_item.offset_days` | `offsetDays` | |
| `tmpl_stage_item.offset_reference` | `offsetReference` | VARCHAR → string as-is |
| `tmpl_stage_item.specialization_id` | `specializationId` | + JOIN для `specializationName` |
| `tmpl_required_doc.stage_item_template_id` | — | Внутренний FK, не возвращается |
| `tmpl_required_doc.doc_name` | `docName` | |
| `tmpl_required_doc.doc_type_id` | `docTypeId` | + JOIN для `docTypeName` |
| `tmpl_required_doc.doc_purpose_id` | `docPurposeId` | + JOIN для `docPurposeName` |
| `tmpl_required_doc.authority_id` | `authorityId` | NULLABLE; + JOIN для `authorityName` |
| `tmpl_required_doc.is_mandatory` | `isMandatory` | |
| `tmpl_required_doc.has_expiry` | `hasExpiry` | |
| `tmpl_required_doc.default_notify_days` | `defaultNotifyDays` | NULLABLE |
| `tmpl_payment_schedule.service_template_id` | — | Внутренний FK, не возвращается |
| `tmpl_payment_schedule.item_type_id` | `itemTypeId` | + JOIN для `itemTypeName` |
| `tmpl_payment_schedule.amount_mode_id` | `amountModeId` | + JOIN для `amountModeName` |
| `tmpl_payment_schedule.amount_value` | `amountValue` | NUMERIC(18,2) → number |
| `tmpl_payment_schedule.trigger_stage_group_id` | `triggerStageGroupId` | NULLABLE |
| `tmpl_payment_schedule.trigger_stage_item_id` | `triggerStageItemId` | NULLABLE |
| `tmpl_payment_schedule.offset_days_from_contract` | `offsetDaysFromContract` | NULLABLE |
| `tmpl_payment_schedule.payment_term_days` | `paymentTermDays` | |
| `tmpl_payment_schedule.sort_order` | `sortOrder` | |

### 0.5 Обработка `tenant_id` / `created_by` / `updated_by`

Все `tmpl_*` таблицы содержат:

| Поле | Тип | Источник | Примечание |
|------|-----|----------|------------|
| `tenant_id` | `INTEGER NOT NULL` | Из JWT claims (`X-Tenant-Id` или `tenantId` claim) | Проставляется на **все** записи: tmpl_service, tmpl_stage_group, tmpl_stage_item, tmpl_required_doc, tmpl_payment_schedule |
| `created_by` | `INTEGER` (FK→org_employee, NULLABLE) | Из JWT claims → `employee_id` (через `org_employee.user_account_id = currentUserId`) | Проставляется при INSERT |
| `updated_by` | `INTEGER` (FK→org_employee, NULLABLE) | То же | Проставляется при INSERT и UPDATE |
| `created_at` | `TIMESTAMPTZ NOT NULL` | `NOW()` на сервере | |
| `updated_at` | `TIMESTAMPTZ NOT NULL` | `NOW()` на сервере | |

**Для вложенных записей в одной транзакции:**

```csharp
// В Application Service при сохранении шаблона:
var tenantId = _currentUser.TenantId;     // из JWT
var employeeId = _currentUser.EmployeeId; // resolve: org_employee.user_account_id = currentUserId
var now = DateTime.UtcNow;

// Все INSERT-ы в транзакции используют одни и те же значения:
// tenant_id = tenantId, created_by = employeeId, updated_by = employeeId,
// created_at = now, updated_at = now
```

> **Важно:** `created_by` / `updated_by` — FK на `org_employee`, а не на `auth_user_account`. Нужно резолвить employee_id через запрос:
> ```sql
> SELECT id FROM org_employee WHERE user_account_id = @CurrentUserId AND tenant_id = @TenantId LIMIT 1;
> ```

---

## 1. Стандартный формат ошибок

Все endpoint-ы при ошибках возвращают единый формат (из `ExceptionMiddleware`, определён в Phase 0).

```jsonc
{
  "code": "VALIDATION_ERROR",
  "message": "Описание ошибки",
  "errors": {
    "field": ["Сообщение"]
  },
  "traceId": "abc-123-def"
}
```

### 1.1 Примеры ошибок для Phase 3

**400 — Ошибка валидации (FluentValidation):**

```json
{
  "code": "VALIDATION_ERROR",
  "message": "Ошибка валидации",
  "errors": {
    "name": ["Название обязательно"],
    "code": ["Код обязателен", "Допустимы только латиница, цифры и символ _"],
    "stageGroups[0].stageItems[1].specializationId": ["Специализация не найдена"],
    "paymentSchedule[0].itemTypeId": ["Тип платежа не найден"]
  },
  "traceId": "f47ac10b-58cc-4372-a567-0e02b2c3d479"
}
```

**404 — Шаблон не найден:**

```json
{
  "code": "NOT_FOUND",
  "message": "Шаблон с id=99 не найден",
  "traceId": "550e8400-e29b-41d4-a716-446655440000"
}
```

**409 — Конфликт (код дублируется / шаблон используется):**

```json
{
  "code": "CONFLICT",
  "message": "Шаблон с кодом 'design' уже существует",
  "traceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8"
}
```

```json
{
  "code": "CONFLICT",
  "message": "Невозможно деактивировать шаблон, используемый в 3 контрактах",
  "traceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8"
}
```

**422 — Доменная ошибка:**

```json
{
  "code": "DOMAIN_ERROR",
  "message": "Сумма процентов в графике платежей превышает 100%",
  "traceId": "6ba7b814-9dad-11d1-80b4-00c04fd430c8"
}
```

---

## 2. Templates Endpoints

### 2.1 GET `/api/templates`

**Атрибуты:** `[Authorize]`, `[RequirePermission("templates.read")]`

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `page` | int | Страница (default: 1) |
| `pageSize` | int | Размер (default: 20) |
| `sort` | string | Сортировка, напр. `name:asc`, `code:desc` |
| `filter.isActive` | bool | Фильтр по активности |
| `filter.contractTypeId` | int | Фильтр по типу контракта |
| `filter.search` | string | Поиск по name, code (ILIKE) |

**Response 200 (`PagedResponse<TemplateListDto>`):**

```json
{
  "items": [
    {
      "id": 1,
      "name": "Проектирование",
      "code": "design",
      "contractTypeId": 3,
      "contractTypeName": "Проектирование",
      "contractTypeColor": null,
      "groupCount": 4,
      "itemCount": 12,
      "docCount": 10,
      "paymentScheduleCount": 3,
      "isActive": true
    }
  ],
  "total": 3,
  "page": 1
}
```

**SQL (агрегация):**

```sql
SELECT s.id, s.name, s.code, s.contract_type_id, ct.name AS contract_type_name,
       s.is_active,
       (SELECT COUNT(*) FROM tmpl_stage_group g WHERE g.service_template_id = s.id) AS group_count,
       (SELECT COUNT(*) FROM tmpl_stage_item i
        JOIN tmpl_stage_group g ON g.id = i.stage_group_template_id
        WHERE g.service_template_id = s.id) AS item_count,
       (SELECT COUNT(*) FROM tmpl_required_doc rd
        JOIN tmpl_stage_item i ON i.id = rd.stage_item_template_id
        JOIN tmpl_stage_group g ON g.id = i.stage_group_template_id
        WHERE g.service_template_id = s.id) AS doc_count,
       (SELECT COUNT(*) FROM tmpl_payment_schedule ps WHERE ps.service_template_id = s.id) AS payment_schedule_count
FROM tmpl_service s
LEFT JOIN cont_ref_contract_type ct ON ct.id = s.contract_type_id
WHERE s.tenant_id = @TenantId
  AND (@Search IS NULL OR s.name ILIKE '%' || @Search || '%' OR s.code ILIKE '%' || @Search || '%')
  AND (@IsActive IS NULL OR s.is_active = @IsActive)
  AND (@ContractTypeId IS NULL OR s.contract_type_id = @ContractTypeId)
ORDER BY s.sort_order, s.name
LIMIT @PageSize OFFSET (@Page - 1) * @PageSize;
```

**Response 404:** если `page` больше доступных — возвращать пустой `items: []`, не 404.

---

### 2.2 GET `/api/templates/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("templates.read")]`

**Response 200 (`TemplateDetailDto` — deep nested):**

```json
{
  "id": 1,
  "name": "Проектирование",
  "code": "design",
  "contractTypeId": 3,
  "contractTypeName": "Проектирование",
  "description": "Шаблон для договоров на проектирование",
  "isActive": true,
  "sortOrder": 10,
  "stageGroups": [
    {
      "id": 1,
      "name": "Подготовительные работы",
      "sortOrder": 1,
      "description": "Сбор исходных данных",
      "stageItems": [
        {
          "id": 1,
          "name": "Правоустанавливающие документы",
          "code": "PRAV",
          "plannedDurationDays": 5,
          "offsetDays": 0,
          "offsetReference": "contract_start",
          "specializationId": 1,
          "specializationName": "Архитектурные решения",
          "sortOrder": 1,
          "description": "",
          "requiredDocs": [
            {
              "id": 1,
              "docName": "Свидетельство о праве собственности",
              "docTypeId": 1,
              "docTypeName": "Справка",
              "docPurposeId": 1,
              "docPurposeName": "Основной",
              "authorityId": null,
              "authorityName": null,
              "isMandatory": true,
              "hasExpiry": false,
              "defaultNotifyDays": null,
              "sortOrder": 1
            }
          ]
        }
      ]
    }
  ],
  "paymentSchedule": [
    {
      "id": 1,
      "itemTypeId": 1,
      "itemTypeName": "Предоплата",
      "amountModeId": 2,
      "amountModeName": "Процент",
      "amountValue": 30,
      "triggerStageGroupId": null,
      "triggerStageItemId": null,
      "offsetDaysFromContract": null,
      "paymentTermDays": 5,
      "sortOrder": 1,
      "description": "Аванс 30%"
    }
  ]
}
```

**SQL (мультизапрос — Dapper `QueryMultipleAsync`):**

```sql
-- Query 1: tmpl_service
SELECT s.*, ct.name AS contract_type_name
FROM tmpl_service s
LEFT JOIN cont_ref_contract_type ct ON ct.id = s.contract_type_id
WHERE s.id = @Id AND s.tenant_id = @TenantId;

-- Query 2: tmpl_stage_group
SELECT g.*
FROM tmpl_stage_group g
WHERE g.service_template_id = @Id AND g.tenant_id = @TenantId
ORDER BY g.sort_order;

-- Query 3: tmpl_stage_item + specialization name
SELECT i.*, sp.name AS specialization_name
FROM tmpl_stage_item i
JOIN tmpl_stage_group g ON g.id = i.stage_group_template_id
LEFT JOIN org_ref_specialization sp ON sp.id = i.specialization_id
WHERE g.service_template_id = @Id AND i.tenant_id = @TenantId
ORDER BY i.sort_order;

-- Query 4: tmpl_required_doc + doc type/purpose/authority names
SELECT rd.*,
       dt.name AS doc_type_name,
       dp.name AS doc_purpose_name,
       a.name AS authority_name
FROM tmpl_required_doc rd
JOIN tmpl_stage_item i ON i.id = rd.stage_item_template_id
JOIN tmpl_stage_group g ON g.id = i.stage_group_template_id
LEFT JOIN exec_ref_doc_type dt ON dt.id = rd.doc_type_id
LEFT JOIN exec_ref_doc_purpose dp ON dp.id = rd.doc_purpose_id
LEFT JOIN exec_ref_authority a ON a.id = rd.authority_id
WHERE g.service_template_id = @Id AND rd.tenant_id = @TenantId
ORDER BY rd.sort_order;

-- Query 5: tmpl_payment_schedule + type/mode names
SELECT ps.*,
       sit.name AS item_type_name,
       am.name AS amount_mode_name
FROM tmpl_payment_schedule ps
LEFT JOIN fin_ref_schedule_item_type sit ON sit.id = ps.item_type_id
LEFT JOIN fin_ref_amount_mode am ON am.id = ps.amount_mode_id
WHERE ps.service_template_id = @Id AND ps.tenant_id = @TenantId
ORDER BY ps.sort_order;
```

Собрать nested-структуру в C# Application Service:
1. Map items → groups (по `stage_group_template_id`)
2. Map required docs → items (по `stage_item_template_id`)
3. Присвоить groups и paymentSchedule к service

**Response 404:** `{ "code": "NOT_FOUND", "message": "Шаблон с id=99 не найден" }`

---

### 2.3 POST `/api/templates`

**Атрибуты:** `[Authorize]`, `[RequirePermission("templates.create")]`

**Request body (`TemplateSaveDto`):**

```json
{
  "name": "Новый шаблон",
  "code": "new_template",
  "contractTypeId": 3,
  "description": "Описание",
  "isActive": true,
  "sortOrder": 10,
  "stageGroups": [
    {
      "name": "Группа 1",
      "sortOrder": 0,
      "description": "",
      "stageItems": [
        {
          "name": "Подэтап 1",
          "code": "ITEM1",
          "plannedDurationDays": 5,
          "offsetDays": 0,
          "offsetReference": "contract_start",
          "specializationId": 1,
          "sortOrder": 0,
          "description": "",
          "requiredDocs": [
            {
              "docName": "Документ",
              "docTypeId": 1,
              "docPurposeId": 1,
              "authorityId": null,
              "isMandatory": true,
              "hasExpiry": false,
              "defaultNotifyDays": null,
              "sortOrder": 0
            }
          ]
        }
      ]
    }
  ],
  "paymentSchedule": [
    {
      "itemTypeId": 1,
      "amountModeId": 2,
      "amountValue": 30,
      "triggerStageGroupId": null,
      "triggerStageItemId": null,
      "offsetDaysFromContract": null,
      "paymentTermDays": 5,
      "sortOrder": 0,
      "description": "Аванс"
    }
  ]
}
```

**⚠️ Фронтенд передаёт `*Name` поля (read-only) в теле запроса:**

Фронтенд отправляет полную модель `stageGroups → stageItems → requiredDocs`, включая read-only поля: `specializationName`, `docTypeName`, `docPurposeName`, `authorityName`, `itemTypeName`, `amountModeName`. Также могут присутствовать `id` полей (при обновлении существующих записей).

Бэкенд должен **игнорировать** эти поля при десериализации (не маппить в Entity, не валидировать). Рекомендуется использовать `[JsonIgnore]` или настройку Mapster/AutoMapper `Ignore()` для `*Name` полей в `SaveDto`.

**Валидация (FluentValidation):**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `name` | Обязательное, макс 255 | Название обязательно |
| `code` | Обязательное, макс 100, regex `^[a-z0-9_]+$` | Код обязателен / Допустимы только латиница, цифры и _ |
| `code` | Уникальный в tenant | Шаблон с таким кодом уже существует (409) |
| `contractTypeId` | > 0, существует в `cont_ref_contract_type` WHERE tenant_id = @TenantId | Тип контракта не найден |
| `description` | (любая строка, включая `""`) | — NOT NULL в БД, пустая строка допустима |
| `sortOrder` | >= 0 | Порядок сортировки не может быть отрицательным |
| `stageGroups[].name` | Обязательное, макс 255 | Название группы обязательно |
| `stageGroups[].description` | (любая строка, включая `""`) | — |
| `stageGroups[].stageItems[].name` | Обязательное, макс 255 | Название подэтапа обязательно |
| `stageGroups[].stageItems[].code` | Обязательное, макс 100, regex `^[A-Z0-9_]+$` | Код подэтапа обязателен |
| `stageGroups[].stageItems[].plannedDurationDays` | > 0 | Длительность должна быть > 0 |
| `stageGroups[].stageItems[].offsetDays` | >= 0 | Смещение не может быть отрицательным |
| `stageGroups[].stageItems[].offsetReference` | Одно из: `contract_start`, `previous_item`, `group_start` | Недопустимая точка отсчёта |
| `stageGroups[].stageItems[].specializationId` | Существует в `org_ref_specialization` | Специализация не найдена |
| `stageGroups[].stageItems[].requiredDocs[].docName` | Обязательное, макс 255 | Название документа обязательно |
| `stageGroups[].stageItems[].requiredDocs[].docTypeId` | Существует в `exec_ref_doc_type` | Тип документа не найден |
| `stageGroups[].stageItems[].requiredDocs[].docPurposeId` | Существует в `exec_ref_doc_purpose` | Назначение документа не найдено |
| `stageGroups[].stageItems[].requiredDocs[].authorityId` | NULL или существует в `exec_ref_authority` | Утверждающий орган не найден |
| `paymentSchedule[].itemTypeId` | Существует в `fin_ref_schedule_item_type` | Тип платежа не найден |
| `paymentSchedule[].amountModeId` | Существует в `fin_ref_amount_mode` | Режим суммы не найден |
| `paymentSchedule[].amountValue` | > 0 | Сумма должна быть > 0 |
| `paymentSchedule[].paymentTermDays` | > 0 | Срок оплаты должен быть > 0 |

**Логика сохранения (одна транзакция):**

```sql
BEGIN;

-- 1. Проверка уникальности кода
SELECT COUNT(*) FROM tmpl_service WHERE code = @Code AND tenant_id = @TenantId;
-- Если > 0 → ROLLBACK, вернуть 409

-- 2. INSERT tmpl_service
INSERT INTO tmpl_service (tenant_id, name, code, contract_type_id, description, is_active, sort_order, created_at, created_by, updated_at, updated_by)
VALUES (@TenantId, @Name, @Code, @ContractTypeId, @Description, @IsActive, @SortOrder, NOW(), @EmployeeId, NOW(), @EmployeeId)
RETURNING id;  -- → @ServiceId

-- 3. Для каждой группы
INSERT INTO tmpl_stage_group (tenant_id, service_template_id, name, sort_order, description, created_at, created_by, updated_at, updated_by)
VALUES (@TenantId, @ServiceId, @GroupName, @GroupSort, @GroupDesc, NOW(), @EmployeeId, NOW(), @EmployeeId)
RETURNING id;  -- → @GroupId

-- 4. Для каждого подэтапа
INSERT INTO tmpl_stage_item (tenant_id, stage_group_template_id, name, code, planned_duration_days, offset_days, offset_reference, specialization_id, sort_order, description, created_at, created_by, updated_at, updated_by)
VALUES (@TenantId, @GroupId, @ItemName, @ItemCode, @Days, @OffsetDays, @OffsetRef, @SpecId, @ItemSort, @ItemDesc, NOW(), @EmployeeId, NOW(), @EmployeeId)
RETURNING id;  -- → @ItemId

-- 5. Для каждого required doc
INSERT INTO tmpl_required_doc (tenant_id, stage_item_template_id, doc_name, doc_type_id, doc_purpose_id, authority_id, is_mandatory, has_expiry, default_notify_days, sort_order, created_at, created_by, updated_at, updated_by)
VALUES (@TenantId, @ItemId, @DocName, @DocTypeId, @DocPurposeId, @AuthId, @IsMandatory, @HasExpiry, @NotifyDays, @DocSort, NOW(), @EmployeeId, NOW(), @EmployeeId);

-- 6. Для каждой строки графика платежей
-- ВАЖНО: trigger_stage_group_id / trigger_stage_item_id — ссылаются на НОВЫЕ id групп/этапов.
-- Фронтенд передаёт NULL (пока) или временные индексы → бэкенд резолвит после вставки групп/этапов.
INSERT INTO tmpl_payment_schedule (tenant_id, service_template_id, item_type_id, amount_mode_id, amount_value, trigger_stage_group_id, trigger_stage_item_id, offset_days_from_contract, payment_term_days, sort_order, description, created_at, created_by, updated_at, updated_by)
VALUES (@TenantId, @ServiceId, @ItemTypeId, @AmountModeId, @AmountValue, @TriggerGroupId, @TriggerItemId, @OffsetDays, @PaymentTermDays, @PaySort, @PayDesc, NOW(), @EmployeeId, NOW(), @EmployeeId);

COMMIT;
```

**Response 201:** полный `TemplateDetailDto` (как в GET /api/templates/{id})

---

### 2.4 PUT `/api/templates/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("templates.update")]`

**Request body:** Аналогично POST (`TemplateSaveDto`). Полная замена вложенной структуры.

> **Примечание:** `contractTypeId` передаётся всегда. На фронтенде поле disabled при редактировании, но бэкенд может разрешить смену типа контракта, если шаблон не используется в контрактах. Если используется — вернуть 409.

**Каскадное удаление при обновлении (DELETE-INSERT стратегия):**

> **⚠️ Критически важно:** FK-ограничения в БД **без CASCADE** (простой `REFERENCES`). Порядок DELETE обязателен для избежания FK-violation. Кроме того, внешние таблицы ссылаются на `tmpl_*` записи:
>
> | Внешняя таблица | FK-колонка | Ссылается на |
> |-----------------|-----------|--------------|
> | `exec_document` | `source_template_id` | `tmpl_required_doc(id)` |
> | `exec_stage_item` | `source_template_id` | `tmpl_stage_item(id)` |
> | `exec_stage_group` | `source_template_id` | `tmpl_stage_group(id)` |
> | `fin_schedule_item` | `source_template_id` | `tmpl_payment_schedule(id)` |
>
> **Стратегия обновления:** Если шаблон уже использовался (есть контракты с `service_template_id = @Id`), использовать **merge-стратегию** (upsert по id) вместо delete-insert, чтобы не ломать `source_template_id` ссылки.
>
> Если шаблон **не использовался** в контрактах — безопасен delete-insert.

**Логика обновления (транзакция, delete-insert для неиспользуемого шаблона):**

```sql
BEGIN;

-- 0. Проверить, используется ли шаблон
SELECT COUNT(*) FROM cont_contract WHERE service_template_id = @Id AND tenant_id = @TenantId;
-- Если > 0, использовать merge-стратегию (не описана здесь, реализовать отдельно)

-- 1. UPDATE tmpl_service
UPDATE tmpl_service
SET name = @Name, code = @Code, contract_type_id = @ContractTypeId,
    description = @Description, is_active = @IsActive, sort_order = @SortOrder,
    updated_at = NOW(), updated_by = @EmployeeId
WHERE id = @Id AND tenant_id = @TenantId;

-- 2. DELETE дочерние записи В ПРАВИЛЬНОМ ПОРЯДКЕ (листья → корни)
-- Шаг 2a: tmpl_required_doc (самый глубокий уровень)
DELETE FROM tmpl_required_doc
WHERE stage_item_template_id IN (
    SELECT i.id FROM tmpl_stage_item i
    JOIN tmpl_stage_group g ON g.id = i.stage_group_template_id
    WHERE g.service_template_id = @Id
);

-- Шаг 2b: tmpl_payment_schedule (ссылается на stage_group/stage_item)
DELETE FROM tmpl_payment_schedule WHERE service_template_id = @Id;

-- Шаг 2c: tmpl_stage_item (ссылается на stage_group)
DELETE FROM tmpl_stage_item
WHERE stage_group_template_id IN (
    SELECT id FROM tmpl_stage_group WHERE service_template_id = @Id
);

-- Шаг 2d: tmpl_stage_group (самый верхний дочерний уровень)
DELETE FROM tmpl_stage_group WHERE service_template_id = @Id;

-- 3. INSERT новые дочерние записи (как в POST, шаги 3–6)
-- ...

COMMIT;
```

> **Порядок DELETE критичен:**
> 1. `tmpl_required_doc` (leaf) — ссылается на `tmpl_stage_item`
> 2. `tmpl_payment_schedule` — ссылается на `tmpl_stage_group` и `tmpl_stage_item` через trigger_* FK
> 3. `tmpl_stage_item` — ссылается на `tmpl_stage_group`
> 4. `tmpl_stage_group` — ссылается на `tmpl_service`
>
> Попытка удалить в другом порядке → `23503 foreign_key_violation`.

**Response 200:** обновлённый `TemplateDetailDto`

**Response 404:** `{ "code": "NOT_FOUND", "message": "Шаблон с id=99 не найден" }`

**Response 409:** `{ "code": "CONFLICT", "message": "Шаблон с кодом 'xxx' уже существует" }` (если код изменён на уже занятый)

---

### 2.5 DELETE `/api/templates/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("templates.delete")]`

**Действие:** Soft delete → `UPDATE tmpl_service SET is_active = false WHERE id = @Id AND tenant_id = @TenantId`

**Бизнес-правила:**

- Если шаблон используется в `cont_contract.service_template_id` → `409: "Невозможно деактивировать шаблон, используемый в контрактах"`
- Если шаблон уже неактивен → `200` (идемпотентно, или `409` если strict)

**Response:** `204 No Content`

**Response 404:** `{ "code": "NOT_FOUND", "message": "Шаблон с id=99 не найден" }`

**Response 409:** `{ "code": "CONFLICT", "message": "Невозможно деактивировать шаблон, используемый в 3 контрактах" }`

---

## 3. Справочники для шаблонов

Фронтенд загружает следующие справочники для редактора шаблона (M4.F02):

| Endpoint | DB-таблица | Использование в UI | Нужны seed-данные? |
|----------|-----------|-------------------|-------------------|
| `GET /api/refs/cont_ref_contract_type` | `cont_ref_contract_type` | Выбор типа контракта (Block 1, Select) | ✅ Есть в seed 0002 |
| `GET /api/refs/org_ref_specialization` | `org_ref_specialization` | Выбор специализации подэтапа (Select) | ✅ Есть в seed 0002 |
| `GET /api/refs/fin_ref_schedule_item_type` | `fin_ref_schedule_item_type` | Тип платежа (Select в таблице графика) | ❌ Нет — нужна миграция |
| `GET /api/refs/fin_ref_amount_mode` | `fin_ref_amount_mode` | Режим суммы: Фикс/Процент (Select) | ❌ Нет — нужна миграция |
| `GET /api/refs/exec_ref_doc_type` | `exec_ref_doc_type` | Тип документа в required docs (Select) | ❌ Нет — нужна миграция |
| `GET /api/refs/exec_ref_doc_purpose` | `exec_ref_doc_purpose` | Назначение документа (Select) | ❌ Нет — нужна миграция |
| `GET /api/refs/exec_ref_authority` | `exec_ref_authority` | Утверждающий орган (Select, nullable) | ❌ Нет — нужна миграция |

Все таблицы уже в whitelist Generic Refs API (Phase 2). Таблицы существуют в `migration_0000`, но 5 из них не имеют seed-данных.

---

## 4. Значения offset_reference (tmpl_stage_item)

Поле `offset_reference` в БД — `VARCHAR(255) NOT NULL`. Допустимые значения:

| Значение | Описание | UI-текст (ru) |
|----------|----------|---------------|
| `contract_start` | От начала контракта | От начала контракта |
| `previous_item` | От окончания предыдущего подэтапа | От предыдущего подэтапа |
| `group_start` | От начала группы | От начала группы |

Фронтенд передаёт эти строки как есть. Бэкенд валидирует: если значение не из списка → `400`.

---

## 5. Seed-данные

### 5.1 Необходимая миграция: `archCRM_migration_0004.sql`

> **Важно:** `archCRM_migration_0003.sql` уже занят (Phase 1 — `head_of_org_id`).
> Seed проверен по реальным DDL из `archCRM_migration_0000.sql` — включает все NOT NULL поля.

```sql
-- ============================================================================
-- ArchiCRM Migration 0004: Seed data for Phase 3 (Templates)
-- Date: 2026-03-17
-- Depends on: archCRM_migration_0003.sql
-- Adds seed data for reference tables used by template editor (M4.F02)
-- Adds permissions for templates.* module
-- ============================================================================

BEGIN;

-- ─── fin_ref_schedule_item_type (типы платежей графика) ──────────────────
-- DDL: id, tenant_id, name, code, description(TEXT NOT NULL), is_active, created_at/by, updated_at/by
INSERT INTO fin_ref_schedule_item_type (id, tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Предоплата',             'prepay',   'Авансовый платёж до начала работ',    true, NOW(), NOW()),
(2, 1, 'Промежуточный',          'interim',  'Промежуточная оплата по этапам',      true, NOW(), NOW()),
(3, 1, 'Окончательный расчёт',   'final',    'Финальная оплата после завершения',   true, NOW(), NOW());

SELECT setval('fin_ref_schedule_item_type_id_seq', 3);

-- ─── fin_ref_amount_mode (режим суммы) ──────────────────────────────────
-- DDL: id, tenant_id, name, code, is_active, created_at/by, updated_at/by
INSERT INTO fin_ref_amount_mode (id, tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 1, 'Фиксированная сумма', 'fixed',    true, NOW(), NOW()),
(2, 1, 'Процент',             'percent',  true, NOW(), NOW());

SELECT setval('fin_ref_amount_mode_id_seq', 2);

-- ─── exec_ref_doc_type (типы документов) ────────────────────────────────
-- DDL: id, tenant_id, name, code, is_active, created_at/by, updated_at/by
INSERT INTO exec_ref_doc_type (id, tenant_id, name, code, is_active, created_at, updated_at) VALUES
(1, 1, 'Справка',     'certificate',   true, NOW(), NOW()),
(2, 1, 'Акт',         'act',           true, NOW(), NOW()),
(3, 1, 'Протокол',    'protocol',      true, NOW(), NOW()),
(4, 1, 'Заключение',  'conclusion',    true, NOW(), NOW()),
(5, 1, 'Разрешение',  'permit',        true, NOW(), NOW()),
(6, 1, 'Чертёж',      'drawing',       true, NOW(), NOW()),
(7, 1, 'Техническое задание', 'tech_task', true, NOW(), NOW()),
(8, 1, 'Пояснительная записка', 'explanatory_note', true, NOW(), NOW());

SELECT setval('exec_ref_doc_type_id_seq', 8);

-- ─── exec_ref_doc_purpose (назначение документа) ────────────────────────
-- DDL: id, tenant_id, name, code, description(TEXT NOT NULL), is_active, created_at/by, updated_at/by
INSERT INTO exec_ref_doc_purpose (id, tenant_id, name, code, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Основной',         'primary',       'Основной рабочий документ',              true, NOW(), NOW()),
(2, 1, 'Дополнительный',   'supplementary', 'Дополнительный / справочный документ',   true, NOW(), NOW()),
(3, 1, 'Архивный',         'archive',       'Документ для архивного хранения',        true, NOW(), NOW()),
(4, 1, 'Согласовательный', 'approval',      'Документ для согласования',              true, NOW(), NOW());

SELECT setval('exec_ref_doc_purpose_id_seq', 4);

-- ─── exec_ref_authority (утверждающие органы) ────────────────────────────
-- DDL: id, tenant_id, name, short_name(NOT NULL), code, address, phone, email, contact_person, description(TEXT NOT NULL), is_active, created_at/by, updated_at/by
INSERT INTO exec_ref_authority (id, tenant_id, name, short_name, code, address, phone, email, contact_person, description, is_active, created_at, updated_at) VALUES
(1, 1, 'Государственная инспекция по архитектуре и строительству', 'Госархстройинспекция', 'gasi',
 'г. Бишкек, ул. Токтогула, 44', '0312-62-06-00', NULL, NULL, 'Государственный контроль в сфере строительства', true, NOW(), NOW()),
(2, 1, 'Бишкекглавархитектура', 'БГА', 'bga',
 'г. Бишкек, ул. Чуй, 166', '0312-62-43-21', NULL, NULL, 'Главное архитектурное управление города Бишкек', true, NOW(), NOW()),
(3, 1, 'Управление земельных ресурсов', 'Земельное управление', 'land_dept',
 NULL, NULL, NULL, NULL, 'Управление по земельным ресурсам', true, NOW(), NOW()),
(4, 1, 'Министерство чрезвычайных ситуаций КР', 'МЧС КР', 'mchs',
 'г. Бишкек, ул. Токтогула, 4', '0312-54-29-40', NULL, NULL, 'Контроль пожарной безопасности', true, NOW(), NOW()),
(5, 1, 'Санитарно-эпидемиологическая служба', 'СЭС', 'ses',
 NULL, NULL, NULL, NULL, 'Санитарный контроль и надзор', true, NOW(), NOW());

SELECT setval('exec_ref_authority_id_seq', 5);

-- ─── auth_permission (templates.*) ──────────────────────────────────────
-- Проверить последний id: SELECT MAX(id) FROM auth_permission;
-- Предполагается, что Phase 2 использовала id до 26
INSERT INTO auth_permission (id, name, code, resource, action, description, created_at, updated_at) VALUES
(27, 'Просмотр шаблонов',       'templates.read',    'templates', 'read',   'Просмотр шаблонов услуг', NOW(), NOW()),
(28, 'Создание шаблонов',       'templates.create',  'templates', 'create', 'Создание шаблонов услуг', NOW(), NOW()),
(29, 'Редактирование шаблонов', 'templates.update',  'templates', 'update', 'Редактирование шаблонов', NOW(), NOW()),
(30, 'Удаление шаблонов',       'templates.delete',  'templates', 'delete', 'Деактивация шаблонов',    NOW(), NOW());

SELECT setval('auth_permission_id_seq', 30);

-- Администратор и Руководитель: все templates.*
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, r.id, p.id, NOW(), NOW()
FROM auth_role r, auth_permission p
WHERE r.code IN ('admin', 'manager') AND p.code LIKE 'templates.%';

-- Архитектор: templates.read + templates.update (может редактировать шаблоны)
INSERT INTO auth_role_permission (tenant_id, role_id, permission_id, created_at, updated_at)
SELECT 1, r.id, p.id, NOW(), NOW()
FROM auth_role r, auth_permission p
WHERE r.code = 'architect' AND p.code IN ('templates.read', 'templates.update');

COMMIT;
```

---

## 6. Фронтенд-интеграция

### 6.1 Какие компоненты используют какие API

| Фронтенд-компонент | API endpoint | Тип запроса | Fallback (mock) |
|---------------------|-------------|-------------|----------------|
| `TemplateList.tsx` — DataGrid | `GET /api/templates` | `useList<ITemplateListDto>` (Refine, `errorNotification: false`) | `MOCK_TEMPLATES_LIST` при ошибке |
| `TemplateEdit.tsx` — загрузка шаблона | `GET /api/templates/{id}` | `useOne<ITemplateDetailDto>` (Refine, `errorNotification: false`, `retry: false`) | `MOCK_TEMPLATE_DETAIL` при ошибке |
| `TemplateEdit.tsx` — создание | `POST /api/templates` | `axiosInstance.post("/templates", saveDto)` | Mock-success notification при ошибке |
| `TemplateEdit.tsx` — обновление | `PUT /api/templates/{id}` | `axiosInstance.put("/templates/{id}", saveDto)` | Mock-success notification при ошибке |
| `TemplateEdit.tsx` — тип контракта | `GET /api/refs/cont_ref_contract_type` | `axiosInstance.get()` в `useEffect` | `MOCK_CONTRACT_TYPES` hardcoded |
| `TemplateEdit.tsx` — специализации | `GET /api/refs/org_ref_specialization` | `axiosInstance.get()` в `useEffect` | `MOCK_SPECIALIZATIONS` hardcoded |
| `TemplateEdit.tsx` — типы платежа | `GET /api/refs/fin_ref_schedule_item_type` | `axiosInstance.get()` в `useEffect` | `MOCK_SCHEDULE_ITEM_TYPES` hardcoded |
| `TemplateEdit.tsx` — режимы суммы | `GET /api/refs/fin_ref_amount_mode` | `axiosInstance.get()` в `useEffect` | `MOCK_AMOUNT_MODES` hardcoded |
| `TemplateEdit.tsx` — типы документов | `GET /api/refs/exec_ref_doc_type` | `axiosInstance.get()` в `useEffect` | `MOCK_DOC_TYPES` hardcoded |
| `TemplateEdit.tsx` — назначения документов | `GET /api/refs/exec_ref_doc_purpose` | `axiosInstance.get()` в `useEffect` | `MOCK_DOC_PURPOSES` hardcoded |
| `TemplateList.tsx` — клик по имени | Навигация → `/settings/templates/:id` | — | — |
| `TemplateList.tsx` — кнопка [+ Создать] | Навигация → `/settings/templates/new` (route без `:id` param → `isNew = !id → true`) | — | — |

### 6.2 Маппинг mock → API → реальная БД

| Mock-константа (TemplateEdit.tsx) | API endpoint | DB-таблица |
|-----------------------------------|-------------|------------|
| `MOCK_TEMPLATES_LIST` (templateData.ts) | `GET /api/templates` → `items[]` | `tmpl_service` + агрегация подзапросов |
| `MOCK_TEMPLATE_DETAIL` (templateData.ts) | `GET /api/templates/{id}` | `tmpl_service` + nested JOIN-ы |
| `MOCK_CONTRACT_TYPES` (5 записей) | `GET /api/refs/cont_ref_contract_type` | `cont_ref_contract_type` |
| `MOCK_SPECIALIZATIONS` (8 записей) | `GET /api/refs/org_ref_specialization` | `org_ref_specialization` |
| `MOCK_SCHEDULE_ITEM_TYPES` (3 записи) | `GET /api/refs/fin_ref_schedule_item_type` | `fin_ref_schedule_item_type` |
| `MOCK_AMOUNT_MODES` (2 записи) | `GET /api/refs/fin_ref_amount_mode` | `fin_ref_amount_mode` |
| `MOCK_DOC_TYPES` (6 записей) | `GET /api/refs/exec_ref_doc_type` | `exec_ref_doc_type` |
| `MOCK_DOC_PURPOSES` (3 записи) | `GET /api/refs/exec_ref_doc_purpose` | `exec_ref_doc_purpose` |
| — (не используется в UI) | `GET /api/refs/exec_ref_authority` | `exec_ref_authority` |

### 6.3 Паттерн загрузки данных (текущая реализация)

1. **Списочная страница (TemplateList):** `useList` → Refine dataProvider → `GET /api/templates`. Refine errorNotification отключён (`errorNotification: false`). При ошибке API — показывает пустой список (Refine default).

2. **Редактор (TemplateEdit):** `useOne` → `GET /api/templates/{id}`. При ошибке API → `useEffect` загружает `MOCK_TEMPLATE_DETAIL`. `retry: false` — не повторяет запрос при ошибке.

3. **Справочники (все 6 endpoint-ов):** Загружаются в `useEffect` при монтировании компонента через `axiosInstance.get("/refs/{tableName}")`. При ошибке каждого → устанавливается соответствующая `MOCK_*` константа. Загрузка для **всех** режимов (new + edit).

4. **Сохранение:** Прямой вызов `axiosInstance.post("/templates", dto)` (new) или `axiosInstance.put("/templates/{id}", dto)` (edit). При успехе → CustomEvent `refine-notification` (success) + navigate. При ошибке → CustomEvent `refine-notification` с "(mock)" текстом + navigate (позволяет работать без бэкенда).

5. **`isNew` определение:** `const isNew = !id;` — route `/settings/templates/new` не имеет параметра `:id`, поэтому `useParams()` возвращает `undefined` → `isNew = true`.

### 6.4 Оставшиеся пробелы фронтенда

| # | Компонент | Что отсутствует | Какой API-endpoint нужен | Приоритет |
|---|-----------|----------------|--------------------------|-----------|
| 1 | `TemplateEdit.tsx` — required docs | Select для `authorityId` (утверждающий орган) | `GET /api/refs/exec_ref_authority` | Низкий (nullable FK) |
| 2 | `TemplateEdit.tsx` — график | Поле `offsetDaysFromContract` | Нет нового endpoint-а (поле в DTO) | Низкий (nullable) |
| 3 | `TemplateEdit.tsx` — все уровни | Reorder (drag-and-drop или стрелки ↑/↓) | Нет нового endpoint-а — менять `sortOrder` в state | Средний (UX) |
| 4 | `TemplateList.tsx` | Кнопка DELETE (деактивация) в строках | `DELETE /api/templates/{id}` | Средний |
| 5 | `TemplateEdit.tsx` — график | Trigger-привязка к группе/этапу (Select `triggerStageGroupId`) | Нет нового endpoint-а — данные уже в DTO | Низкий |

> **Все обязательные NOT NULL FK-поля реализованы.** Оставшиеся пробелы — nullable поля и UX-улучшения.

---

## 7. Сводная таблица endpoint-ов Phase 3

| Method | Path | Permission | Request | Response | Примечание |
|--------|------|------------|---------|----------|------------|
| GET | `/api/templates` | `templates.read` | query params | `PagedResponse<TemplateListDto>` 200 | Агрегация подзапросов |
| GET | `/api/templates/{id}` | `templates.read` | — | `TemplateDetailDto` 200 | Deep nested 4 уровня |
| POST | `/api/templates` | `templates.create` | `TemplateSaveDto` | `TemplateDetailDto` 201 | Транзакция: 5 INSERT-ов |
| PUT | `/api/templates/{id}` | `templates.update` | `TemplateSaveDto` | `TemplateDetailDto` 200 | DELETE-INSERT или merge |
| DELETE | `/api/templates/{id}` | `templates.delete` | — | 204 | Soft delete: `is_active = false` |

**Справочники** (уже реализованы в Phase 2, Generic Refs API):

| Method | Path | Для чего |
|--------|------|----------|
| GET | `/api/refs/cont_ref_contract_type` | Тип контракта |
| GET | `/api/refs/org_ref_specialization` | Специализация подэтапа |
| GET | `/api/refs/fin_ref_schedule_item_type` | Тип платежа |
| GET | `/api/refs/fin_ref_amount_mode` | Режим суммы |
| GET | `/api/refs/exec_ref_doc_type` | Тип документа |
| GET | `/api/refs/exec_ref_doc_purpose` | Назначение документа |
| GET | `/api/refs/exec_ref_authority` | Утверждающий орган |

**Permissions:** Включены в `archCRM_migration_0004.sql` (см. [раздел 5](#5-seed-данные)):
- `templates.read` — admin, manager, architect
- `templates.create` — admin, manager
- `templates.update` — admin, manager, architect
- `templates.delete` — admin, manager
