# ArchiCRM Backend — Phase 04: Детальные контракты API — Контрагенты (M2)

> **Дополнение к:** BACKEND_PHASE_04.md
> **Сгенерировано:** 2026-03-19 на основе FRONTEND_PHASE_04.md + UX_M02 + реальной БД
> **Подход:** DB-first — все контракты привязаны к реальной схеме БД
> **DB Reference:** docs/specs/DB_SCHEMA_REFERENCE.md
> **Forms:** M2.F01 (реестр), M2.F02 (карточка организации), M2.F03 (карточка физлица)

---

## 0. Расхождения БД и маппинги

### 0.1 Реальные таблицы Phase 04

| Таблица | Ключевые поля | Soft Delete | Примечание |
|---------|--------------|-------------|------------|
| `cpty_organization` | name, short_name, legal_form_id, address, inn, okpo, director_name, phone, email, is_active | `is_deleted = true` | is_active — UI toggle; is_deleted — soft delete |
| `cpty_person` | last_name, first_name, middle_name, patronymic_variant, birth_date, passport_id, passport_issued_by, passport_issued_date, inn, phone, email, address | `is_deleted = true` | **НЕТ is_active!** |
| `cpty_org_bank_account` | organization_id, bank_name, bank_account, bik, currency_id, is_primary, is_active | нет is_deleted | Деактивация через is_active=false |
| `cpty_ref_customer_type` | name, code, is_active | — | Справочник (seed 0005) |

### 0.2 Расхождения фронтенд ↔ реальная БД

| Фронтенд (тип/поле) | Реальная БД | Действие |
|----------------------|-------------|----------|
| `legalFormName: string` (в ListDto) | Нет колонки — JOIN с `org_ref_legal_form.name` | JOIN при SELECT |
| `legalFormId: number` | `cpty_organization.legal_form_id INTEGER` FK | FK int, не строка |
| `currencyId: number` | `cpty_org_bank_account.currency_id INTEGER` FK | FK int, не строка |
| `currencyName, currencyCode` (в BankAccountDto) | Нет колонок — JOIN с `fin_ref_currency` | JOIN при SELECT |
| `objectCount: number` | Нет колонки — subquery COUNT из `obj_object` | Subquery (0 если таблица пуста) |
| `shortName` (camelCase) | `short_name` (snake_case) | Dapper: `AS ShortName` |
| `directorName` | `director_name` | Dapper: `AS DirectorName` |
| `birthDate` (string) | `birth_date DATE` | ISO 8601: "YYYY-MM-DD" |
| `passportIssuedDate` (string) | `passport_issued_date DATE` | ISO 8601: "YYYY-MM-DD" |
| `patronymicVariant?` | `patronymic_variant VARCHAR(255) nullable` | nullable |
| `middleName: ""` | `middle_name VARCHAR(255) NOT NULL` | Отправлять `""`, НЕ null |
| `isActive` отсутствует в ICptyPersonDetailDto | `cpty_person` не имеет is_active | Корректно — у физлиц нет is_active |

### 0.3 Необходимые миграции

**Не требуется.** Все таблицы Phase 04 присутствуют в `archCRM_migration_0000.sql`.
Тестовые данные добавлены в `archCRM_migration_0005_seed.sql`.

### 0.4 Маппинги БД → API (snake_case → camelCase)

| DB column | API field | Примечание |
|-----------|-----------|------------|
| `short_name` | `shortName` | Dapper: `AS ShortName` |
| `legal_form_id` | `legalFormId` | int FK |
| `lf.name` (JOIN) | `legalFormName` | LEFT JOIN org_ref_legal_form |
| `director_name` | `directorName` | — |
| `is_active` | `isActive` | — |
| `is_deleted` | — | Не возвращать в API |
| `last_name` | `lastName` | — |
| `first_name` | `firstName` | — |
| `middle_name` | `middleName` | NOT NULL, "" если нет |
| `patronymic_variant` | `patronymicVariant` | nullable |
| `birth_date` | `birthDate` | ISO 8601 string |
| `passport_id` | `passportId` | — |
| `passport_issued_by` | `passportIssuedBy` | — |
| `passport_issued_date` | `passportIssuedDate` | ISO 8601 string |
| `bank_account` | `bankAccount` | — |
| `currency_id` | `currencyId` | int FK |
| `c.name` (JOIN) | `currencyName` | LEFT JOIN fin_ref_currency |
| `c.code` (JOIN) | `currencyCode` | LEFT JOIN fin_ref_currency |
| `is_primary` | `isPrimary` | — |
| `organization_id` | `organizationId` | FK |

