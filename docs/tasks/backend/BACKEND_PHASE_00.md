# ArchiCRM Backend — Phase 00: Project Bootstrap + Auth + System Core

> **Версия:** Stable Beta (DB-first aligned)
> **Stack:** C# .NET 9, Dapper, PostgreSQL 16, Clean Architecture (DDD)
> **Reference:** BACKEND_SPEC.md §1–§8
> **DB Reference:** docs/specs/DB_SCHEMA_REFERENCE.md — **ОБЯЗАТЕЛЬНО** читать перед реализацией
> **DB Migration:** docs/specs/DB_Migration/archCRM_migration_0000.sql — источник истины для структуры БД
> **Status:** ✅ Реализовано

---

## ⚠️ DB-First: Правила Phase 00

### Таблицы Phase 00 уже существуют в migration_0000.sql:

| Таблица | Назначение | Ключевые особенности |
|---------|-----------|---------------------|
| `auth_user_account` | Учётные записи | `tenant_id`, `login`, `email`, `password_hash`, `is_active`, `last_login`. **Нет** `employee_id`! |
| `auth_role` | Роли | `tenant_id`, `name`, `code`, `description`, `is_system`, `is_active`. **Нет** `color`! |
| `auth_permission` | Разрешения | `name`, `code`, `resource`, `action`, `description`. **Нет** `tenant_id`! |
| `auth_user_role` | Связь user↔role | `tenant_id`, `user_account_id` (НЕ `user_id`!), `role_id`, `assigned_at`, `assigned_by` |
| `auth_role_permission` | Связь role↔permission | `tenant_id`, `role_id`, `permission_id` |
| `org_company` | Компания | `tenant_id`, `name`, `short_name`, `legal_form_id` (FK!), `inn`, `okpo`, `phone`, `email`, `logo_path` |
| `org_department` | Отделы | `tenant_id`, `company_id`, `parent_id`, `name`, `code`, `head_employee_id`, `sort_order`, `is_active` |
| `org_employee` | Сотрудники | `tenant_id`, `company_id`, `department_id`, `position_id`, `user_account_id`, `last_name`, `first_name`, `middle_name`, `phone`, `email`, `hire_date`, `dismiss_date`, `is_active`, `idphoto` |
| `org_ref_employee_position` | Должности | `tenant_id`, `name`, `code`, `is_active`. Таблица НЕ `org_ref_position`! |
| `org_ref_legal_form` | Правовые формы | `tenant_id`, `name`, `code`, `is_active` |
| `org_ref_specialization` | Специализации | `tenant_id`, `name`, `code`, `description`, `is_active` |
| `org_employee_specialization` | Связь employee↔spec | `tenant_id`, `employee_id`, `specialization_id`, `is_primary`, `certificate_*` |
| `sys_audit_log` | Журнал аудита | `tenant_id`, `user_id`, `action`, `entity_table`, `entity_id`, `old_values`, `new_values` |

### Добавлена миграция Phase 00:

| Файл | Что добавляет |
|------|--------------|
| `archCRM_migration_0001.sql` | `refresh_token`, `refresh_token_expires` в `auth_user_account` (не было в _0000) |
| `archCRM_migration_0002_seed.sql` | Seed: tenant, company, roles, permissions, departments, positions, employees, users |

### ⚠️ Частые ловушки (НЕ допускать):

1. **НЕ добавлять `color` в auth_role** — в БД этого поля нет, цвет только на фронтенде
2. **НЕ добавлять `employee_id` в auth_user_account** — связь обратная: `org_employee.user_account_id`
3. **НЕ использовать FluentMigrator C#-классы** — миграции только raw SQL файлы
4. **НЕ менять existing таблицы без разрешения** — только новые миграции

---

## Оглавление задач

