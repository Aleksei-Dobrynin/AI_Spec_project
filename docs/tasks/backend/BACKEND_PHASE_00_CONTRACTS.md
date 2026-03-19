# ArchiCRM Backend — Phase 0: Детальные контракты API

> **Дополнение к:** BACKEND_PHASE_00.md
> **Источник:** Анализ фронтенд-кода + реальная БД (`docs/specs/DB_Migration/archCRM_migration_0000.sql`)
> **Версия:** Stable Beta (DB-first aligned)
> **Подход:** DB-first — все контракты привязаны к реальной схеме БД
> **DB Reference:** docs/specs/DB_SCHEMA_REFERENCE.md — ОБЯЗАТЕЛЬНО читать перед реализацией

---

## Оглавление

0. [Расхождения БД и необходимые миграции (Phase 0)](#0-расхождения-бд-и-миграции)
1. [Стандартный формат ошибок](#1-стандартный-формат-ошибок)
2. [Auth — Login / Refresh / Logout / Me](#2-auth-endpoints)
3. [Users — CRUD](#3-users-endpoints)
4. [Roles — CRUD + Permissions](#4-roles-endpoints)
5. [Profile — Профиль / Аватар / Пароль](#5-profile-endpoints)
6. [Audit — Журнал аудита](#6-audit-endpoints)
7. [Email-уведомление при создании пользователя](#7-email-уведомление-при-создании-пользователя)

---

## 0. Расхождения БД и миграции

### 0.1 Реальная схема (migration_0000) vs. требования Phase 0

| Аспект | В migration_0000 | Требуется для Phase 0 | Действие |
|--------|------------------|----------------------|----------|
| **tenant_id** | Есть на всех таблицах | Нужен | ✅ Уже есть |
| **created_by / updated_by** | Есть (FK → org_employee) | Нужен | ✅ Уже есть |
| **auth_user_account.refresh_token** | ❌ Нет | Нужен для JWT refresh | 🔧 Миграция |
| **auth_user_account.refresh_token_expires** | ❌ Нет | Нужен для JWT refresh | 🔧 Миграция |
| **auth_permission.code** | ✅ Есть | Используется как `resource.action` | ✅ Маппинг |
| **auth_role.code** | ✅ Есть | Используется как ключ (`admin`, `manager`, ...) | ✅ Маппинг |
| **auth_user_role.user_account_id** | ✅ Есть | Связь user→role | ✅ Уже есть |
| **auth_user_role.assigned_at** | ✅ Есть | — | ✅ Уже есть |
| **Связь User↔Employee** | `org_employee.user_account_id` | Не `auth_user_account.employee_id`! | ⚠️ Учесть в SQL |
| **sys_audit_log.old_values/new_values** | TEXT (не JSONB) | Нужен JSONB для парсинга | 🔧 Миграция или как есть |

### 0.2 Необходимая миграция: `archCRM_migration_0001.sql`

```sql
-- ============================================================================
-- ArchiCRM Migration 0001: Auth refresh tokens
-- Phase: 0 (Auth Service)
-- Date: 2026-03-XX
-- ============================================================================

BEGIN;

-- Добавить поля refresh-токена для JWT auth
ALTER TABLE auth_user_account
    ADD COLUMN refresh_token VARCHAR(500),
    ADD COLUMN refresh_token_expires TIMESTAMPTZ;

CREATE INDEX idx_auth_user_account_refresh_token
    ON auth_user_account(refresh_token)
    WHERE refresh_token IS NOT NULL;

COMMIT;
```

### 0.3 Важные маппинги (БД → API)

| DB column | API field | Примечание |
|-----------|-----------|------------|
| `auth_role.code` | `role.name` (в JWT claims) | `admin`, `manager`, `architect`, `office`, `sales` |
| `auth_permission.code` | Permission string | Формат: `resource.action` (e.g. `objects.read`) |
| `auth_user_role.user_account_id` | — | FK, не `user_id` ! |
| `org_employee.user_account_id` | — | Обратная связь: Employee → User (не User → Employee) |
| `auth_user_account.login` | `user.login` | UNIQUE per tenant (`tenant_id, login`) |

---

## 1. Стандартный формат ошибок

Все endpoint-ы при ошибках возвращают единый формат (из `ExceptionMiddleware`).

**Тип:** `src/types/api/responses.ts → ErrorResponse`

```jsonc
// HTTP 400 / 401 / 403 / 404 / 409 / 422 / 500
{
  "code": "VALIDATION_ERROR",         // string — машинный код ошибки
  "message": "Описание ошибки",       // string — человекочитаемое сообщение (русский)
  "errors": {                          // object? — только для 422 (field-level)
    "login": ["Логин уже занят"],
    "email": ["Неверный формат email"]
  },
  "traceId": "abc-123-def"            // string? — для Sentry/логов
}
```

**Маппинг исключений → HTTP-коды:**

| Исключение                   | HTTP | code               |
|------------------------------|------|--------------------|
| FluentValidation.ValidationException | 400  | VALIDATION_ERROR   |
| EntityNotFoundException      | 404  | NOT_FOUND          |
| ForbiddenException           | 403  | FORBIDDEN          |
| ConflictException            | 409  | CONFLICT           |
| DomainException              | 422  | DOMAIN_ERROR       |
| UnauthorizedException        | 401  | UNAUTHORIZED       |
| Exception (прочие)           | 500  | INTERNAL_ERROR     |

---

## 2. Auth Endpoints

### 2.1 POST `/api/auth/login`

**Атрибуты:** `[AllowAnonymous]`

**Request body (`LoginDto`):**

```json
{
  "login": "admin",
  "password": "admin123"
}
```

**Валидация (FluentValidation):**
- `login` — обязательное, непустое
- `password` — обязательное, непустое

**Response 200 (`TokenResponse`):**

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJl...",
  "expiresIn": 900,
  "user": {
    "id": 1,
    "login": "admin",
    "email": "admin@archistroy.kg",
    "roles": ["admin"],
    "employeeId": 1
  },
  "employee": {
    "id": 1,
    "firstName": "Бакыт",
    "lastName": "Асанов",
    "middleName": "Маратович",
    "position": "Генеральный директор",
    "avatarUrl": null
  }
}
```

> **Фронтенд:** `authProvider.ts` сохраняет `{ accessToken, refreshToken }` в `localStorage("auth")`, а `user` + `employee` — в `AuthStore` (MobX).

**Ошибки:**

| Случай | HTTP | code | message |
|--------|------|------|---------|
| Неверный логин/пароль | 401 | INVALID_CREDENTIALS | Неверный логин или пароль |
| Пользователь деактивирован | 403 | USER_DISABLED | Учётная запись заблокирована |

---

### 2.2 POST `/api/auth/refresh`

**Атрибуты:** `[AllowAnonymous]`

**Request body:**

```json
{
  "refreshToken": "dGhpcyBpcyBhIHJlZnJl..."
}
```

**Response 200:**

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "bmV3IHJlZnJlc2ggdG9r..."
}
```

> **Фронтенд:** Axios interceptor (`axiosInstance.ts`, строка ~65) автоматически вызывает `/api/auth/refresh` при получении 401. При неудаче — очищает `localStorage["auth"]` и перенаправляет на `/login`.

**Ошибки:**

| Случай | HTTP | code | message |
|--------|------|------|---------|
| Токен не найден / истёк | 401 | TOKEN_EXPIRED | Сессия истекла |

---

### 2.3 POST `/api/auth/logout`

**Атрибуты:** `[Authorize]`

**Request body:** пустое (или без тела)

**Response:** `204 No Content`

> **Фронтенд:** вызывает fire-and-forget, ошибки игнорируются.

---

### 2.4 GET `/api/auth/me`

**Атрибуты:** `[Authorize]`

**Response 200 (`UserDetailDto`):**

```json
{
  "id": 1,
  "login": "admin",
  "email": "admin@archistroy.kg",
  "roles": ["admin"],
  "permissions": ["objects.read", "objects.create", "users.read", "..."],
  "employeeId": 1,
  "fullName": "Асанов Бакыт Маратович"
}
```

> **Фронтенд:** `authProvider.check()` и `authProvider.getIdentity()` вызывают этот endpoint для проверки сессии.

---

## 3. Users Endpoints

### 3.1 GET `/api/users`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.read")]`

**Query-параметры:**

| Параметр | Тип | Обязательный | Описание |
|----------|-----|-------------|----------|
| `filter.search` | string | нет | Поиск по `login` ИЛИ `email` (ILIKE %value%) |
| `filter.role` | string | нет | Фильтр по роли: `admin`, `manager`, `architect`, `office`, `sales` |
| `page` | int | нет | Страница (default: 1) |
| `pageSize` | int | нет | Размер страницы (default: 20) |
| `sort` | string | нет | Сортировка, формат: `field:asc\|desc` |

**Response 200:**

```json
{
  "items": [
    {
      "id": 1,
      "login": "admin",
      "email": "admin@archistroy.kg",
      "roles": ["admin"],
      "employeeId": 1,
      "employeeName": "Асанов Бакыт Маратович",
      "isActive": true,
      "createdAt": "2024-01-15T10:00:00Z",
      "updatedAt": "2024-01-15T10:00:00Z"
    }
  ],
  "total": 3,
  "page": 1
}
```

> **Фронтенд:** `UserList.tsx` (строка 96) — `axiosInstance.get("/users", { params })`. Обрабатывает оба формата: `{ items }` и массив напрямую (fallback: `data.items ?? data`).

**SQL (Dapper) — адаптирован к реальной БД:**
```sql
-- ⚠️ Связь обратная: org_employee.user_account_id → auth_user_account.id
SELECT u.id, u.login, u.email, u.is_active,
       u.tenant_id, u.created_at, u.updated_at,
       e.id AS employee_id,
       CONCAT(e.last_name, ' ', e.first_name, ' ', COALESCE(e.middle_name, '')) AS employee_name,
       ARRAY_AGG(r.code) AS roles
FROM auth_user_account u
LEFT JOIN org_employee e ON e.user_account_id = u.id AND e.tenant_id = u.tenant_id
LEFT JOIN auth_user_role ur ON ur.user_account_id = u.id AND ur.tenant_id = u.tenant_id
LEFT JOIN auth_role r ON r.id = ur.role_id
WHERE u.tenant_id = @TenantId
  AND (@Search IS NULL OR u.login ILIKE @Search OR u.email ILIKE @Search)
  AND (@RoleCode IS NULL OR r.code = @RoleCode)
GROUP BY u.id, e.id
ORDER BY u.id
LIMIT @PageSize OFFSET (@Page - 1) * @PageSize
```

---

### 3.2 POST `/api/users`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.create")]`

> **⚠️ DB-маппинг:** В БД нет `auth_user_account.employee_id`! Связь обратная:
> `org_employee.user_account_id` → `auth_user_account.id`.
> При создании пользователя с привязкой к сотруднику нужно обновить `org_employee.user_account_id`.

**Request body (`UserCreateDto`):**

```json
{
  "login": "n.kim",
  "email": "n.kim@archistroy.kg",
  "password": "SecureP@ss1",
  "roles": ["office"],
  "employeeId": 4,
  "isActive": true
}
```

**Валидация (FluentValidation + бизнес-логика):**

| Поле | Правило | Сообщение ошибки |
|------|---------|-----------------|
| `login` | Обязательное | Логин обязателен |
| `login` | Regex: `^[a-zA-Z0-9._-]{3,30}$` | Логин: 3–30 символов, только латиница, цифры, . _ - |
| `login` | Уникальный (SELECT COUNT FROM auth_user_account WHERE login = @Login) | Пользователь с таким логином уже существует |
| `email` | Обязательное | Email обязателен |
| `email` | Формат email (FluentValidation `.EmailAddress()`) | Некорректный формат email |
| `email` | Уникальный | Пользователь с таким email уже существует |
| `password` | Обязательное, min 6 символов | Пароль должен содержать минимум 6 символов |
| `password` | Содержит хотя бы 1 букву | Пароль должен содержать хотя бы одну букву |
| `password` | Содержит хотя бы 1 цифру | Пароль должен содержать хотя бы одну цифру |
| `roles` | Массив, min 1 элемент | Выберите хотя бы одну роль |
| `roles` | Все значения существуют в auth_role | Роль не найдена |
| `employeeId` | Если указан — существует в org_employee | Сотрудник не найден |

**Response 201 (`UserDetailDto`):**

```json
{
  "id": 4,
  "login": "n.kim",
  "email": "n.kim@archistroy.kg",
  "roles": ["office"],
  "employeeId": 4,
  "employeeName": "Ким Наталья Александровна",
  "isActive": true,
  "createdAt": "2026-03-16T12:00:00Z",
  "updatedAt": "2026-03-16T12:00:00Z"
}
```

**Побочные эффекты:**
1. Пароль хешируется через `BCrypt.HashPassword(password, workFactor: 12)`
2. INSERT в `auth_user_role` для каждой роли (с `tenant_id`, `assigned_at`, `assigned_by`)
3. Если `employeeId` указан → UPDATE `org_employee SET user_account_id = @NewUserId WHERE id = @EmployeeId`
4. **Email-уведомление** — см. [раздел 7](#7-email-уведомление-при-создании-пользователя)
5. Audit log: `action=create`, `entity_table=auth_user_account`

---

### 3.3 PUT `/api/users/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.update")]`

**Request body (`UserUpdateDto`):**

```json
{
  "login": "n.kim",
  "email": "n.kim@archistroy.kg",
  "roles": ["office", "manager"],
  "employeeId": 4,
  "isActive": true
}
```

> **Важно:** пароль НЕ отправляется при обновлении. Смена пароля — отдельный endpoint (Profile или отдельный `PUT /api/users/{id}/password`).

**Валидация:** аналогична POST, но `password` не требуется. Проверка уникальности `login` и `email` — исключая текущего пользователя (`WHERE id != @Id`).

**Response 200:** обновлённый `UserDetailDto`

---

### 3.4 DELETE `/api/users/{id}`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.delete")]`

**Действие:** soft delete — `UPDATE auth_user_account SET is_active = false WHERE id = @Id`

**Response:** `204 No Content`

---

### 3.5 GET `/api/users/check-login?login={value}`

**Атрибуты:** `[Authorize]`

> **Новый endpoint** (требуется фронтенду для проверки уникальности логина в реальном времени).

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `login` | string | Логин для проверки |
| `excludeUserId` | int? | Исключить пользователя (при редактировании) |

**Response 200:**

```json
{
  "available": true
}
```

> **Фронтенд:** `UserModal.tsx` проверяет `MOCK_USERS_LOGINS` при вводе. При подключении к бэкенду — вызывать этот endpoint с debounce.

---

## 4. Roles Endpoints

### 4.1 GET `/api/roles`

**Атрибуты:** `[Authorize]`

**Response 200:**

```json
[
  {
    "id": 1,
    "code": "admin",
    "name": "Администратор",
    "description": "Полный доступ к системе",
    "isSystem": true,
    "isActive": true,
    "permissions": ["objects.read", "objects.create", "..."]
  },
  {
    "id": 2,
    "code": "manager",
    "name": "Руководитель",
    "description": "Управление проектами и сотрудниками",
    "isSystem": true,
    "isActive": true,
    "permissions": ["..."]
  }
]
```

> **⚠️ В БД (auth_role) НЕТ поля `color`!** Цвет ролей — только на фронтенде через `ROLE_COLORS[code]` (src/constants/roleColors.ts).
> **Фронтенд:** Использует `code` как ключ для маппинга цветов. Отображается в `UserModal.tsx` и `UserList.tsx`.

**Маппинг ролей (DB поля `code` и `name`):**

| code (DB) | name (DB, русский) | color (FRONTEND ONLY) |
|-----------|--------------------|-----------------------|
| `admin` | Администратор | `#ef4444` |
| `manager` | Руководитель | `#f59e0b` |
| `architect` | Архитектор | `#4f8cff` |
| `office` | Офис-менеджер | `#22c55e` |
| `sales` | Менеджер продаж | `#7c5cfc` |

---

### 4.2 GET `/api/roles/permissions`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.read")]`

**Response 200:**

```json
[
  { "id": 1, "resource": "objects", "action": "read", "description": "Просмотр объектов" },
  { "id": 2, "resource": "objects", "action": "create", "description": "Создание объектов" }
]
```

---

### 4.3 PUT `/api/roles/{id}/permissions`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.update")]`

**Request body:**

```json
{
  "permissionIds": [1, 2, 3, 5, 7, 10]
}
```

**Response 200:** обновлённый объект роли с permissions

---

## 5. Profile Endpoints

### 5.1 GET `/api/profile`

**Response 200 (`EmployeeProfileDto`):**

```json
{
  "userId": 1,
  "login": "admin",
  "email": "admin@archistroy.kg",
  "fullName": "Асанов Бакыт Маратович",
  "phone": "+996 555 10-10-10",
  "department": "Руководство",
  "position": "Генеральный директор",
  "avatarUrl": "/uploads/avatars/1-abc123.jpg",
  "hireDate": "2018-03-15",
  "specializations": ["Архитектурное проектирование"],
  "roles": ["admin"]
}
```

### 5.2 PUT `/api/profile`

**Request body:**

```json
{
  "phone": "+996 700 12-34-56",
  "email": "new.email@archistroy.kg"
}
```

**Response 200:** обновлённый `EmployeeProfileDto`

### 5.3 POST `/api/profile/avatar`

**Content-Type:** `multipart/form-data`

| Поле | Тип | Ограничения |
|------|-----|-------------|
| `file` | binary | image/jpeg, image/png, image/webp. Макс 5 МБ |

**Response 200:**

```json
{
  "avatarUrl": "/uploads/avatars/1-def456.jpg"
}
```

### 5.4 PUT `/api/profile/password`

**Request body:**

```json
{
  "currentPassword": "admin123",
  "newPassword": "newSecure1!",
  "confirmPassword": "newSecure1!"
}
```

**Валидация:**
- `newPassword`: мин 8 символов, хотя бы 1 буква + 1 цифра
- `confirmPassword`: совпадает с `newPassword`
- `currentPassword`: проверяется через BCrypt

**Response:** `204 No Content`

**Ошибки:**

| Случай | HTTP | message |
|--------|------|---------|
| Неверный текущий пароль | 422 | Текущий пароль указан неверно |

---

## 6. Audit Endpoints

### 6.1 GET `/api/audit`

**Атрибуты:** `[Authorize]`, `[RequirePermission("users.read")]`

**Query-параметры:**

| Параметр | Тип | Описание |
|----------|-----|----------|
| `action` | string | `create`, `update`, `delete` |
| `tableName` | string | Имя таблицы |
| `userId` | int | ID пользователя |
| `dateFrom` | string | ISO 8601 дата начала |
| `dateTo` | string | ISO 8601 дата конца |
| `page` | int | Страница (default: 1) |
| `pageSize` | int | Размер (default: 20) |

**Response 200:**

```json
{
  "items": [
    {
      "id": 1,
      "userId": 1,
      "userLogin": "admin",
      "action": "create",
      "tableName": "auth_user_account",
      "entityId": 4,
      "oldValues": null,
      "newValues": { "login": "n.kim", "email": "n.kim@archistroy.kg" },
      "ipAddress": "192.168.1.10",
      "createdAt": "2026-03-16T12:00:00Z"
    }
  ],
  "total": 150,
  "page": 1
}
```

---

## 7. Email-уведомление при создании пользователя

### 7.1 Описание функции

Когда администратор создаёт нового пользователя (`POST /api/users`) и привязывает его к сотруднику (`employeeId != null`), система должна отправить на email сотрудника приглашение с учётными данными.

### 7.2 Условия отправки

1. `POST /api/users` выполнен успешно (пользователь создан)
2. `employeeId` указан и сотрудник имеет email (`org_employee.email IS NOT NULL`)
3. Email отправляется **асинхронно** (не блокирует ответ на HTTP-запрос)

### 7.3 Интерфейс сервиса

```csharp
// Application/Interfaces/IEmailService.cs
public interface IEmailService
{
    Task SendUserInvitationAsync(UserInvitationEmail model);
}

public record UserInvitationEmail(
    string ToEmail,
    string ToName,           // ФИО сотрудника
    string Login,
    string TempPassword,     // временный пароль (или ссылка для установки)
    string LoginUrl          // URL страницы входа (из конфига)
);
```

### 7.4 Шаблон email (HTML)

**Тема письма:** `ArchiCRM — Ваш аккаунт создан`

**Тело (основные блоки):**

```
Здравствуйте, {FullName}!

Для вас создана учётная запись в системе ArchiCRM.

Данные для входа:
  Логин: {Login}
  Временный пароль: {TempPassword}

Войти в систему: {LoginUrl}

Рекомендуем сменить пароль при первом входе.

С уважением,
Команда ArchiCRM
```

### 7.5 Инфраструктура

```csharp
// Infrastructure/ExternalServices/SmtpEmailService.cs
public class SmtpEmailService : IEmailService
{
    // Используем MailKit или System.Net.Mail
    // Настройки из appsettings.json → "Email" section
}
```

**Конфигурация (`appsettings.json`):**

```json
{
  "Email": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "UseSsl": true,
    "FromAddress": "noreply@archistroy.kg",
    "FromName": "ArchiCRM",
    "Username": "<smtp-user>",
    "Password": "<smtp-password>"
  },
  "App": {
    "LoginUrl": "http://localhost:5173/login"
  }
}
```

### 7.6 NuGet-пакеты (добавить)

```
MailKit ^4.x        — SMTP-клиент
MimeKit ^4.x        — построение MIME-сообщений
```

### 7.7 Интеграция в `UsersService.CreateAsync()`

```csharp
public async Task<UserDetailDto> CreateAsync(UserCreateDto dto)
{
    // 1. Валидация
    // 2. Хеширование пароля
    // 3. Вставка в auth_user_account
    // 4. Вставка ролей в auth_user_role
    // 5. Audit log

    // 6. Email-приглашение (асинхронно, не блокирует ответ)
    if (dto.EmployeeId.HasValue)
    {
        var employee = await _employeeRepository.GetByIdAsync(dto.EmployeeId.Value);
        if (employee?.Email is not null)
        {
            _ = _emailService.SendUserInvitationAsync(new UserInvitationEmail(
                ToEmail: employee.Email,
                ToName: $"{employee.LastName} {employee.FirstName}",
                Login: dto.Login,
                TempPassword: dto.Password,  // или сгенерированная ссылка
                LoginUrl: _appSettings.LoginUrl
            ));
        }
    }

    return createdUser;
}
```

### 7.8 Файлы для создания

| Файл | Задача |
|------|--------|
| `src/ArchiCRM.Application/Interfaces/IEmailService.cs` | B004+ |
| `src/ArchiCRM.Infrastructure/ExternalServices/SmtpEmailService.cs` | B004+ |
| `src/ArchiCRM.Infrastructure/ExternalServices/EmailTemplates/UserInvitation.html` | B004+ |

---

## Сводная таблица endpoint-ов Phase 0

| Method | Path | Permissions | Request | Response |
|--------|------|------------|---------|----------|
| POST | `/api/auth/login` | Anonymous | `LoginDto` | `TokenResponse` 200 |
| POST | `/api/auth/refresh` | Anonymous | `{ refreshToken }` | `{ accessToken, refreshToken }` 200 |
| POST | `/api/auth/logout` | Authorize | — | 204 |
| GET | `/api/auth/me` | Authorize | — | `UserDetailDto` 200 |
| GET | `/api/users` | users.read | query params | `PagedResponse<UserRow>` 200 |
| GET | `/api/users/{id}` | users.read | — | `UserDetailDto` 200 |
| POST | `/api/users` | users.create | `UserCreateDto` | `UserDetailDto` 201 |
| PUT | `/api/users/{id}` | users.update | `UserUpdateDto` | `UserDetailDto` 200 |
| DELETE | `/api/users/{id}` | users.delete | — | 204 |
| GET | `/api/users/check-login` | Authorize | `?login=&excludeUserId=` | `{ available }` 200 |
| GET | `/api/roles` | Authorize | — | `Role[]` 200 |
| GET | `/api/roles/permissions` | users.read | — | `Permission[]` 200 |
| PUT | `/api/roles/{id}/permissions` | users.update | `{ permissionIds }` | `Role` 200 |
| GET | `/api/profile` | Authorize | — | `EmployeeProfileDto` 200 |
| PUT | `/api/profile` | Authorize | `ProfileUpdateDto` | `EmployeeProfileDto` 200 |
| POST | `/api/profile/avatar` | Authorize | multipart file | `{ avatarUrl }` 200 |
| PUT | `/api/profile/password` | Authorize | `ChangePasswordDto` | 204 |
| GET | `/api/audit` | users.read | query params | `PagedResponse<AuditEntry>` 200 |