---

## 1. Стандартный формат ошибок

```json
{
  "code": "VALIDATION_ERROR",
  "message": "Ошибка валидации",
  "errors": {
    "name": ["Обязательное поле"],
    "legalFormId": ["Организационно-правовая форма не найдена"],
    "inn": ["Контрагент с таким ИНН уже существует"]
  },
  "traceId": "00-abc123-def456-01"
}
```

| HTTP код | code | Когда |
|----------|------|-------|
| 400 | `VALIDATION_ERROR` | FluentValidation ошибки |
| 401 | `UNAUTHORIZED` | Нет/просрочен токен |
| 403 | `FORBIDDEN` | Недостаточно прав |
| 404 | `NOT_FOUND` | Контрагент не найден |
| 409 | `CONFLICT` | Дублирующий ИНН в рамках tenant |
| 422 | `BUSINESS_ERROR` | Невалидный LegalFormId / CurrencyId |
| 500 | `INTERNAL_ERROR` | Необработанная ошибка |

---

## 2. Organisations — /api/counterparties/orgs

### 2.1 GET /api/counterparties/orgs — Список организаций

**Permission:** `[RequirePermission("counterparties.read")]`

**Query Parameters:**

| Параметр | Тип | Default | Описание |
|----------|-----|---------|----------|
| `page` | int | 1 | Номер страницы |
| `pageSize` | int | 20 | Размер страницы (max 100) |
| `sort` | string | `name` | Поле сортировки |
| `order` | string | `asc` | `asc` / `desc` |
| `filter.search` | string | null | ILIKE по name, short_name, inn |
| `filter.isActive` | bool | null | Фильтр по статусу |

**Response 200:**

```json
{
  "items": [
    {
      "id": 1,
      "name": "Алтын Строй",
      "shortName": "Алтын Строй",
      "legalFormName": "ОсОО",
      "inn": "01234567890123",
      "directorName": "Асанов Мирбек Жолдошович",
      "phone": "+996 312 60-10-20",
      "email": "info@altyn-stroy.kg",
      "isActive": true,
      "objectCount": 0
    }
  ],
  "total": 7,
  "page": 1
}
```

**SQL (Dapper):**

```sql
SELECT
    o.id,
    o.name,
    o.short_name       AS ShortName,
    lf.name            AS LegalFormName,
    o.inn,
    o.director_name    AS DirectorName,
    o.phone,
    o.email,
    o.is_active        AS IsActive,
    COALESCE((
        SELECT COUNT(*)
        FROM obj_object obj
        WHERE obj.customer_org_id = o.id
          AND obj.is_deleted = false
    ), 0)              AS ObjectCount
FROM cpty_organization o
LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
WHERE o.tenant_id = @TenantId
  AND o.is_deleted = false
  AND (@Search IS NULL OR
       o.name ILIKE '%' || @Search || '%' OR
       o.short_name ILIKE '%' || @Search || '%' OR
       o.inn ILIKE '%' || @Search || '%')
  AND (@IsActive IS NULL OR o.is_active = @IsActive)
ORDER BY o.name ASC
LIMIT @PageSize OFFSET @Offset;

-- COUNT query (для total):
SELECT COUNT(*)
FROM cpty_organization o
WHERE o.tenant_id = @TenantId
  AND o.is_deleted = false
  AND (@Search IS NULL OR
       o.name ILIKE '%' || @Search || '%' OR
       o.short_name ILIKE '%' || @Search || '%' OR
       o.inn ILIKE '%' || @Search || '%')
  AND (@IsActive IS NULL OR o.is_active = @IsActive);
```

---

### 2.2 GET /api/counterparties/orgs/{id} — Детальная карточка

**Permission:** `[RequirePermission("counterparties.read")]`

