# ArchiCRM Backend — Phase 2: Детальные контракты API — Справочные таблицы

> **Дополнение к:** BACKEND_PHASE_02.md
> **Источник:** Анализ фронтенд-кода + реальная БД (`docs/specs/DB_Migration/archCRM_migration_0000.sql`)
> **Дата:** 2026-03-16 (обновлено)
> **Подход:** DB-first — все контракты привязаны к реальной схеме БД

---

## ⚠️ DB-first: Реальные имена таблиц (из migration_0000)

Справочные таблицы в реальной БД отличаются от исходных спеков:

| В спеках (BACKEND_PHASE_02.md) | В реальной БД (migration_0000) |
|-------------------------------|-------------------------------|
| `org_ref_position` | **`org_ref_employee_position`** |
| Все ref-таблицы имеют `sort_order` | Не все — проверять по SQL |
| Общая схема: `id, name, sort_order, is_active` | Реальная: **`id, tenant_id, name, code, is_active, created_at, created_by, updated_at, updated_by`** |

Все справочные таблицы имеют:
- `tenant_id INTEGER NOT NULL` (мультитенант)
- `code VARCHAR(100) NOT NULL` (машинный код)
- `is_active BOOLEAN NOT NULL`
- `created_at`, `created_by`, `updated_at`, `updated_by`

---

## Оглавление

