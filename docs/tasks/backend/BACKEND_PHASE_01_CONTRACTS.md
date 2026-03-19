# ArchiCRM Backend — Phase 1: Детальные контракты API — Модуль Организация (M8)

> **Дополнение к:** BACKEND_PHASE_01.md
> **Источник:** Анализ фронтенд-кода + реальная БД (`docs/specs/DB_Migration/archCRM_migration_0000.sql`)
> **Дата:** 2026-03-16 (обновлено)
> **Подход:** DB-first — все контракты привязаны к реальной схеме БД

---

## Оглавление

0. [Расхождения БД и маппинги (Phase 1)](#0-расхождения-бд-и-маппинги)
1. [Company — Карточка компании (M8.F03)](#1-company-endpoints)
2. [Departments — Дерево подразделений (M8.F04)](#2-departments-endpoints)
3. [Employees — Реестр сотрудников (M8.F01, M8.F02)](#3-employees-endpoints)
4. [Справочник: Employees для выбора (UserModal)](#4-employees-lookup)
5. [DB-схема — статус полей в миграции 0000](#5-db-схема-статус)

---

## 0. Расхождения БД и маппинги

### 0.1 Реальные таблицы (migration_0000) для Phase 1

| Таблица | Ключевые поля | Примечание |
|---------|--------------|------------|
| `org_company` | tenant_id, name, short_name, **legal_form_id** (FK→org_ref_legal_form), address, inn, okpo, phone, email, logo_path, is_active | НЕ строка `legalForm`, а FK! Нет `director_name` |
| `org_bank_account` | tenant_id, company_id, bank_name, **bank_account** (не `account_number`), bik, **currency_id** (FK→fin_ref_currency), is_primary, is_active | Валюта через FK, не enum |
| `org_department` | tenant_id, **company_id**, parent_id, name, **code**, head_employee_id, sort_order, is_active | Есть `code` и `company_id` |
| `org_employee` | tenant_id, **company_id**, department_id, **position_id** (FK→org_ref_employee_position), **user_account_id** (FK→auth_user_account), last_name, first_name, middle_name, phone, email, hire_date, **dismiss_date** (не `fire_date`), is_active, **idphoto** (FK→fs_file) | Связь с user через employee, не через user! |
| `org_employee_specialization` | tenant_id, employee_id, specialization_id, is_primary, **certificate_series**, **certificate_number**, **certificate_issued**, **certificate_expires** | Поля сертификата иначе названы |
| `org_ref_employee_position` | tenant_id, name, **code**, is_active | НЕ `org_ref_position`! Есть `code` |
| `org_ref_legal_form` | tenant_id, name, code, is_active | Новая таблица-справочник |
| `org_ref_specialization` | tenant_id, name, code, **description**, is_active | Есть `description` |

### 0.2 Ключевые расхождения фронтенд ↔ реальная БД

| Фронтенд (mock / тип) | Реальная БД | Действие |
|------------------------|-------------|----------|
| `ICompany.legalForm: string` | `org_company.legal_form_id → org_ref_legal_form` | API резолвит FK → возвращает имя |
| `ICompany.directorName` | ❌ Нет в `org_company` | Нужна миграция **или** убрать с фронта |
| `IBankAccount.accountNumber` | `org_bank_account.bank_account` | Маппинг в DTO |
| `IBankAccount.bic` | `org_bank_account.bik` | Маппинг |
| `IBankAccount.currency: "KGS"\|"USD"\|"EUR"` | `org_bank_account.currency_id → fin_ref_currency` | API резолвит FK → `currency.code` |
| `IDepartmentNode` — нет `code` | `org_department.code` | Генерировать на бэкенде при создании |
| `IEmployeeFull.fireDate` | `org_employee.dismiss_date` | Маппинг |
| `IEmployeeSpecialization.certNumber` | `org_employee_specialization.certificate_number` | Маппинг |
| `IEmployeeSpecialization.certDate` | `certificate_issued` | Маппинг |
| `IEmployeeSpecialization.certExpiry` | `certificate_expires` | Маппинг |
| `org_employee.user_account_id` | Обратная связь! Employee→User | SQL JOIN на `e.user_account_id` |

### 0.3 Необходимая миграция: `archCRM_migration_0001.sql` (Phase 1)

```sql
-- ============================================================================
-- ArchiCRM Migration 0001: Phase 0+1 additions
-- ============================================================================

BEGIN;

-- Phase 0: Refresh tokens для JWT auth
ALTER TABLE auth_user_account
    ADD COLUMN refresh_token VARCHAR(500),
    ADD COLUMN refresh_token_expires TIMESTAMPTZ;

CREATE INDEX idx_auth_user_account_refresh_token
    ON auth_user_account(refresh_token)
    WHERE refresh_token IS NOT NULL;

-- Phase 1: director_name для org_company (если решено добавить)
ALTER TABLE org_company
    ADD COLUMN director_name VARCHAR(255);

COMMIT;
```

> **⚠️ Требует подтверждения:** Нужно ли поле `director_name` в `org_company`? Оно используется на фронтенде в `CompanyCard.tsx`. Альтернатива — вычислять из сотрудника с должностью «Директор».

---

## 1. Company Endpoints

Карточка компании — единственная запись в рамках tenant. Фронтенд: `CompanyCard.tsx`.

### 1.1 GET `/api/company`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.read")]`

**Response 200 (`CompanyDetailDto`):**

```json
{
  "id": 1,
  "name": "ОсОО \"АрхиСтрой Бишкек\"",
  "shortName": "АрхиСтрой",
  "legalFormId": 1,
  "legalFormName": "ОсОО",
  "inn": "02312200510187",
  "okpo": "31295467",
  "address": "г. Бишкек, ул. Токтогула 125, оф. 301",
  "directorName": "Асанов Бакыт Маратович",
  "phone": "+996 312 90-12-34",
  "email": "info@archistroy.kg",
  "logoUrl": null,
  "bankAccounts": [
    {
      "id": 1,
      "bankName": "ОАО \"РСК Банк\"",
      "bankAccount": "1280001234567890",
      "bik": "128001",
      "currencyId": 1,
      "currencyCode": "KGS",
      "isPrimary": true,
      "isActive": true
    },
    {
      "id": 2,
      "bankName": "ОАО \"Оптима Банк\"",
      "bankAccount": "1280009876543210",
      "bik": "128009",
      "currencyId": 2,
      "currencyCode": "USD",
      "isPrimary": false,
      "isActive": true
    }
  ]
}
```

**SQL (Dapper):**
```sql
-- Company
SELECT c.*, lf.name AS legal_form_name
FROM org_company c
LEFT JOIN org_ref_legal_form lf ON lf.id = c.legal_form_id
WHERE c.tenant_id = @TenantId AND c.is_active = true
LIMIT 1;

-- Bank accounts
SELECT ba.*, cur.code AS currency_code
FROM org_bank_account ba
LEFT JOIN fin_ref_currency cur ON cur.id = ba.currency_id
WHERE ba.company_id = @CompanyId AND ba.tenant_id = @TenantId AND ba.is_active = true
ORDER BY ba.is_primary DESC, ba.id;
```

---

### 1.2 PUT `/api/company`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.update")]`

**Request body (`CompanyUpdateDto`):**

```json
{
  "name": "ОсОО \"АрхиСтрой Бишкек\"",
  "shortName": "АрхиСтрой",
  "legalFormId": 1,
  "inn": "02312200510187",
  "okpo": "31295467",
  "address": "г. Бишкек, ул. Токтогула 125, оф. 301",
  "directorName": "Асанов Бакыт Маратович",
  "phone": "+996 312 90-12-34",
  "email": "info@archistroy.kg",
  "bankAccounts": [
    {
      "id": 1,
      "bankName": "ОАО \"РСК Банк\"",
      "bankAccount": "1280001234567890",
      "bik": "128001",
      "currencyId": 1,
      "isPrimary": true
    },
    {
      "id": 0,
      "bankName": "ОАО \"Бакай Банк\"",
      "bankAccount": "1091001234567890",
      "bik": "109100",
      "currencyId": 1,
      "isPrimary": false
    }
  ]
}
```

**Валидация:**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `name` | Обязательное, макс 255 | Название компании обязательно |
| `legalFormId` | Существует в `org_ref_legal_form` | Правовая форма не найдена |
| `inn` | Ровно 14 цифр | ИНН должен содержать 14 цифр |
| `email` | Формат email | Некорректный формат email |
| `bankAccounts[].bankName` | Обязательное | Название банка обязательно |
| `bankAccounts[].bankAccount` | Обязательное, макс 500 | Номер счёта обязателен |
| `bankAccounts[].currencyId` | Существует в `fin_ref_currency` | Валюта не найдена |
| `bankAccounts` | Ровно один `isPrimary: true` | Должен быть один основной счёт |

**Логика банковских счетов:**
- `id > 0` → UPDATE существующий счёт
- `id == 0` или отсутствует → INSERT новый счёт (с `tenant_id`, `company_id`)
- Счёт, который есть в БД но отсутствует в массиве → `UPDATE SET is_active = false` (soft delete)

**Response 200:** обновлённый `CompanyDetailDto`

---

### 1.3 POST `/api/company/logo`

**Content-Type:** `multipart/form-data`

| Поле | Тип | Ограничения |
|------|-----|-------------|
| `file` | binary | image/jpeg, image/png, image/svg+xml. Макс 2 МБ |

**Действие:** Сохранить файл → обновить `org_company.logo_path`

**Response 200:**

```json
{
  "logoUrl": "/uploads/company/logo-abc123.png"
}
```

---

## 2. Departments Endpoints

Дерево подразделений. Фронтенд: `DepartmentTree.tsx`.

### 2.1 GET `/api/departments/tree`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.read")]`

**Response 200 (`DepartmentNode[]` — вложенное дерево):**

```json
[
  {
    "id": 1,
    "name": "Руководство",
    "code": "MGT",
    "parentId": null,
    "headEmployeeId": 1,
    "headEmployeeName": "Асанов Б.М.",
    "employeeCount": 3,
    "children": [
      {
        "id": 2,
        "name": "Проектный отдел",
        "code": "PRJ",
        "parentId": 1,
        "headEmployeeId": 2,
        "headEmployeeName": "Иванов А.С.",
        "employeeCount": 8,
        "children": []
      }
    ]
  }
]
```

**SQL (Dapper) — адаптирован к реальной БД:**
```sql
SELECT d.id, d.name, d.code, d.parent_id, d.head_employee_id, d.sort_order,
       CONCAT(LEFT(e.last_name, 1), '. ', LEFT(e.first_name, 1), '.') AS head_employee_name,
       (SELECT COUNT(*) FROM org_employee emp
        WHERE emp.department_id = d.id AND emp.is_active = true AND emp.tenant_id = @TenantId
       ) AS employee_count
FROM org_department d
LEFT JOIN org_employee e ON e.id = d.head_employee_id AND e.tenant_id = @TenantId
WHERE d.tenant_id = @TenantId AND d.is_active = true
ORDER BY d.sort_order, d.name
```

> Дерево собирается в сервисном слое рекурсивно по `parent_id`.

---

### 2.2 GET `/api/departments`

**Атрибуты:** `[Authorize]`

Плоский список (для Select/Autocomplete).

**Response 200:**

```json
[
  { "id": 1, "name": "Руководство", "code": "MGT" },
  { "id": 2, "name": "Проектный отдел", "code": "PRJ" }
]
```

---

### 2.3 POST `/api/departments`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.create")]`

**Request body (`DepartmentCreateDto`):**

```json
{
  "name": "Группа ландшафта",
  "parentId": 2,
  "code": "LAND"
}
```

> **Примечание:** `code` обязателен в БД (`NOT NULL`). Если фронтенд не отправляет — генерировать автоматически из транслитерации `name` или из сокращения.

**Поля для INSERT (помимо request body):**
- `tenant_id` — из текущего пользователя
- `company_id` — из parent department или из org_company текущего tenant
- `sort_order` — `MAX(sort_order) + 1` для siblings
- `is_active` — `true`
- `created_at`, `created_by`, `updated_at`, `updated_by`

**Валидация:**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `name` | Обязательное, макс 255 | Название подразделения обязательно |
| `name` | Уникальное среди siblings (tenant_id + parent_id) | Подразделение с таким названием уже существует |
| `parentId` | Если указан — существует в org_department | Родительское подразделение не найдено |
| `code` | Уникальный в tenant | Код подразделения уже используется |

**Response 201 (`DepartmentDto`):**

```json
{
  "id": 7,
  "name": "Группа ландшафта",
  "code": "LAND",
  "parentId": 2
}
```

---

### 2.4 PUT `/api/departments/{id}`

**Request body:**

```json
{
  "name": "Группа ландшафтного дизайна",
  "code": "LAND"
}
```

**Response 200:** обновлённый `DepartmentDto`

---

### 2.5 DELETE `/api/departments/{id}`

**Бизнес-правила:**
- Только **листовой** узел → `409: "Невозможно удалить подразделение с дочерними подразделениями"`
- Есть сотрудники → `409: "Невозможно удалить подразделение с сотрудниками"`
- Действие: `UPDATE org_department SET is_active = false` (soft delete)

**Response:** `204 No Content`

---

## 3. Employees Endpoints

### 3.1 GET `/api/employees`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.read")]`

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `filter.search` | string | Поиск по ФИО, должности, email, телефону (ILIKE) |
| `filter.departmentId` | int | Фильтр по подразделению |
| `filter.isActive` | bool | Фильтр по статусу |
| `page` | int | Страница (default: 1) |
| `pageSize` | int | Размер (default: 20) |
| `sort` | string | Сортировка |

**Response 200 (`PagedResponse<EmployeeListDto>`):**

```json
{
  "items": [
    {
      "id": 1,
      "firstName": "Бакыт",
      "lastName": "Асанов",
      "middleName": "Маратович",
      "position": "Генеральный директор",
      "positionId": 7,
      "email": "b.asanov@archistroy.kg",
      "phone": "+996 555 10-10-10",
      "departmentId": 1,
      "departmentName": "Руководство",
      "avatarUrl": null,
      "hireDate": "2018-03-15",
      "dismissDate": null,
      "isActive": true,
      "specializations": [
        {
          "id": 1,
          "name": "Архитектурное проектирование",
          "code": "АР",
          "certificateNumber": "АП-2023-0451",
          "certificateIssued": "2023-01-15",
          "certificateExpires": "2028-01-15"
        }
      ]
    }
  ],
  "total": 8,
  "page": 1
}
```

**SQL (Dapper) — адаптирован к реальной БД:**

```sql
SELECT e.id, e.first_name, e.last_name, e.middle_name,
       p.name AS position, e.position_id,
       e.email, e.phone,
       e.department_id, d.name AS department_name,
       e.hire_date, e.dismiss_date, e.is_active
FROM org_employee e
LEFT JOIN org_department d ON d.id = e.department_id AND d.tenant_id = @TenantId
LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
WHERE e.tenant_id = @TenantId
  AND (@Search IS NULL OR
       CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) ILIKE @Search
       OR p.name ILIKE @Search
       OR e.email ILIKE @Search
       OR e.phone LIKE @Search)
  AND (@DepartmentId IS NULL OR e.department_id = @DepartmentId)
  AND (@IsActive IS NULL OR e.is_active = @IsActive)
ORDER BY e.last_name, e.first_name
LIMIT @PageSize OFFSET (@Page - 1) * @PageSize;

-- Специализации (вторым запросом)
SELECT es.id, es.employee_id, s.name, s.code,
       es.certificate_number, es.certificate_issued, es.certificate_expires
FROM org_employee_specialization es
JOIN org_ref_specialization s ON s.id = es.specialization_id
WHERE es.employee_id = ANY(@EmployeeIds) AND es.tenant_id = @TenantId;
```

> **Маппинг в DTO:** `dismiss_date` → `dismissDate`, `certificate_number` → `certificateNumber` и т.д.
> **Фронтенд** ожидает `fireDate` — маппить `dismiss_date` → `fireDate` в DTO на бэкенде, **или** обновить фронтенд на `dismissDate`.

---

### 3.2 GET `/api/employees/{id}`

**Response 200 (`EmployeeDetailDto`):** Аналогично list item, но одна запись.

---

### 3.3 POST `/api/employees`

**Атрибуты:** `[Authorize]`, `[RequirePermission("employees.create")]`

**Request body (`EmployeeCreateDto`):**

```json
{
  "firstName": "Айгуль",
  "lastName": "Токтобаева",
  "middleName": null,
  "positionId": 4,
  "email": "a.toktobaeva@archistroy.kg",
  "phone": "+996 555 70-70-70",
  "departmentId": 5,
  "hireDate": "2022-02-14",
  "isActive": true,
  "specializations": [
    {
      "specializationId": 1,
      "isPrimary": true,
      "certificateNumber": "АП-2024-0100",
      "certificateIssued": "2024-01-01",
      "certificateExpires": "2029-01-01"
    }
  ]
}
```

**Поля для INSERT (автоматически):**
- `tenant_id` — из текущего пользователя
- `company_id` — из org_company текущего tenant
- `created_at`, `created_by`, `updated_at`, `updated_by`

**Валидация:**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `firstName` | Обязательное, макс 255 | Имя обязательно |
| `lastName` | Обязательное, макс 255 | Фамилия обязательна |
| `email` | Формат email (если указан) | Некорректный формат email |
| `departmentId` | Если указан — существует в `org_department` (tenant) | Подразделение не найдено |
| `positionId` | Обязательное, существует в `org_ref_employee_position` | Должность не найдена |
| `specializations[].specializationId` | Существует в `org_ref_specialization` | Специализация не найдена |

**Побочные эффекты:**
1. INSERT `org_employee`
2. INSERT `org_employee_specialization` для каждой специализации
3. Audit log: `action=create`, `entity_table=org_employee`

**Response 201:** `EmployeeDetailDto`

---

### 3.4 PUT `/api/employees/{id}`

**Request body (`EmployeeUpdateDto`):** аналогично POST, плюс:
- `dismissDate` — дата увольнения (nullable)
- Специализации с `id > 0` → UPDATE, без `id` → INSERT, отсутствующие → DELETE

**Response 200:** обновлённый `EmployeeDetailDto`

---

### 3.5 DELETE `/api/employees/{id}`

**Действие:** soft delete →
```sql
UPDATE org_employee SET is_active = false, dismiss_date = CURRENT_DATE WHERE id = @Id AND tenant_id = @TenantId
```

**Бизнес-правила:**
- Если `org_employee.user_account_id IS NOT NULL` → обнулить `user_account_id` и деактивировать
- Если `org_department.head_employee_id = @Id` → обнулить `head_employee_id`

**Response:** `204 No Content`

---

## 4. Employees Lookup

### 4.1 GET `/api/employees/lookup`

**Атрибуты:** `[Authorize]`

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `search` | string | Поиск по ФИО |
| `onlyUnlinked` | bool | Только без привязки к пользователю (default: false) |

**Response 200:**

```json
[
  {
    "id": 1,
    "label": "Асанов Бакыт Маратович",
    "position": "Генеральный директор",
    "departmentName": "Руководство",
    "email": "b.asanov@archistroy.kg"
  }
]
```

**SQL — адаптирован к реальной БД:**
```sql
SELECT e.id,
       CONCAT(e.last_name, ' ', e.first_name, COALESCE(' ' || e.middle_name, '')) AS label,
       p.name AS position,
       d.name AS department_name,
       e.email
FROM org_employee e
LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
LEFT JOIN org_department d ON d.id = e.department_id AND d.tenant_id = @TenantId
WHERE e.is_active = true AND e.tenant_id = @TenantId
  AND (@Search IS NULL OR CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) ILIKE @Search)
  AND (@OnlyUnlinked = false OR e.user_account_id IS NULL)
ORDER BY e.last_name, e.first_name
LIMIT 50
```

> **⚠️ Ключевой маппинг:** `onlyUnlinked` → `e.user_account_id IS NULL` (а не поиск в `auth_user_account.employee_id`, которого нет!)

---

## 5. DB-схема — статус полей в миграции 0000

### 5.1 Все поля уже есть ✅

| Таблица | Поле | Статус |
|---------|------|--------|
| `org_company.okpo` | VARCHAR(100) | ✅ Есть |
| `org_company.logo_path` | VARCHAR(1000) | ✅ Есть |
| `org_employee.dismiss_date` | DATE | ✅ Есть |
| `org_employee.idphoto` | FK→fs_file | ✅ Есть |
| `org_department.code` | VARCHAR(100) NOT NULL | ✅ Есть |
| `org_department.company_id` | FK→org_company | ✅ Есть |
| `org_ref_employee_position.code` | VARCHAR(100) | ✅ Есть |

### 5.2 Нужна миграция 🔧

| Поле | Статус | Миграция |
|------|--------|----------|
| `org_company.director_name` | ❌ Нет | `ALTER TABLE org_company ADD COLUMN director_name VARCHAR(255)` |
| `auth_user_account.refresh_token` | ❌ Нет | `ALTER TABLE ... ADD COLUMN refresh_token VARCHAR(500)` |
| `auth_user_account.refresh_token_expires` | ❌ Нет | `ALTER TABLE ... ADD COLUMN refresh_token_expires TIMESTAMPTZ` |

---

## Сводная таблица endpoint-ов Phase 1

| Method | Path | Permissions | Request | Response |
|--------|------|------------|---------|----------|
| GET | `/api/company` | employees.read | — | `CompanyDetailDto` 200 |
| PUT | `/api/company` | employees.update | `CompanyUpdateDto` | `CompanyDetailDto` 200 |
| POST | `/api/company/logo` | employees.update | multipart file | `{ logoUrl }` 200 |
| GET | `/api/departments/tree` | employees.read | — | `DepartmentNode[]` 200 |
| GET | `/api/departments` | Authorize | — | `DepartmentFlat[]` 200 |
| POST | `/api/departments` | employees.create | `DepartmentCreateDto` | `DepartmentDto` 201 |
| PUT | `/api/departments/{id}` | employees.update | `DepartmentUpdateDto` | `DepartmentDto` 200 |
| DELETE | `/api/departments/{id}` | employees.delete | — | 204 |
| GET | `/api/employees` | employees.read | query params | `PagedResponse<EmployeeListDto>` 200 |
| GET | `/api/employees/{id}` | employees.read | — | `EmployeeDetailDto` 200 |
| POST | `/api/employees` | employees.create | `EmployeeCreateDto` | `EmployeeDetailDto` 201 |
| PUT | `/api/employees/{id}` | employees.update | `EmployeeUpdateDto` | `EmployeeDetailDto` 200 |
| DELETE | `/api/employees/{id}` | employees.delete | — | 204 |
| GET | `/api/employees/lookup` | Authorize | `?search=&onlyUnlinked=` | `EmployeeLookup[]` 200 |