**Response 200:**

```json
{
  "id": 1,
  "name": "Алтын Строй",
  "shortName": "Алтын Строй",
  "legalFormId": 1,
  "legalFormName": "ОсОО",
  "address": "г. Бишкек, ул. Московская, 154, оф. 12",
  "inn": "01234567890123",
  "okpo": "12345678",
  "directorName": "Асанов Мирбек Жолдошович",
  "phone": "+996 312 60-10-20",
  "email": "info@altyn-stroy.kg",
  "isActive": true,
  "bankAccounts": [
    {
      "id": 1,
      "bankName": "Оптима Банк",
      "bankAccount": "1050000100001001",
      "bik": "109001",
      "currencyId": 1,
      "currencyName": "Кыргызский сом",
      "currencyCode": "KGS",
      "isPrimary": true,
      "isActive": true
    },
    {
      "id": 2,
      "bankName": "Оптима Банк",
      "bankAccount": "1050000100001002",
      "bik": "109001",
      "currencyId": 2,
      "currencyName": "Доллар США",
      "currencyCode": "USD",
      "isPrimary": false,
      "isActive": true
    }
  ]
}
```

**Response 404:**

```json
{ "code": "NOT_FOUND", "message": "Организация не найдена", "traceId": "..." }
```

**SQL (Dapper) — два запроса:**

```sql
-- Запрос 1: организация
SELECT
    o.*,
    lf.name AS LegalFormName
FROM cpty_organization o
LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
WHERE o.id = @Id
  AND o.tenant_id = @TenantId
  AND o.is_deleted = false;

-- Запрос 2: банковские счета
SELECT
    ba.id,
    ba.bank_name        AS BankName,
    ba.bank_account     AS BankAccount,
    ba.bik,
    ba.currency_id      AS CurrencyId,
    c.name              AS CurrencyName,
    c.code              AS CurrencyCode,
    ba.is_primary       AS IsPrimary,
    ba.is_active        AS IsActive
FROM cpty_org_bank_account ba
LEFT JOIN fin_ref_currency c ON c.id = ba.currency_id
WHERE ba.organization_id = @OrgId
  AND ba.tenant_id = @TenantId
  AND ba.is_active = true
ORDER BY ba.is_primary DESC, ba.bank_name;
```

---

### 2.3 POST /api/counterparties/orgs — Создание организации

**Permission:** `[RequirePermission("counterparties.create")]`

**Request body:**

```json
{
  "name": "Новая компания",
  "shortName": "НовКомп",
  "legalFormId": 1,
  "address": "г. Бишкек, ул. Примерная, 1",
  "inn": "09999999999999",
  "okpo": "99999999",
  "directorName": "Иванов Иван Иванович",
  "phone": "+996 312 00-00-00",
  "email": "info@example.kg",
  "bankAccounts": [
    {
      "id": null,
      "bankName": "Оптима Банк",
      "bankAccount": "1050000999001001",
      "bik": "109001",
      "currencyId": 1,
      "isPrimary": true,
      "isActive": true
    }
  ]
}
```

**Валидация (FluentValidation):**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `name` | Required, MaxLength(255) | "Наименование обязательно" |
| `shortName` | Required, MaxLength(255) | "Краткое наименование обязательно" |
| `legalFormId` | Required, > 0, EXISTS в org_ref_legal_form | "Укажите ОПФ" / "ОПФ не найдена" |
| `address` | Required, MaxLength(500) | "Адрес обязателен" |
| `inn` | Required, MaxLength(100) | "ИНН обязателен" |
| `directorName` | Required, MaxLength(500) | "ФИО директора обязательно" |
| `phone` | Required, MaxLength(100) | "Телефон обязателен" |
| `email` | Required, EmailAddress, MaxLength(255) | "Укажите корректный email" |
| `bankAccounts[].bankName` | Required если счёт есть, MaxLength(500) | "Наименование банка обязательно" |
| `bankAccounts[].bankAccount` | Required если счёт есть, MaxLength(500) | "Расчётный счёт обязателен" |
| `bankAccounts[].bik` | Required если счёт есть, MaxLength(100) | "БИК обязателен" |
| `bankAccounts[].currencyId` | > 0, EXISTS в fin_ref_currency | "Укажите валюту счёта" |
| `bankAccounts` | Максимум один isPrimary = true | "Только один счёт может быть основным" |