| ID | Название | Зависит от |
|----|----------|------------|
| [TASK-B000](#task-b000-solution-scaffolding) | Solution Scaffolding | — |
| [TASK-B001](#task-b001-domain-entities--db-first) | Domain Entities (DB-first) | B000 |
| [TASK-B002](#task-b002-auth-service--jwt-loginrefresh) | Auth Service: JWT Login/Refresh | B001 |
| [TASK-B003](#task-b003-seed-data--миграция) | Seed Data (миграция _0002) | B001 |
| [TASK-B004](#task-b004-permission-filter--roles--users-crud) | Permission Filter + Roles/Users CRUD | B002, B003 |
| [TASK-B005](#task-b005-audit-middleware--audit-log) | Audit Middleware + Audit Log | B002 |
| [TASK-B006](#task-b006-reference-tables-controller) | Reference Tables Controller | B001 |
| [TASK-B007](#task-b007-profile-endpoint) | Profile Endpoint | B002 |
| [TASK-B008](#task-b008-unit--integration-tests) | Unit + Integration Tests | B002–B007 |

---

## TASK-B000: Solution Scaffolding

```
DO:

1. Создать solution ArchiCRM.sln с 4 проектами:
   - ArchiCRM.Domain       (classlib, .NET 9)  — нет внешних зависимостей
   - ArchiCRM.Application  (classlib, ссылается на Domain)
   - ArchiCRM.Infrastructure (classlib, ссылается на Application)
   - ArchiCRM.API          (webapi, ссылается на Infrastructure)
   Тесты:
   - ArchiCRM.Domain.Tests       (xunit, ссылается на Domain)
   - ArchiCRM.Application.Tests  (xunit, ссылается на Application)
   - ArchiCRM.API.Tests          (xunit, ссылается на API)

2. Установить NuGet-пакеты:
   Application:
     - FluentValidation ^11.x
     - Mapster ^7.x
   Infrastructure:
     - Dapper ^2.1
     - Npgsql ^8.x
     - Serilog ^3.x, Serilog.Sinks.Console, Serilog.Sinks.GrafanaLoki
     - BCrypt.Net-Next
     - System.IdentityModel.Tokens.Jwt
     - Microsoft.AspNetCore.Authentication.JwtBearer
     - prometheus-net ^8.x, prometheus-net.AspNetCore
   API:
     - Swashbuckle.AspNetCore ^6.x
   Tests:
     - xunit, xunit.runner.visualstudio
     - NSubstitute
     - FluentAssertions
     - Microsoft.AspNetCore.Mvc.Testing

3. Создать Infrastructure/Persistence/DapperContext.cs:
   - Интерфейс IDapperContext: IDbConnection CreateConnection()
   - Реализация читает ConnectionStrings:Default из appsettings.json
   - Возвращает new NpgsqlConnection(connString)
   - Регистрировать как Singleton

4. Создать appsettings.json (ArchiCRM.API):
   {
     "ConnectionStrings": {
       "Default": "Host=localhost;Port=5433;Database=archcrm_phase03;Username=tma;Password=tma_dev_password"
     },
     "Jwt": {
       "SecretKey": "<256-bit key>",
       "Issuer": "ArchiCRM",
       "Audience": "ArchiCRM",
       "AccessTokenExpiryMinutes": 15,
       "RefreshTokenExpiryDays": 7
     },
     "Cors": {
       "AllowedOrigins": ["http://localhost:3000"]
     },
     "Serilog": { "MinimumLevel": "Information" },
     "GrafanaLoki": { "Url": "http://loki:3100" }
   }

5. Создать Infrastructure/Monitoring/SerilogConfig.cs (§5.1):
   Log.Logger = new LoggerConfiguration()
     .MinimumLevel.Information()
     .Enrich.WithProperty("Application", "ArchiCRM")
     .Enrich.WithMachineName()
     .WriteTo.Console()
     .WriteTo.GrafanaLoki(lokiUrl, labels: [{ "app", "archcrm-api" }])
     .CreateLogger();

6. Создать Domain/Exceptions/:
   - DomainException.cs (string Code, string Message)
   - EntityNotFoundException.cs : DomainException
   - ForbiddenException.cs : DomainException
   - ConflictException.cs : DomainException

7. Создать API/Middleware/ExceptionMiddleware.cs (§3.1):
   - try/catch → маппинг исключений на HTTP-коды:
     ValidationException  → 400
     EntityNotFoundException → 404
     ForbiddenException → 403
     ConflictException → 409
     DomainException (INVALID_CREDENTIALS, TOKEN_EXPIRED) → 401
     DomainException (остальные) → 422
     Exception → 500 + LogError
   - Ответ: { code, message, errors{}, traceId }

8. Создать API/Middleware/RequestLoggingMiddleware.cs:
   - Логировать method, path, status, duration
   - Обогащать UserId из JWT claim

9. Создать API/Filters/ValidationFilter.cs:
   - IActionFilter: проверяет ModelState → если невалиден → 400 ErrorResponse
   - Регистрировать глобально через AddControllers(options => ...)

10. Создать Infrastructure/DependencyInjection.cs (IServiceCollection extension):
    - Регистрирует все репозитории, сервисы, DapperContext

11. Настроить Program.cs:
    - Dapper TypeHandlers для DateOnly ↔ DateTime (PostgreSQL date → C# DateTime):
      SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
      SqlMapper.AddTypeHandler(new NullableDateOnlyTypeHandler());
    - builder.Host.UseSerilog(SerilogConfig.Configure);
    - builder.Services.AddControllers().AddJsonOptions(camelCase);
    - builder.Services.AddSwaggerGen (JWT Bearer scheme);
    - builder.Services.AddCors (AllowedOrigins из config);
    - builder.Services.AddAuthentication(JwtBearer).AddJwtBearer(…);
    - builder.Services.AddInfrastructure(builder.Configuration);
    - app.UseMiddleware<ExceptionMiddleware>();
    - app.UseMiddleware<RequestLoggingMiddleware>();
    - app.UseCors(); app.UseAuthentication(); app.UseAuthorization();
    - app.UseSwagger(); app.UseSwaggerUI();
    - app.UseStaticFiles(); // для avatars
    - app.UseMiddleware<AuditMiddleware>();
    - app.UseHttpMetrics();
    - app.MapControllers();
    - app.MapMetrics(); // GET /metrics → Prometheus

12. Создать docker-compose.yml:
    services:
      api:        image: archcrm-api, ports: 5000:8080, depends_on: postgres
      postgres:   image: postgres:16, ports: 5433:5432, volumes: pgdata
      grafana:    ports: 3000:3000
      loki:       ports: 3100:3100
      prometheus: ports: 9090:9090

VERIFY:
- [ ] dotnet build → 0 ошибок
- [ ] docker compose up → все сервисы запускаются
- [ ] GET /swagger → 200, OpenAPI UI
- [ ] GET /metrics → 200, Prometheus text format
- [ ] POST /api/auth/login {} → 400 VALIDATION_ERROR (ExceptionMiddleware работает)
```

---

## TASK-B001: Domain Entities (DB-first)

```
CONTEXT: Создать C# entities, которые ТОЧНО соответствуют реальной БД.
  НЕ создавать миграции — таблицы уже существуют в migration_0000!

READ FIRST: docs/specs/DB_SCHEMA_REFERENCE.md

DO:

1. Domain/Entities/Auth/UserAccount.cs:
   ⚠️ Поля ТОЧНО по БД auth_user_account:
     int Id
     int TenantId
     string Login
     string Email
     string PasswordHash
     bool IsActive
     DateTime? LastLogin
     string? RefreshToken           // добавлено в migration_0001
     DateTime? RefreshTokenExpires   // добавлено в migration_0001
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy
     // Навигационные (не в БД):
     List<Role> Roles
     Employee? Employee              // через org_employee.user_account_id (обратная связь!)

   ⚠️ НЕТ поля EmployeeId! Связь обратная: org_employee.user_account_id → auth_user_account.id

2. Domain/Entities/Auth/Role.cs:
   ⚠️ Поля ТОЧНО по БД auth_role:
     int Id
     int TenantId
     string Name
     string Code                     // 'admin', 'manager', 'architect', 'office', 'sales'
     string Description
     bool IsSystem
     bool IsActive
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy
     // Навигационные:
     List<Permission> Permissions

   ⚠️ НЕТ поля Color! Цвет только на фронтенде.

3. Domain/Entities/Auth/Permission.cs:
   ⚠️ Поля ТОЧНО по БД auth_permission:
     int Id
     string Name
     string Code                     // 'objects.read', 'users.create', ...
     string Resource                 // 'objects', 'contracts', ...
     string Action                   // 'read', 'create', 'update', 'delete', 'approve', 'assign'
     string Description
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy

   ⚠️ НЕТ tenant_id у permissions! Они глобальные.

4. Domain/Entities/Organization/Employee.cs:
   ⚠️ Поля ТОЧНО по БД org_employee:
     int Id
     int TenantId
     int CompanyId
     int? DepartmentId
     int PositionId
     int? UserAccountId              // FK → auth_user_account (ОБРАТНАЯ связь!)
     string LastName
     string FirstName
     string MiddleName               // NOT NULL в БД (пустая строка если нет)
     string Phone
     string Email
     DateTime HireDate               // DATE в PostgreSQL → DateTime в C#
     DateTime? DismissDate           // DATE nullable
     bool IsActive
     int? IdPhoto                    // FK → fs_file (НЕ avatar_url строка!)
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy

5. Domain/Entities/Organization/Company.cs:
   ⚠️ Поля ТОЧНО по БД org_company:
     int Id
     int TenantId
     string Name
     string ShortName
     int LegalFormId                 // FK → org_ref_legal_form (НЕ строка!)
     string Address
     string Inn
     string Okpo
     string Phone
     string Email
     string? LogoPath
     bool IsActive
     DateTime CreatedAt, int? CreatedBy, DateTime UpdatedAt, int? UpdatedBy

6. Domain/Entities/Organization/Department.cs:
   ⚠️ Поля ТОЧНО по БД org_department:
     int Id
     int TenantId
     int CompanyId                   // ЕСТЬ company_id!
     int? ParentId
     string Name
     string Code                     // ЕСТЬ code!
     int? HeadEmployeeId
     int SortOrder
     bool IsActive
     DateTime CreatedAt, int? CreatedBy, DateTime UpdatedAt, int? UpdatedBy

7. Application/Interfaces/:
   - IAuthRepository.cs:
     Task<UserAccount?> GetByLogin(string login, int tenantId)
     Task<UserAccount?> GetByRefreshToken(string refreshToken)
     Task<UserAccount?> GetById(int userId)
     Task<Employee?> GetEmployeeByUserId(int userId, int tenantId)
     Task<string?> GetPositionName(int positionId, int tenantId)
     Task UpdateRefreshToken(int userId, string? token, DateTime? expires)
     Task UpdateLastLogin(int userId)
     Task UpdatePasswordHash(int userId, string passwordHash)

VERIFY:
- [ ] dotnet build → 0 ошибок
- [ ] Все entity поля соответствуют DB_SCHEMA_REFERENCE.md
- [ ] Нет полей color, employee_id, avatar_url — которых нет в БД
```

---

## TASK-B002: Auth Service — JWT Login/Refresh

```
DO:

1. Application/Interfaces/IAuthService.cs:
   Task<TokenResponse> Login(LoginDto dto)
   Task<TokenResponse> Refresh(string refreshToken)
   Task Logout(int userId)
   Task<UserDetailDto> GetCurrentUser(int userId)

   DTOs (поля из BACKEND_PHASE_00_CONTRACTS.md §2):
   LoginDto      { Login: string, Password: string }
   TokenResponse {
     AccessToken: string, RefreshToken: string, ExpiresIn: int,
     User: { Id, Login, Email, Roles: string[], EmployeeId: int? },
     Employee: { Id, FirstName, LastName, MiddleName, Position: string, AvatarUrl: string? }
   }
   UserDetailDto { Id, Login, Email, Roles: string[], Permissions: string[], EmployeeId?, FullName? }

2. Application/Services/AuthService.cs:
   Login():
     a. Найти пользователя: repo.GetByLogin(login, tenantId)
        ⚠️ tenant_id берётся из конфига (Phase 0: hardcoded = 1) или из login request
     b. Если не найден → throw DomainException("INVALID_CREDENTIALS", "Неверный логин или пароль")
     c. Проверить IsActive → throw ForbiddenException("USER_DISABLED", "Учётная запись заблокирована")
     d. BCrypt.Verify(password, passwordHash) → throw DomainException("INVALID_CREDENTIALS") если false
     e. Получить роли и разрешения через JOIN
     f. Сгенерировать AccessToken (JWT, 15 мин): claims = userId, login, roles[], permissions[]
     g. Сгенерировать RefreshToken (RandomBytes(64) → Base64Url)
     h. Сохранить refreshToken + expires (NOW + 7 дней)
     i. Обновить last_login
     j. Получить Employee через repo.GetEmployeeByUserId(userId, tenantId)
     k. Вернуть TokenResponse с User + Employee

   Refresh():
     a. repo.GetByRefreshToken(token)
     b. Если не найден или expires < NOW → throw DomainException("TOKEN_EXPIRED", "Сессия истекла")
     c. Сгенерировать новую пару → сохранить → вернуть

   Logout():
     a. repo.UpdateRefreshToken(userId, null, null)

3. Infrastructure/Auth/JwtTokenGenerator.cs:
   - Читает из конфига: SecretKey, Issuer, Audience, ExpiryMinutes
   - Claims: sub=userId, name=login, role[]=roles (codes), permission[]=permissions (codes)
   - Подписывает HmacSha256
   - Возвращает строку токена и ExpiresIn (секунды)

4. Infrastructure/Auth/PasswordHasher.cs:
   - string Hash(string plainText) → BCrypt.HashPassword(plainText, workFactor: 12)
   - bool Verify(string plainText, string hash) → BCrypt.Verify(plainText, hash)

5. Infrastructure/Persistence/Repositories/AuthRepository.cs (Dapper):
   ⚠️ SQL должен соответствовать РЕАЛЬНОЙ БД:

   GetByLogin(login, tenantId):
     SELECT u.*, r.*, p.*
     FROM auth_user_account u
     LEFT JOIN auth_user_role ur ON ur.user_account_id = u.id
     LEFT JOIN auth_role r ON r.id = ur.role_id
     LEFT JOIN auth_role_permission rp ON rp.role_id = r.id
     LEFT JOIN auth_permission p ON p.id = rp.permission_id
     WHERE u.login = @Login AND u.tenant_id = @TenantId

   GetEmployeeByUserId(userId, tenantId):
     SELECT e.* FROM org_employee e
     WHERE e.user_account_id = @UserId AND e.tenant_id = @TenantId
     ⚠️ Связь через org_employee.user_account_id (обратная!)

   GetPositionName(positionId, tenantId):
     SELECT name FROM org_ref_employee_position
     WHERE id = @Id AND tenant_id = @TenantId
     ⚠️ Таблица org_ref_employee_position (не org_ref_position!)

6. API/Controllers/AuthController.cs:
   [AllowAnonymous]
   POST /api/auth/login      → 200 TokenResponse
   POST /api/auth/refresh    → 200 TokenResponse
   POST /api/auth/logout     → 204
   [Authorize]
   GET  /api/auth/me         → 200 UserDetailDto

VERIFY:
- [ ] POST /api/auth/login  { login: "admin", password: "admin123" }   → 200 + TokenResponse
- [ ] POST /api/auth/login  { login: "admin", password: "wrong" }      → 401 INVALID_CREDENTIALS
- [ ] POST /api/auth/refresh { refreshToken: "<valid>" }               → 200 + новая пара
- [ ] GET  /api/auth/me с Bearer <accessToken>                         → 200 + UserDetailDto
- [ ] GET  /api/objects без токена                                     → 401
- [ ] POST /api/auth/logout с Bearer                                   → 204
```

---

## TASK-B003: Seed Data (миграция)

```
CONTEXT: Seed-данные создаются через SQL-миграцию, НЕ через FluentMigrator C#-классы.
  Файл: docs/specs/DB_Migration/archCRM_migration_0002_seed.sql

⚠️ DB-FIRST: Не создавать C# миграционные классы!
  Seed выполняется вручную: psql -f archCRM_migration_0002_seed.sql

DO:

1. Создать archCRM_migration_0002_seed.sql с данными:

   Tenant:
     INSERT INTO sys_tenant (id, name, code, is_active, ...) VALUES (1, 'ТМА-Чынгыз.С.', 'tma', true, ...)

   Правовая форма:
     INSERT INTO org_ref_legal_form (id, tenant_id, name, code, is_active, ...) VALUES (1, 1, 'ОсОО', 'osoo', true, ...)

   Компания:
     INSERT INTO org_company (id, tenant_id, name, short_name, legal_form_id, inn, okpo, ...)
     VALUES (1, 1, 'ТМА-Чынгыз.С.', 'ТМА-ЧС', 1, '12345678901234', '12345678', ...)

   Должности (org_ref_employee_position):
     ГИП, Архитектор, Инженер-конструктор, Менеджер проекта,
     Офис-менеджер, Бухгалтер, Генеральный директор

   Специализации (org_ref_specialization):
     АР, КР, ОВ, ВК, ЭС, ГС, ПОС, ГИП

   Отделы (org_department — 6 записей):
     ⚠️ Все с tenant_id=1, company_id=1, code!
     1. Архитектурный отдел (code='arch')
     2. Конструкторский отдел (code='struct')
     3. Инженерный отдел (code='eng')
     4. Финансово-учётный отдел (code='fin')
     5. Отдел продаж (code='sales')
     6. Административный отдел (code='admin')

   Сотрудники (org_employee — 8 записей):
     ⚠️ Все с tenant_id=1, company_id=1, position_id (FK!), middle_name NOT NULL
     1. Асанов Бакыт Маратович — Генеральный директор, Административный отдел
     2. Иванов Александр Петрович — ГИП, Архитектурный отдел
     3. Петрова Анна Сергеевна — Архитектор, Архитектурный отдел
     4. Козлов Дмитрий Сергеевич — Инженер-конструктор, Конструкторский отдел
     5. Мамытова Айгуль Бекова — Менеджер проекта, Отдел продаж
     6. Усенов Кубаныч Алмазович — Инженер-конструктор, Инженерный отдел
     7. Джусупова Гүлнара Абдылдаева — Офис-менеджер, Административный отдел
     8. Назаров Бакыт Токтогулович — Бухгалтер, Финансово-учётный отдел

   Роли (auth_role — 5 записей):
     ⚠️ С tenant_id=1, code, is_system=true. БЕЗ color!
     | id | name              | code      | is_system |
     |----|-------------------|-----------|-----------|
     | 1  | Администратор     | admin     | true      |
     | 2  | Руководитель      | manager   | true      |
     | 3  | Архитектор        | architect | true      |
     | 4  | Офис-менеджер     | office    | true      |
     | 5  | Менеджер продаж   | sales     | true      |

   Разрешения (auth_permission — 22+ записей):
     resources: objects, contracts, counterparties, finance, tasks, employees, users
     actions:   read, create, update, delete
     Дополнительно: finance.approve, tasks.assign

   Назначение разрешений ролям (auth_role_permission):
     Администратор: ВСЕ разрешения
     Руководитель:  ВСЕ кроме users.create, users.update, users.delete
     Архитектор:    objects.read/create/update, tasks.read/create/update/assign, contracts.read, counterparties.read
     Офис-менеджер: employees.read/create/update, tasks.read/create, finance.read, contracts.read, counterparties.read/create/update
     Менеджер продаж: objects.read, contracts.read/create, counterparties.read/create/update, finance.read, tasks.read/create

   Пользователи (auth_user_account — 3 записи):
     ⚠️ tenant_id=1, password_hash через BCrypt (workFactor=12)
     login=admin,    password=BCrypt("admin123"), → employee_id=1 через UPDATE org_employee SET user_account_id
     login=a.ivanov, password=BCrypt("pass123"),  → employee_id=2
     login=p.petrov, password=BCrypt("pass123"),  → employee_id=3

   Связь users↔roles (auth_user_role):
     admin    → роль Администратор (role_id=1)
     a.ivanov → роль Руководитель (role_id=2)
     p.petrov → роль Архитектор (role_id=3)

   ⚠️ Связь user↔employee через UPDATE org_employee:
     UPDATE org_employee SET user_account_id = 1 WHERE id = 1 AND tenant_id = 1;  -- admin → Асанов
     UPDATE org_employee SET user_account_id = 2 WHERE id = 2 AND tenant_id = 1;  -- a.ivanov → Иванов
     UPDATE org_employee SET user_account_id = 3 WHERE id = 3 AND tenant_id = 1;  -- p.petrov → Петрова

VERIFY:
- [ ] psql -f archCRM_migration_0002_seed.sql → без ошибок
- [ ] POST /api/auth/login { login: "admin", password: "admin123" } → 200
- [ ] POST /api/auth/login { login: "a.ivanov", password: "pass123" } → 200 + role = manager
- [ ] POST /api/auth/login { login: "p.petrov", password: "pass123" } → 200 + role = architect
```

---

## TASK-B004: Permission Filter + Roles + Users CRUD

```
DO:

1. API/Filters/PermissionFilter.cs:
   [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
   class RequirePermissionAttribute(string permission) : IAuthorizationFilter
     - Читает claims пользователя из HttpContext.User
     - Ищет claim "permission" со значением permission
     - Если не найден → throw ForbiddenException("FORBIDDEN", "Нет прав доступа")

2. RolesController (CRUD /api/roles):
   GET    /api/roles              → список ролей (id, name, code, isSystem, isActive, permissions[])
   GET    /api/roles/permissions  → все разрешения системы
   PUT    /api/roles/{id}/permissions → обновить список permission_id[] для роли
   [RequirePermission("users.update")] на методы изменения

   ⚠️ В ответе НЕТ поля color! Только code, name, isSystem, permissions[].

3. UsersController (CRUD /api/users):
   ⚠️ См. BACKEND_PHASE_00_CONTRACTS.md §3 для полных контрактов.

   GET    /api/users              → пагинированный список
     SQL: JOIN org_employee ON e.user_account_id = u.id (обратная связь!)
   POST   /api/users              → создать + назначить роли
     Побочный эффект: UPDATE org_employee SET user_account_id = @NewUserId WHERE id = @EmployeeId
   PUT    /api/users/{id}         → обновить
   DELETE /api/users/{id}         → soft delete (is_active = false)
   GET    /api/users/check-login  → проверка уникальности логина
   [RequirePermission("users.*")] на все методы

   UserCreateDto: { Login, Email, Password, Roles: string[], EmployeeId?, IsActive }
     ⚠️ Roles передаются как string[] кодов (["admin", "architect"]), не int[] id!
   UserUpdateDto: { Login, Email, Roles: string[], EmployeeId?, IsActive }

4. Repositories (Dapper):
   UserRepository.cs:
     ⚠️ SQL должен учитывать tenant_id на ВСЕХ таблицах
     ⚠️ JOIN org_employee ON e.user_account_id = u.id (не наоборот!)
   RoleRepository.cs:
     ⚠️ auth_role НЕ содержит color

VERIFY:
- [ ] p.petrov (architect) GET /api/users → 403
- [ ] p.petrov GET /api/objects → 200 (есть objects.read)
- [ ] admin PUT /api/roles/3/permissions → 200
- [ ] a.ivanov DELETE /api/users/3 → 403 (нет users.delete)
- [ ] POST /api/users → 201, org_employee.user_account_id обновлён
```

---

## TASK-B005: Audit Middleware + Audit Log

```
CONTEXT: ⚠️ Таблица sys_audit_log УЖЕ СУЩЕСТВУЕТ в migration_0000!
  НЕ создавать миграцию. Проверить структуру в DB_SCHEMA_REFERENCE.md.

  Реальная структура sys_audit_log:
    id SERIAL PK, tenant_id INT, user_id INT, action VARCHAR(50),
    entity_table VARCHAR(200), entity_id INT,
    old_values TEXT, new_values TEXT, ip_address VARCHAR(50),
    user_agent VARCHAR(500), created_at TIMESTAMPTZ

  ⚠️ old_values/new_values — тип TEXT (не JSONB)! Сериализовать в JSON-строку.

DO:

1. Application/Interfaces/IAuditService.cs:
   Task Log(AuditEntry entry)
   Task<PagedResponse<AuditEntryDto>> GetList(AuditFilterDto filter)

   AuditEntry: { TenantId, UserId, Action, EntityTable, EntityId, OldValues?, NewValues?, IpAddress, UserAgent }
   AuditFilterDto: { Action?, TableName?, UserId?, DateFrom?, DateTo?, Page, PageSize }

2. Infrastructure/Persistence/Repositories/AuditRepository.cs (Dapper):
   - InsertAsync: INSERT INTO sys_audit_log (tenant_id, user_id, action, entity_table, entity_id, old_values, new_values, ip_address, user_agent, created_at)
   - GetListAsync: SELECT + WHERE filters + пагинация
   ⚠️ tenant_id обязателен!

3. API/Middleware/AuditMiddleware.cs:
   - Перехватывает POST / PUT / DELETE
   - Определяет action: POST→create, PUT→update, DELETE→delete
   - Извлекает entity_table из маршрута
   - ПРОПУСКАТЬ: /api/auth/*, /metrics, /swagger
   - Записывает асинхронно (не блокирует ответ)

4. API/Controllers/AuditController.cs:
   [RequirePermission("users.read")]
   GET /api/audit → PagedResponse<AuditEntryDto>
   Query: action, tableName, userId, dateFrom, dateTo, page, pageSize

VERIFY:
- [ ] POST /api/users (создать) → в sys_audit_log запись action=create
- [ ] GET /api/audit (admin) → 200, список с пагинацией
- [ ] GET /api/audit (p.petrov) → 403
```

---

## TASK-B006: Reference Tables Controller

```
CONTEXT: Универсальный CRUD для справочных таблиц.
  ⚠️ Таблицы УЖЕ СУЩЕСТВУЮТ в migration_0000! НЕ создавать миграции.

DO:

1. ReferencesController:
   GET    /api/refs/{tableName}        → список записей (все активные)
   POST   /api/refs/{tableName}        → создать [RequirePermission("users.update")]
   PUT    /api/refs/{tableName}/{id}   → обновить
   DELETE /api/refs/{tableName}/{id}   → деактивировать (is_active=false)

2. Разрешённые tableName (hardcoded allowlist — защита от SQL injection):
   ⚠️ Названия таблиц ТОЧНО по БД:
   - org_ref_employee_position (НЕ org_ref_position!)
   - org_ref_legal_form
   - org_ref_specialization
   - obj_ref_object_type
   - obj_ref_object_status
   - obj_ref_construction_type
   - cpty_ref_counterparty_type
   - cont_ref_contract_type
   - cont_ref_contract_status
   - cont_ref_amendment_type
   - fin_ref_currency
   - fin_ref_payment_type
   - fin_ref_invoice_status
   - task_ref_task_priority
   - task_ref_task_status

3. ReferenceRepository.cs (Dapper):
   ⚠️ Все SELECT/INSERT/UPDATE должны включать tenant_id!
   SELECT * FROM {table} WHERE tenant_id = @TenantId AND is_active = true ORDER BY sort_order, name

VERIFY:
- [ ] GET /api/refs/org_ref_employee_position → записи
- [ ] GET /api/refs/org_ref_specialization → записи
- [ ] POST /api/refs/org_ref_employee_position (admin) → 201
- [ ] POST /api/refs/org_ref_employee_position (p.petrov) → 403
- [ ] GET /api/refs/sys_audit_log → 400 (не в allowlist)
```

---

## TASK-B007: Profile Endpoint

```
DO:

1. Application/Interfaces/IProfileService.cs:
   Task<EmployeeProfileDto> GetProfile(int userId, int tenantId)
   Task UpdateProfile(int userId, int tenantId, ProfileUpdateDto dto)
   Task<string> UploadAvatar(int userId, int tenantId, Stream fileStream, string fileName)
   Task ChangePassword(int userId, ChangePasswordDto dto)

   EmployeeProfileDto:
     { UserId, Login, Email, FullName, Phone, Department, Position,
       AvatarUrl?, HireDate?, Specializations: string[], Roles: string[] }

   ProfileUpdateDto: { Phone?, Email? }
   ChangePasswordDto: { CurrentPassword, NewPassword, ConfirmPassword }

2. SQL для GetProfile:
   ⚠️ Все JOINы учитывают tenant_id и реальные связи:
   SELECT u.login, u.email,
          e.last_name, e.first_name, e.middle_name,
          e.phone, e.hire_date,
          d.name AS department,
          p.name AS position
   FROM auth_user_account u
   JOIN org_employee e ON e.user_account_id = u.id AND e.tenant_id = u.tenant_id
   LEFT JOIN org_department d ON d.id = e.department_id
   LEFT JOIN org_ref_employee_position p ON p.id = e.position_id
   WHERE u.id = @UserId AND u.tenant_id = @TenantId

   ⚠️ org_ref_employee_position (не org_ref_position!)
   ⚠️ org_employee.user_account_id (обратная связь!)

3. Validators (FluentValidation):
   ChangePasswordValidator:
     - NewPassword: минимум 8 символов, содержит цифру и букву
     - ConfirmPassword: совпадает с NewPassword

4. ChangePassword():
   - BCrypt.Verify(currentPassword, existingHash)
   - Если неверный → DomainException("INVALID_PASSWORD", "Текущий пароль указан неверно")
   - BCrypt.HashPassword(newPassword, 12) → UPDATE auth_user_account SET password_hash

5. API/Controllers/ProfileController.cs:
   [Authorize]
   GET  /api/profile          → 200 EmployeeProfileDto
   PUT  /api/profile          → 200 EmployeeProfileDto
   POST /api/profile/avatar   → 200 { avatarUrl }
   PUT  /api/profile/password → 204

VERIFY:
- [ ] GET /api/profile (admin) → 200, содержит login, roles, department, position
- [ ] PUT /api/profile { phone: "+996700123456" } → 200, phone обновлён
- [ ] PUT /api/profile/password { currentPassword: "wrong", ... } → 422
- [ ] PUT /api/profile/password { currentPassword: "admin123", newPassword: "newPass1!" } → 204
```

---

## TASK-B008: Unit + Integration Tests

```
CONTEXT: Минимум 2 теста на каждый endpoint (happy path + error case).
  Reference: docs/specs/BACKEND_TESTING_SPEC.md

FILE:
  - tests/ArchiCRM.Application.Tests/Services/AuthServiceTests.cs
  - tests/ArchiCRM.Application.Tests/Services/UserServiceTests.cs
  - tests/ArchiCRM.Application.Tests/Services/ProfileServiceTests.cs
  - tests/ArchiCRM.API.Tests/Controllers/AuthControllerTests.cs
  - tests/ArchiCRM.API.Tests/Controllers/UsersControllerTests.cs

NAMING: {MethodName}_{Scenario}_{ExpectedResult}
  Примеры:
    Login_ValidCredentials_ReturnsTokenResponse
    Login_WrongPassword_ThrowsDomainException
    Login_DisabledUser_ThrowsForbiddenException
    GetUsers_WithSearchFilter_ReturnsFilteredList
    CreateUser_DuplicateLogin_ThrowsConflictException
    ChangePassword_WrongCurrentPassword_ThrowsDomainException

DO:

1. Application.Tests — service layer (NSubstitute для моков репозиториев):

   AuthServiceTests.cs:
   - Login_ValidCredentials_ReturnsTokenResponse
   - Login_WrongPassword_ThrowsDomainException
   - Login_DisabledUser_ThrowsForbiddenException
   - Login_UserNotFound_ThrowsDomainException
   - Refresh_ValidToken_ReturnsNewTokenPair
   - Refresh_ExpiredToken_ThrowsDomainException
   - Logout_ClearsRefreshToken

   UserServiceTests.cs:
   - GetList_ReturnsPagedResponse
   - GetById_Found_ReturnsDto
   - GetById_NotFound_ThrowsEntityNotFoundException
   - Create_ValidData_ReturnsCreatedUser
   - Create_DuplicateLogin_ThrowsConflictException
   - Update_ValidData_ReturnsUpdatedUser
   - Delete_SetsIsActiveFalse

   ProfileServiceTests.cs:
   - GetProfile_ReturnsEmployeeProfile
   - ChangePassword_ValidCurrent_UpdatesHash
   - ChangePassword_WrongCurrent_ThrowsDomainException

   Итого: минимум 17 unit-тестов

2. API.Tests — controller integration (WebApplicationFactory<Program>):
   - POST /api/auth/login с валидными credentials → 200
   - POST /api/auth/login с неверным паролем → 401
   - GET /api/users без Authorization → 401
   - GET /api/auth/me с валидным токеном → 200

VERIFY:
- [ ] dotnet test — все тесты проходят (0 failures)
- [ ] Каждый метод сервиса покрыт минимум 2 тестами
- [ ] Имена тестов следуют конвенции {Method}_{Scenario}_{Result}
- [ ] dotnet build — без ошибок
```

---

## Сводная таблица файлов Phase 00

| Файл | Задача | Описание |
|------|--------|----------|
| **Domain** | | |
| `src/ArchiCRM.Domain/Entities/Auth/UserAccount.cs` | B001 | Entity (**без** EmployeeId) |
| `src/ArchiCRM.Domain/Entities/Auth/Role.cs` | B001 | Entity (**без** Color) |
| `src/ArchiCRM.Domain/Entities/Auth/Permission.cs` | B001 | Entity (нет tenant_id) |
| `src/ArchiCRM.Domain/Entities/Organization/Employee.cs` | B001 | Entity (**с** UserAccountId, CompanyId, TenantId) |
| `src/ArchiCRM.Domain/Entities/Organization/Company.cs` | B001 | Entity (**с** LegalFormId FK, Okpo) |
| `src/ArchiCRM.Domain/Entities/Organization/Department.cs` | B001 | Entity (**с** CompanyId, Code) |
| `src/ArchiCRM.Domain/Exceptions/*.cs` | B000 | Domain, EntityNotFound, Forbidden, Conflict |
| **Application** | | |
| `src/ArchiCRM.Application/Interfaces/IAuthRepository.cs` | B001 | |
| `src/ArchiCRM.Application/Interfaces/IAuthService.cs` | B002 | |
| `src/ArchiCRM.Application/Interfaces/IAuditService.cs` | B005 | |
| `src/ArchiCRM.Application/Interfaces/IProfileService.cs` | B007 | |
| `src/ArchiCRM.Application/Services/AuthService.cs` | B002 | |
| `src/ArchiCRM.Application/Services/AuditService.cs` | B005 | |
| `src/ArchiCRM.Application/Services/ProfileService.cs` | B007 | |
| `src/ArchiCRM.Application/DTOs/Auth/*.cs` | B002 | LoginDto, TokenResponse, UserDetailDto |
| `src/ArchiCRM.Application/DTOs/Users/*.cs` | B004 | UserCreateDto, UserUpdateDto, UserListItem |
| **Infrastructure** | | |
| `src/ArchiCRM.Infrastructure/Persistence/DapperContext.cs` | B000 | IDapperContext + NpgsqlConnection |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/AuthRepository.cs` | B002 | ⚠️ SQL по реальной БД |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/UserRepository.cs` | B004 | ⚠️ JOIN через user_account_id |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/AuditRepository.cs` | B005 | |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/ReferenceRepository.cs` | B006 | Generic по allowlist |
| `src/ArchiCRM.Infrastructure/Auth/JwtTokenGenerator.cs` | B002 | |
| `src/ArchiCRM.Infrastructure/Auth/PasswordHasher.cs` | B002 | |
| `src/ArchiCRM.Infrastructure/Monitoring/SerilogConfig.cs` | B000 | |
| `src/ArchiCRM.Infrastructure/DependencyInjection.cs` | B000 | |
| **API** | | |
| `src/ArchiCRM.API/Controllers/AuthController.cs` | B002 | |
| `src/ArchiCRM.API/Controllers/RolesController.cs` | B004 | |
| `src/ArchiCRM.API/Controllers/UsersController.cs` | B004 | |
| `src/ArchiCRM.API/Controllers/ReferencesController.cs` | B006 | |
| `src/ArchiCRM.API/Controllers/AuditController.cs` | B005 | |
| `src/ArchiCRM.API/Controllers/ProfileController.cs` | B007 | |
| `src/ArchiCRM.API/Middleware/ExceptionMiddleware.cs` | B000 | |
| `src/ArchiCRM.API/Middleware/RequestLoggingMiddleware.cs` | B000 | |
| `src/ArchiCRM.API/Middleware/AuditMiddleware.cs` | B005 | |
| `src/ArchiCRM.API/Filters/ValidationFilter.cs` | B000 | |
| `src/ArchiCRM.API/Filters/PermissionFilter.cs` | B004 | |
| `src/ArchiCRM.API/Program.cs` | B000 | + DateOnly TypeHandlers |
| **Migrations (raw SQL)** | | |
| `docs/specs/DB_Migration/archCRM_migration_0001.sql` | B002 | refresh_token поля |
| `docs/specs/DB_Migration/archCRM_migration_0002_seed.sql` | B003 | Seed данные |
| **Tests** | | |
| `tests/ArchiCRM.Application.Tests/Services/AuthServiceTests.cs` | B008 | 7+ тестов |
| `tests/ArchiCRM.Application.Tests/Services/UserServiceTests.cs` | B008 | 7+ тестов |
| `tests/ArchiCRM.Application.Tests/Services/ProfileServiceTests.cs` | B008 | 3+ тестов |
| `tests/ArchiCRM.API.Tests/Controllers/AuthControllerTests.cs` | B008 | Integration |
| `tests/ArchiCRM.API.Tests/Controllers/UsersControllerTests.cs` | B008 | Integration |
| **Docker** | | |
| `docker-compose.yml` | B000 | |