1. [Generic References API](#1-generic-references-api)
2. [Positions — Справочник должностей (org_ref_employee_position)](#2-positions-endpoint)
3. [Specializations — Справочник специализаций (org_ref_specialization)](#3-specializations-endpoint)
4. [Все справочные таблицы — полный перечень из migration_0000](#4-полный-перечень-справочных-таблиц)
5. [Фронтенд-интеграция — кто какие справочники использует](#5-фронтенд-интеграция)

---

## 1. Generic References API

### 1.1 GET `/api/refs/{tableName}`

**Атрибуты:** `[Authorize]`

**Path-параметр:** `tableName` — имя справочной таблицы из whitelist.

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `includeInactive` | bool | Включать неактивные записи (default: false) |

**Whitelist (разрешённые tableName — из migration_0000):**

```
org_ref_employee_position, org_ref_specialization, org_ref_legal_form,
obj_ref_object_type, obj_ref_object_status,
cpty_ref_customer_type,
cont_ref_contract_type, cont_ref_contract_status, cont_ref_act_status, cont_ref_court,
fin_ref_currency, fin_ref_amount_mode, fin_ref_invoice_status,
fin_ref_payment_method, fin_ref_schedule_item_status, fin_ref_schedule_item_type,
task_ref_task_priority, task_ref_task_status, task_ref_meeting_type,
ntf_ref_channel, ntf_ref_event, ntf_ref_priority, ntf_ref_status,
exec_ref_authority, exec_ref_doc_purpose, exec_ref_doc_status, exec_ref_doc_type, exec_ref_stage_status,
fs_ref_file_category
```

> Если `tableName` не в whitelist → `400 { code: "INVALID_TABLE", message: "Недопустимое имя справочника" }`

**Response 200 (стандартный формат):**

```json
[
  { "id": 1, "name": "Архитектурное проектирование", "sortOrder": 0, "isActive": true },
  { "id": 2, "name": "Градостроительство", "sortOrder": 1, "isActive": true }
]
```

Для таблиц с дополнительными полями:

```json
// obj_ref_object_type (+ code)
[
  { "id": 1, "name": "Жилой дом", "code": "residential", "sortOrder": 0, "isActive": true }
]

// obj_ref_object_status (+ color)
[
  { "id": 1, "name": "Новый", "color": "#4f8cff", "sortOrder": 0, "isActive": true }
]

// sys_ref_currency (+ code, symbol)
[
  { "id": 1, "code": "KGS", "name": "Кыргызский сом", "symbol": "С", "isActive": true }
]
```

---

### 1.2 POST `/api/refs/{tableName}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.update")]`

**Request body:**

```json
{
  "name": "Новая должность",
  "sortOrder": 10
}
```

Для таблиц с дополнительными полями:

```json
// obj_ref_object_type
{
  "name": "Промышленный объект",
  "code": "industrial",
  "sortOrder": 5
}
```

**Валидация:**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `name` | Обязательное, макс 100 | Название обязательно |
| `name` | Уникальное в пределах таблицы | Запись с таким названием уже существует |
| `code` | Уникальный (если есть) | Запись с таким кодом уже существует |

**Response 201:**

```json
{
  "id": 17,
  "name": "Новая должность",
  "sortOrder": 10,
  "isActive": true
}
```

---

### 1.3 PUT `/api/refs/{tableName}/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.update")]`

**Request body:**

```json
{
  "name": "Обновлённое название",
  "sortOrder": 5
}
```

**Response 200:** обновлённая запись.

---

### 1.4 DELETE `/api/refs/{tableName}/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.update")]`

**Действие:** soft delete → `UPDATE {tableName} SET is_active = false WHERE id = @Id`

**Бизнес-правила:**
- Если запись используется (FK-ссылки из основных таблиц) → деактивировать, а не ошибку (soft delete)
- Системные записи (`is_system = true`, если есть) → `409: "Невозможно удалить системную запись"`

**Response:** `204 No Content`

---

## 2. Positions Endpoint

Справочник должностей используется в `EmployeeModal.tsx` как **freeSolo Autocomplete** с возможностью создания новых должностей прямо из формы.

> **⚠️ DB-first:** Реальная таблица — `org_ref_employee_position` (не `org_ref_position`!). Имеет `tenant_id`, `code`, `is_active`.

### 2.1 GET `/api/positions`

**Алтернативный путь:** `GET /api/refs/org_ref_employee_position`

**Атрибуты:** `[Authorize]`

**Response 200:**

```json
[
  { "id": 1, "name": "Генеральный директор", "code": "DIR" },
  { "id": 2, "name": "Главный архитектор", "code": "CHIEF_ARCH" },
  { "id": 3, "name": "Ведущий архитектор", "code": "LEAD_ARCH" },
  { "id": 4, "name": "Архитектор", "code": "ARCH" },
  { "id": 5, "name": "Инженер-конструктор", "code": "ENG_STRUCT" },
  { "id": 6, "name": "Менеджер проектов", "code": "PM" },
  { "id": 7, "name": "Бухгалтер", "code": "ACC" },
  { "id": 8, "name": "Офис-менеджер", "code": "OFFICE" }
]
```

**SQL:**
```sql
SELECT id, name, code
FROM org_ref_employee_position
WHERE tenant_id = @TenantId AND is_active = true
ORDER BY name
```

### 2.2 POST `/api/positions`

**Алтернативный путь:** `POST /api/refs/org_ref_employee_position`

**Request body:**

```json
{
  "name": "Инженер-геодезист",
  "code": "ENG_GEO"
}
```

> **Примечание:** `code` обязателен в БД (`NOT NULL`). Если фронтенд не отправляет — генерировать автоматически из транслитерации/сокращения `name`.

**Поля для INSERT (автоматически):** `tenant_id`, `is_active = true`, `created_at`, `created_by`, `updated_at`, `updated_by`

**Response 201:**

```json
{
  "id": 17,
  "name": "Инженер-геодезист",
  "code": "ENG_GEO",
  "isActive": true
}
```

---

## 3. Specializations Endpoint

> **DB-first:** Таблица `org_ref_specialization` имеет `tenant_id`, `code`, `description`, `is_active`.

### 3.1 GET `/api/specializations`

**Алтернативный путь:** `GET /api/refs/org_ref_specialization`

**Атрибуты:** `[Authorize]`

**Response 200:**

```json
[
  { "id": 1, "name": "Архитектурное проектирование", "code": "АР", "description": "Архитектурные решения" },
  { "id": 2, "name": "Градостроительство", "code": "ГС", "description": "Генеральный план" },
  { "id": 3, "name": "Проектирование конструкций", "code": "КР", "description": "Конструктивные решения" },
  { "id": 4, "name": "Инженерные сети", "code": "ИС", "description": "ОВ, ВК, ЭС" },
  { "id": 5, "name": "Ландшафтный дизайн", "code": "ЛД", "description": "Ландшафтное проектирование" }
]
```

**SQL:**
```sql
SELECT id, name, code, description
FROM org_ref_specialization
WHERE tenant_id = @TenantId AND is_active = true
ORDER BY name
```

> **Фронтенд:** `EmployeeModal.tsx` — вкладка «Специализации» → Select с выбором из этого списка.

---

## 4. Полный перечень справочных таблиц (из migration_0000)

> Все таблицы имеют: `id SERIAL PK`, `tenant_id INT NOT NULL`, `name VARCHAR(255)`, `code VARCHAR(100)`, `is_active BOOL`, `created_at`, `created_by`, `updated_at`, `updated_by`

### 4.1 Организация (M8)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `org_ref_employee_position` | — | Директор, Главный архитектор, Архитектор, Инженер-конструктор, ... |
| `org_ref_specialization` | `description TEXT` | АР, ГС, КР, ИС, ЛД |
| `org_ref_legal_form` | — | ОсОО, ОАО, ИП, ЗАО |

### 4.2 Объекты (M1)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `obj_ref_object_type` | — | Жилой комплекс, Частный дом, Коммерческое здание, Общественное здание, Промышленное, Реконструкция |
| `obj_ref_object_status` | `color VARCHAR(7)` | Новый, В работе, На паузе, Завершён |

### 4.3 Контрагенты (M2)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `cpty_ref_customer_type` | — | Заказчик, Подрядчик, Поставщик, Субподрядчик |

### 4.4 Контракты (M3)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `cont_ref_contract_type` | — | Генподряд, Субподряд, Проектирование, Авторский надзор |
| `cont_ref_contract_status` | `color VARCHAR(7)` | Черновик, Активный, Завершён, Расторгнут |
| `cont_ref_act_status` | `color VARCHAR(7)` | Черновик, Подписан, Отклонён |
| `cont_ref_court` | — | Бишкекский межрайонный суд, ... |

### 4.5 Финансы (M6)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `fin_ref_currency` | `symbol VARCHAR(5)` | KGS (С), USD ($), EUR (€) |
| `fin_ref_amount_mode` | — | Фиксированный, Процент от суммы |
| `fin_ref_invoice_status` | `color VARCHAR(7)` | Черновик, Выставлен, Оплачен, Просрочен |
| `fin_ref_payment_method` | — | Безналичный, Наличный |
| `fin_ref_schedule_item_status` | `color VARCHAR(7)` | Запланирован, Оплачен, Просрочен |
| `fin_ref_schedule_item_type` | — | Аванс, Промежуточный, Окончательный |

### 4.6 Задачи (M7)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `task_ref_task_priority` | `color VARCHAR(7)` | Низкий, Средний, Высокий, Критический |
| `task_ref_task_status` | `color VARCHAR(7)` | Новая, В работе, На проверке, Выполнена, Отменена |
| `task_ref_meeting_type` | — | Внутреннее, С заказчиком, С подрядчиком |

### 4.7 Исполнение (M5)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `exec_ref_authority` | `full_name`, `region`, ... | Госархстройинспекция, ... |
| `exec_ref_doc_purpose` | — | Основной, Дополнительный |
| `exec_ref_doc_status` | `color VARCHAR(7)` | Черновик, На проверке, Утверждён |
| `exec_ref_doc_type` | — | Акт, Протокол, Справка |
| `exec_ref_stage_status` | `color VARCHAR(7)` | Не начат, В работе, Завершён |

### 4.8 Уведомления (M9)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `ntf_ref_channel` | — | Email, SMS, Push, In-app |
| `ntf_ref_event` | — | Задача назначена, Срок оплаты, ... |
| `ntf_ref_priority` | — | Низкий, Средний, Высокий |
| `ntf_ref_status` | — | Новое, Прочитано, Архив |

### 4.9 Файлы (M5/общее)

| Таблица (реальная) | Доп. поля | Seed-данные |
|-------------------|-----------|-------------|
| `fs_ref_file_category` | — | Документ, Фото, Чертёж, Отчёт |

---

## 5. Фронтенд-интеграция

### 5.1 Какие компоненты используют какие справочники

| Фронтенд-компонент | Справочник | Тип контрола | Inline-создание? |
|---------------------|-----------|-------------|-----------------|
| `EmployeeModal.tsx` — «Подразделение» | `org_department` (flat) | Autocomplete (creatable) | Да — диалог подтверждения |
| `EmployeeModal.tsx` — «Должность» | `org_ref_position` | Autocomplete (freeSolo, creatable) | Да — диалог подтверждения |
| `EmployeeModal.tsx` — «Специализация» | `org_ref_specialization` | Select | Нет |
| `EmployeeList.tsx` — фильтр «Подразделение» | `org_department` (flat) | Select | Нет |
| `UserModal.tsx` — «Роли» | `auth_role` (из `/api/roles`) | Checkbox group | Нет |
| `UserModal.tsx` — «Сотрудник» | `org_employee` (из `/api/employees/lookup`) | Autocomplete | Да — вложенный EmployeeModal |
| `CompanyCard.tsx` — «Валюта» | `sys_ref_currency` или hardcoded | Radio group | Нет |

### 5.2 Паттерн загрузки справочников

При подключении бэкенда фронтенд должен:

1. **При монтировании формы** — загрузить нужные справочники через `useEffect` + `axiosInstance.get("/api/refs/{tableName}")`
2. **При inline-создании** — `POST /api/refs/{tableName}` → добавить в локальный стейт → показать зелёную нотификацию
3. **Кеширование** — справочники меняются редко, можно кешировать на уровне сессии (MobX store или React Query/SWR)

### 5.3 Маппинг mock → API → реальная БД

| Mock-константа (фронтенд) | API endpoint | DB-таблица |
|---------------------------|-------------|------------|
| `MOCK_DEPARTMENTS_FLAT` | `GET /api/departments` | `org_department` |
| `MOCK_POSITIONS_REF` | `GET /api/positions` | **`org_ref_employee_position`** |
| `MOCK_SPECIALIZATIONS_REF` | `GET /api/specializations` | `org_ref_specialization` |
| `MOCK_EMPLOYEES` | `GET /api/employees` | `org_employee` |
| `MOCK_COMPANY` | `GET /api/company` | `org_company` + `org_ref_legal_form` |
| `MOCK_BANK_ACCOUNTS` | Вложены в `GET /api/company` → `bankAccounts[]` | `org_bank_account` + `fin_ref_currency` |
| `MOCK_USERS_LOGINS` | `GET /api/users/check-login?login=...` | `auth_user_account` (UNIQUE tenant_id+login) |

---

## Сводная таблица endpoint-ов Phase 2

| Method | Path | Permissions | Request | Response |
|--------|------|------------|---------|----------|
| GET | `/api/refs/{tableName}` | Authorize | `?includeInactive=` | `RefItem[]` 200 |
| POST | `/api/refs/{tableName}` | users.update | `RefCreateDto` | `RefItem` 201 |
| PUT | `/api/refs/{tableName}/{id}` | users.update | `RefUpdateDto` | `RefItem` 200 |
| DELETE | `/api/refs/{tableName}/{id}` | users.update | — | 204 |
| GET | `/api/positions` | Authorize | — | `Position[]` 200 | `org_ref_employee_position` |
| POST | `/api/positions` | users.update | `{ name, code }` | `Position` 201 | `org_ref_employee_position` |
| GET | `/api/specializations` | Authorize | — | `Specialization[]` 200 | `org_ref_specialization` |
| GET | `/api/legal-forms` | Authorize | — | `LegalForm[]` 200 | `org_ref_legal_form` |
| GET | `/api/currencies` | Authorize | — | `Currency[]` 200 | `fin_ref_currency` |