**Бизнес-правила (Application Service):**

1. Проверить уникальность `inn` per `tenant_id` → 409 CONFLICT если дублирует
2. Проверить EXISTS `legalFormId` в `org_ref_legal_form` → 422 BUSINESS_ERROR если не найден
3. Для каждого банк. счёта: проверить EXISTS `currencyId` в `fin_ref_currency`
4. INSERT org + bank accounts в **одной транзакции**

**SQL:**

```sql
-- Вставка организации
INSERT INTO cpty_organization
    (tenant_id, name, short_name, legal_form_id, address, inn, okpo,
     director_name, phone, email, is_active, is_deleted,
     created_at, created_by, updated_at)
VALUES
    (@TenantId, @Name, @ShortName, @LegalFormId, @Address, @Inn, @Okpo,
     @DirectorName, @Phone, @Email, true, false,
     NOW(), @UserId, NOW())
RETURNING id;

-- Вставка банк. счёта
INSERT INTO cpty_org_bank_account
    (tenant_id, organization_id, bank_name, bank_account, bik, currency_id,
     is_primary, is_active, created_at, created_by, updated_at)
VALUES
    (@TenantId, @OrgId, @BankName, @BankAccount, @Bik, @CurrencyId,
     @IsPrimary, @IsActive, NOW(), @UserId, NOW())
RETURNING id;
```

**Response 201:** ICptyOrgDetailDto (полная карточка с bankAccounts[])

---

### 2.4 PUT /api/counterparties/orgs/{id} — Обновление организации

**Permission:** `[RequirePermission("counterparties.update")]`

**Request body:**

```json
{
  "name": "Алтын Строй (обновлено)",
  "shortName": "Алтын Строй",
  "legalFormId": 1,
  "address": "г. Бишкек, ул. Московская, 154, оф. 13",
  "inn": "01234567890123",
  "okpo": "12345678",
  "directorName": "Новый Директор Отчество",
  "phone": "+996 312 60-10-21",
  "email": "info2@altyn-stroy.kg",
  "isActive": true,
  "bankAccounts": [
    {
      "id": 1,
      "bankName": "Оптима Банк",
      "bankAccount": "1050000100001001",
      "bik": "109001",
      "currencyId": 1,
      "isPrimary": true,
      "isActive": true
    },
    {
      "id": null,
      "bankName": "РСК Банк",
      "bankAccount": "1050000100001099",
      "bik": "129004",
      "currencyId": 2,
      "isPrimary": false,
      "isActive": true
    }
  ]
}
```

**Логика банк. счетов (diff-обновление):**

- `id = null` → INSERT новый счёт
- `id = number` → UPDATE существующий
- Счёт с id, которого нет в запросе → `is_active = false` (деактивировать, не удалять физически)

**SQL:**

```sql
-- Обновление организации
UPDATE cpty_organization
SET name          = @Name,
    short_name    = @ShortName,
    legal_form_id = @LegalFormId,
    address       = @Address,
    inn           = @Inn,
    okpo          = @Okpo,
    director_name = @DirectorName,
    phone         = @Phone,
    email         = @Email,
    is_active     = @IsActive,
    updated_at    = NOW(),
    updated_by    = @UserId
WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false;

-- Деактивация счетов, которых нет в запросе
UPDATE cpty_org_bank_account
SET is_active  = false,
    updated_at = NOW(),
    updated_by = @UserId
WHERE organization_id = @OrgId
  AND tenant_id = @TenantId
  AND id NOT IN @ExistingIds;
```

**Response 200:** ICptyOrgDetailDto
**Response 404:** NOT_FOUND
**Response 409:** CONFLICT если ИНН дублирует другую организацию

---

### 2.5 DELETE /api/counterparties/orgs/{id} — Мягкое удаление

**Permission:** `[RequirePermission("counterparties.delete")]`

**SQL:**

```sql
UPDATE cpty_organization
SET is_deleted = true,
    deleted_at = NOW(),
    deleted_by = @UserId
WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false;
```

**Response 204:** No content
**Response 404:** NOT_FOUND

---

## 3. Persons — /api/counterparties/persons

### 3.1 GET /api/counterparties/persons — Список физлиц

**Permission:** `[RequirePermission("counterparties.read")]`

**Query Parameters:**

| Параметр | Тип | Default | Описание |
|----------|-----|---------|----------|
| `page` | int | 1 | Номер страницы |
| `pageSize` | int | 20 | Размер страницы |
| `sort` | string | `lastName` | Поле сортировки |
| `order` | string | `asc` | `asc` / `desc` |
| `filter.search` | string | null | ILIKE по last_name, first_name, inn |

**Response 200:**

```json
{
  "items": [
    {
      "id": 1,
      "lastName": "Асанов",
      "firstName": "Марат",
      "middleName": "Бекович",
      "inn": "11111111111111",
      "phone": "+996 700 11-11-11",
      "email": "marat.asanov@mail.ru",
      "birthDate": "1985-04-12",
      "objectCount": 0
    }
  ],
  "total": 7,
  "page": 1
}
```

**SQL (Dapper):**

```sql
SELECT
    p.id,
    p.last_name     AS LastName,
    p.first_name    AS FirstName,
    p.middle_name   AS MiddleName,
    p.inn,
    p.phone,
    p.email,
    p.birth_date    AS BirthDate,
    COALESCE((
        SELECT COUNT(*)
        FROM obj_object obj
        WHERE obj.customer_person_id = p.id
          AND obj.is_deleted = false
    ), 0)           AS ObjectCount
FROM cpty_person p
WHERE p.tenant_id = @TenantId
  AND p.is_deleted = false
  AND (@Search IS NULL OR
       p.last_name ILIKE '%' || @Search || '%' OR
       p.first_name ILIKE '%' || @Search || '%' OR
       p.inn ILIKE '%' || @Search || '%')
ORDER BY p.last_name ASC, p.first_name ASC
LIMIT @PageSize OFFSET @Offset;
```

⚠️ Фильтр ТОЛЬКО по `is_deleted` — у `cpty_person` **нет** `is_active`!

---

### 3.2 GET /api/counterparties/persons/{id} — Детальная карточка

**Permission:** `[RequirePermission("counterparties.read")]`

**Response 200:**

```json
{
  "id": 1,
  "lastName": "Асанов",
  "firstName": "Марат",
  "middleName": "Бекович",
  "patronymicVariant": null,
  "birthDate": "1985-04-12",
  "passportId": "AN1234567",
  "passportIssuedBy": "МВД КР, Первомайский район",
  "passportIssuedDate": "2010-06-15",
  "inn": "11111111111111",
  "phone": "+996 700 11-11-11",
  "email": "marat.asanov@mail.ru",
  "address": "г. Бишкек, ул. Садовая, 5, кв. 22"
}
```

**SQL:**

```sql
SELECT
    p.id,
    p.last_name             AS LastName,
    p.first_name            AS FirstName,
    p.middle_name           AS MiddleName,
    p.patronymic_variant    AS PatronymicVariant,
    p.birth_date            AS BirthDate,
    p.passport_id           AS PassportId,
    p.passport_issued_by    AS PassportIssuedBy,
    p.passport_issued_date  AS PassportIssuedDate,
    p.inn,
    p.phone,
    p.email,
    p.address
FROM cpty_person p
WHERE p.id = @Id
  AND p.tenant_id = @TenantId
  AND p.is_deleted = false;
```

---

### 3.3 POST /api/counterparties/persons — Создание физлица

**Permission:** `[RequirePermission("counterparties.create")]`

**Request body:**

```json
{
  "lastName": "Новый",
  "firstName": "Пользователь",
  "middleName": "",
  "patronymicVariant": null,
  "birthDate": "1990-01-15",
  "passportId": "XN0000001",
  "passportIssuedBy": "МВД КР, Ленинский район",
  "passportIssuedDate": "2015-05-20",
  "inn": "88888888888888",
  "phone": "+996 700 88-88-88",
  "email": "test@example.kg",
  "address": "г. Бишкек, ул. Тестовая, 1"
}
```

⚠️ `middleName` — отправлять `""` (пустую строку) если отчества нет. NOT NULL в БД.

**Валидация (FluentValidation):**

| Поле | Правило | Сообщение |
|------|---------|-----------|
| `lastName` | Required, MaxLength(255) | "Фамилия обязательна" |
| `firstName` | Required, MaxLength(255) | "Имя обязательно" |
| `middleName` | MaxLength(255) | — (пустая строка допустима) |
| `birthDate` | Required, `<= today` | "Дата рождения обязательна" / "Некорректная дата" |
| `passportId` | Required, MaxLength(100) | "Номер паспорта обязателен" |
| `passportIssuedBy` | Required, MaxLength(500) | "Кем выдан — обязательно" |
| `passportIssuedDate` | Required, `<= today` | "Дата выдачи обязательна" |
| `inn` | Required, MaxLength(100) | "ИНН обязателен" |
| `phone` | Required, MaxLength(100) | "Телефон обязателен" |
| `email` | EmailAddress (если указан), MaxLength(255) | "Некорректный email" |

**Бизнес-правила:**

1. `middleName = dto.MiddleName ?? ""` — гарантировать не-null перед INSERT

**SQL:**

```sql
INSERT INTO cpty_person
    (tenant_id, last_name, first_name, middle_name, patronymic_variant,
     birth_date, passport_id, passport_issued_by, passport_issued_date,
     inn, phone, email, address,
     is_deleted, created_at, created_by, updated_at)
VALUES
    (@TenantId, @LastName, @FirstName, @MiddleName, @PatronymicVariant,
     @BirthDate, @PassportId, @PassportIssuedBy, @PassportIssuedDate,
     @Inn, @Phone, @Email, @Address,
     false, NOW(), @UserId, NOW())
RETURNING id;
```

**Response 201:** ICptyPersonDetailDto

---

### 3.4 PUT /api/counterparties/persons/{id} — Обновление физлица

**Permission:** `[RequirePermission("counterparties.update")]`

**Request body:** аналогичен CreateDto (все поля)

**SQL:**

```sql
UPDATE cpty_person
SET last_name            = @LastName,
    first_name           = @FirstName,
    middle_name          = @MiddleName,
    patronymic_variant   = @PatronymicVariant,
    birth_date           = @BirthDate,
    passport_id          = @PassportId,
    passport_issued_by   = @PassportIssuedBy,
    passport_issued_date = @PassportIssuedDate,
    inn                  = @Inn,
    phone                = @Phone,
    email                = @Email,
    address              = @Address,
    updated_at           = NOW(),
    updated_by           = @UserId
WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false;
```

**Response 200:** ICptyPersonDetailDto
**Response 404:** NOT_FOUND

---

### 3.5 DELETE /api/counterparties/persons/{id} — Мягкое удаление

**Permission:** `[RequirePermission("counterparties.delete")]`

⚠️ Физлица не имеют `is_active` — только `is_deleted`!

**SQL:**

```sql
UPDATE cpty_person
SET is_deleted = true,
    deleted_at = NOW(),
    deleted_by = @UserId
WHERE id = @Id AND tenant_id = @TenantId AND is_deleted = false;
```

**Response 204:** No content
**Response 404:** NOT_FOUND

---

## 4. References — Справочники для форм

Загружаются через существующий `ReferencesController`: `GET /api/refs/{tableName}`

### 4.1 GET /api/refs/org_ref_legal_form

**Response 200:**

```json
[
  { "id": 1, "name": "ОсОО", "code": "ooo", "isActive": true },
  { "id": 2, "name": "ИП",   "code": "ip",  "isActive": true },
  { "id": 3, "name": "ОАО",  "code": "oao", "isActive": true },
  { "id": 4, "name": "ЗАО",  "code": "zao", "isActive": true }
]
```

### 4.2 GET /api/refs/fin_ref_currency

**Response 200:**

```json
[
  { "id": 1, "name": "Кыргызский сом", "code": "KGS", "symbol": "С",  "isActive": true },
  { "id": 2, "name": "Доллар США",     "code": "USD", "symbol": "$",  "isActive": true },
  { "id": 3, "name": "Евро",           "code": "EUR", "symbol": "€",  "isActive": true }
]
```

---

## 5. Frontend Mapping Table

| Frontend Component | API Endpoint | Refine Hook | Resource | Key Fields |
|---|---|---|---|---|
| `CounterpartyList.tsx` (орг) | `GET /api/counterparties/orgs` | `useList<ICptyOrgListDto>` | `"counterparties/orgs"` | name, shortName, legalFormName, inn, objectCount |
| `CounterpartyList.tsx` (физ) | `GET /api/counterparties/persons` | `useList<ICptyPersonListDto>` | `"counterparties/persons"` | lastName, firstName, middleName, birthDate, objectCount |
| `CounterpartyList.tsx` | `DELETE /api/counterparties/orgs/{id}` | `useDelete` | `"counterparties/orgs"` | — |
| `CounterpartyList.tsx` | `DELETE /api/counterparties/persons/{id}` | `useDelete` | `"counterparties/persons"` | — |
| `OrgModal.tsx` (edit) | `GET /api/counterparties/orgs/{id}` | `useOne<ICptyOrgDetailDto>` | `"counterparties/orgs"` | все поля + bankAccounts[] |
| `OrgModal.tsx` (create) | `POST /api/counterparties/orgs` | `useCreate` | `"counterparties/orgs"` | + bankAccounts[] |
| `OrgModal.tsx` (edit save) | `PUT /api/counterparties/orgs/{id}` | `useUpdate` | `"counterparties/orgs"` | + bankAccounts[] |
| `OrgModal.tsx` (ОПФ select) | `GET /api/refs/org_ref_legal_form` | `axiosInstance.get` (useEffect) | — | id, name |
| `OrgModal.tsx` (валюта) | `GET /api/refs/fin_ref_currency` | `axiosInstance.get` (useEffect) | — | id, name, code |
| `PersonModal.tsx` (edit) | `GET /api/counterparties/persons/{id}` | `useOne<ICptyPersonDetailDto>` | `"counterparties/persons"` | все поля |
| `PersonModal.tsx` (create) | `POST /api/counterparties/persons` | `useCreate` | `"counterparties/persons"` | lastName, firstName, middleName, ... |
| `PersonModal.tsx` (edit save) | `PUT /api/counterparties/persons/{id}` | `useUpdate` | `"counterparties/persons"` | все поля |

---

## Summary: Сводная таблица endpoint-ов

| Method | Path | Permission | Request | Response |
|--------|------|-----------|---------|----------|
| GET | `/api/counterparties/orgs` | `counterparties.read` | page, pageSize, filter.search | 200 PagedResponse\<ICptyOrgListDto\> |
| GET | `/api/counterparties/orgs/{id}` | `counterparties.read` | — | 200 ICptyOrgDetailDto |
| POST | `/api/counterparties/orgs` | `counterparties.create` | ICptyOrgCreateDto + bankAccounts[] | 201 ICptyOrgDetailDto |
| PUT | `/api/counterparties/orgs/{id}` | `counterparties.update` | ICptyOrgUpdateDto + bankAccounts[] | 200 ICptyOrgDetailDto |
| DELETE | `/api/counterparties/orgs/{id}` | `counterparties.delete` | — | 204 |
| GET | `/api/counterparties/persons` | `counterparties.read` | page, pageSize, filter.search | 200 PagedResponse\<ICptyPersonListDto\> |
| GET | `/api/counterparties/persons/{id}` | `counterparties.read` | — | 200 ICptyPersonDetailDto |
| POST | `/api/counterparties/persons` | `counterparties.create` | ICptyPersonCreateDto | 201 ICptyPersonDetailDto |
| PUT | `/api/counterparties/persons/{id}` | `counterparties.update` | ICptyPersonCreateDto | 200 ICptyPersonDetailDto |
| DELETE | `/api/counterparties/persons/{id}` | `counterparties.delete` | — | 204 |
| GET | `/api/refs/org_ref_legal_form` | `counterparties.read` | — | 200 RefItem[] |
| GET | `/api/refs/fin_ref_currency` | `counterparties.read` | — | 200 RefItem[] |
