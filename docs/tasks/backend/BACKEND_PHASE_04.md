# ArchiCRM Backend — Phase 04: Counterparties (Контрагенты)

> **Workflow:** v3 (DB → Contracts → **Backend** → Frontend → Verify)
> **Step:** 3 — Backend реализация
> **Stack:** C# .NET 9, Dapper, PostgreSQL 16, Clean Architecture (DDD)
> **Prerequisites:** Step 1 (DB seed), Step 2 (Contracts) завершены
> **Reference:** BACKEND_PHASE_04_CONTRACTS.md (из Step 2)
> **Forms:** M2.F01, M2.F02, M2.F03

---

## ⚠️ DB-First: Обязательное чтение перед реализацией

- [ ] `docs/specs/DB_SCHEMA_REFERENCE.md` → секция "cpty_" (таблицы Phase 04)
- [ ] `docs/tasks/backend/BACKEND_PHASE_04_CONTRACTS.md` → API контракты (из Step 2)

**Таблицы:** `cpty_organization`, `cpty_person`, `cpty_org_bank_account`, `cpty_ref_customer_type`
**Связанные справочники:** `org_ref_legal_form`, `fin_ref_currency`

**⚠️ Ловушки:**
1. `legal_form_id` — FK на `org_ref_legal_form`, **НЕ строка**
2. `currency_id` — FK на `fin_ref_currency`, **НЕ строка/enum**
3. `cpty_person` **НЕТ `is_active`** — только `is_deleted`
4. `cpty_person.middle_name` — NOT NULL в БД (пустая строка если нет отчества)
5. `cpty_org_bank_account` — для контрагентов, НЕ путать с `org_bank_account`

**Необходимые миграции: НЕТ** — все таблицы в `archCRM_migration_0000.sql`.
**Seed-данные:** созданы на Step 1 в `archCRM_migration_NNNN_seed.sql`.


---

## Оглавление задач

| ID | Название | Зависит от |
|----|----------|------------|
| [TASK-B040](#task-b040-domain-entities--db-first) | Domain Entities (DB-first) | — |
| [TASK-B041](#task-b041-dtos--validators) | DTOs + Validators | B040 |
| [TASK-B042](#task-b042-repository-layer-dapper) | Repository Layer (Dapper) | B040 |
| [TASK-B043](#task-b043-application-service) | Application Service | B041, B042 |
| [TASK-B044](#task-b044-api-controllers) | API Controllers | B043 |
| [TASK-B045](#task-b045-unit--integration-tests) | Unit + Integration Tests | B043, B044 |

---

## TASK-B040: Domain Entities (DB-first)

```
CONTEXT: Создать C# entities, которые ТОЧНО соответствуют реальной БД.
  ⚠️ НЕ создавать миграции! Таблицы уже существуют в migration_0000.

READ FIRST: docs/specs/DB_SCHEMA_REFERENCE.md

DO:

1. Domain/Entities/Counterparty/CptyOrganization.cs:
   ⚠️ Поля ТОЧНО по БД cpty_organization:
     int Id
     int TenantId
     string Name                    // VARCHAR(255) NOT NULL
     string ShortName               // VARCHAR(255) NOT NULL
     int LegalFormId                // FK → org_ref_legal_form (НЕ строка!)
     string Address                 // VARCHAR(500) NOT NULL
     string Inn                     // VARCHAR(100) NOT NULL
     string Okpo                    // VARCHAR(100) NOT NULL
     string DirectorName            // VARCHAR(500) NOT NULL
     string Phone                   // VARCHAR(100) NOT NULL
     string Email                   // VARCHAR(255) NOT NULL
     bool IsActive
     bool IsDeleted                 // soft delete
     DateTime? DeletedAt
     int? DeletedBy
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy
     // Навигационные (не в БД):
     string? LegalFormName          // JOIN с org_ref_legal_form.name
     List<CptyOrgBankAccount> BankAccounts

2. Domain/Entities/Counterparty/CptyPerson.cs:
   ⚠️ Поля ТОЧНО по БД cpty_person:
     int Id
     int TenantId
     string LastName                // VARCHAR(255) NOT NULL
     string FirstName               // VARCHAR(255) NOT NULL
     string MiddleName              // VARCHAR(255) NOT NULL (пустая строка если нет!)
     string? PatronymicVariant      // VARCHAR(255) nullable
     DateTime BirthDate             // DATE NOT NULL
     string PassportId              // VARCHAR(100) NOT NULL
     string PassportIssuedBy        // VARCHAR(500) NOT NULL
     DateTime PassportIssuedDate    // DATE NOT NULL
     string Inn                     // VARCHAR(100) NOT NULL
     string Phone                   // VARCHAR(100) NOT NULL
     string Email                   // VARCHAR(255) NOT NULL
     string Address                 // VARCHAR(500) NOT NULL
     bool IsDeleted                 // soft delete
     DateTime? DeletedAt
     int? DeletedBy
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy

   ⚠️ НЕТ поля IsActive! Только IsDeleted.

3. Domain/Entities/Counterparty/CptyOrgBankAccount.cs:
   ⚠️ Поля ТОЧНО по БД cpty_org_bank_account:
     int Id
     int TenantId
     int OrganizationId             // FK → cpty_organization
     string BankName                // VARCHAR(500) NOT NULL
     string BankAccount             // VARCHAR(500) NOT NULL (расчётный счёт)
     string Bik                     // VARCHAR(100) NOT NULL
     int CurrencyId                 // FK → fin_ref_currency (НЕ строка!)
     bool IsPrimary
     bool IsActive
     DateTime CreatedAt
     int? CreatedBy
     DateTime UpdatedAt
     int? UpdatedBy
     // Навигационные:
     string? CurrencyName           // JOIN с fin_ref_currency.name
     string? CurrencyCode           // JOIN с fin_ref_currency.code

VERIFY:
- [ ] dotnet build → 0 ошибок
- [ ] Все entity поля соответствуют DB_SCHEMA_REFERENCE.md
- [ ] CptyPerson НЕ имеет IsActive
- [ ] LegalFormId и CurrencyId — int (FK), не строки
```

---

## TASK-B041: DTOs + Validators

```
DO:

1. Application/DTOs/Counterparty/:

   CptyOrgListDto:
     { Id, Name, ShortName, LegalFormName, Inn, DirectorName, Phone, Email, IsActive, ObjectCount }
     ⚠️ LegalFormName — JOIN, ObjectCount — subquery COUNT

   CptyOrgDetailDto:
     { Id, Name, ShortName, LegalFormId, LegalFormName, Address, Inn, Okpo,
       DirectorName, Phone, Email, IsActive, BankAccounts: CptyBankAccountDto[] }

   CptyOrgCreateDto:
     { Name, ShortName, LegalFormId, Address, Inn, Okpo, DirectorName, Phone, Email,
       BankAccounts: CptyBankAccountSaveDto[] }
     ⚠️ LegalFormId — int (FK), не строка!

   CptyOrgUpdateDto: аналогично CreateDto + IsActive

   CptyBankAccountDto:
     { Id, BankName, BankAccount, Bik, CurrencyId, CurrencyName, CurrencyCode, IsPrimary, IsActive }

   CptyBankAccountSaveDto:
     { Id?, BankName, BankAccount, Bik, CurrencyId, IsPrimary, IsActive }
     ⚠️ Id? — null для новых, int для существующих (при обновлении)

   CptyPersonListDto:
     { Id, LastName, FirstName, MiddleName, Inn, Phone, Email, BirthDate, ObjectCount }

   CptyPersonDetailDto:
     { Id, LastName, FirstName, MiddleName, PatronymicVariant, BirthDate,
       PassportId, PassportIssuedBy, PassportIssuedDate, Inn, Phone, Email, Address }

   CptyPersonCreateDto:
     { LastName, FirstName, MiddleName, PatronymicVariant?, BirthDate,
       PassportId, PassportIssuedBy, PassportIssuedDate, Inn, Phone, Email, Address }

   CptyPersonUpdateDto: аналогично CreateDto

2. Application/Validators/:

   CptyOrgCreateValidator:
     - Name: обязательное, max 255
     - ShortName: обязательное, max 255
     - LegalFormId: обязательное, > 0, EXISTS в org_ref_legal_form
     - Inn: обязательное, max 100
     - DirectorName: обязательное, max 500
     - Phone: обязательное, max 100
     - Email: обязательное, формат email
     - BankAccounts[].BankName: обязательное если есть счёт
     - BankAccounts[].CurrencyId: > 0, EXISTS в fin_ref_currency
     - BankAccounts: максимум один isPrimary = true

   CptyPersonCreateValidator:
     - LastName: обязательное, max 255
     - FirstName: обязательное, max 255
     - MiddleName: max 255 (если пусто → отправлять "")
     - BirthDate: обязательное, <= today
     - PassportId: обязательное, max 100
     - PassportIssuedBy: обязательное, max 500
     - PassportIssuedDate: обязательное, <= today
     - Inn: обязательное, max 100
     - Phone: обязательное, max 100

VERIFY:
- [ ] dotnet build → 0 ошибок
- [ ] Все CreateDto имеют validators
- [ ] FK-поля (LegalFormId, CurrencyId) валидируются на существование
```

---

## TASK-B042: Repository Layer (Dapper)

```
DO:

1. Infrastructure/Persistence/Repositories/CptyOrganizationRepository.cs:

   GetListAsync(filter, tenantId):
   ⚠️ SQL точно по реальной БД:
   ```sql
   SELECT o.id, o.name, o.short_name AS ShortName,
          lf.name AS LegalFormName,
          o.inn, o.director_name AS DirectorName,
          o.phone, o.email, o.is_active AS IsActive,
          (SELECT COUNT(*) FROM obj_object obj WHERE obj.customer_org_id = o.id AND obj.is_deleted = false) AS ObjectCount
   FROM cpty_organization o
   LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
   WHERE o.tenant_id = @TenantId AND o.is_deleted = false
     AND (@Search IS NULL OR o.name ILIKE @Search OR o.short_name ILIKE @Search OR o.inn ILIKE @Search)
   ORDER BY o.name
   LIMIT @PageSize OFFSET @Offset
   ```
   ⚠️ is_deleted = false (не is_active!)
   ⚠️ ILIKE для регистронезависимого поиска (PostgreSQL)
   ⚠️ ObjectCount — subquery (таблица obj_object может не существовать в Phase 04, сделать optional)

   GetByIdAsync(id, tenantId):
   ```sql
   SELECT o.*, lf.name AS LegalFormName
   FROM cpty_organization o
   LEFT JOIN org_ref_legal_form lf ON lf.id = o.legal_form_id
   WHERE o.id = @Id AND o.tenant_id = @TenantId AND o.is_deleted = false
   ```
   + Отдельный запрос для банк. счетов:
   ```sql
   SELECT ba.*, c.name AS CurrencyName, c.code AS CurrencyCode
   FROM cpty_org_bank_account ba
   LEFT JOIN fin_ref_currency c ON c.id = ba.currency_id
   WHERE ba.organization_id = @OrgId AND ba.tenant_id = @TenantId AND ba.is_active = true
   ORDER BY ba.is_primary DESC, ba.bank_name
   ```

   CreateAsync(org, bankAccounts, tenantId, userId):
   - INSERT INTO cpty_organization (..., tenant_id, created_at, created_by) VALUES (...) RETURNING id
   - Для каждого банк. счёта: INSERT INTO cpty_org_bank_account (organization_id, ...)
   - ⚠️ Обернуть в транзакцию!

   UpdateAsync(id, org, bankAccounts, tenantId, userId):
   - UPDATE cpty_organization SET ... WHERE id = @Id AND tenant_id = @TenantId
   - Diff банк. счетов: delete removed, update existing, insert new
   - ⚠️ Транзакция!

   DeleteAsync(id, tenantId, userId):
   - UPDATE cpty_organization SET is_deleted = true, deleted_at = NOW(), deleted_by = @UserId
     WHERE id = @Id AND tenant_id = @TenantId
   - ⚠️ Soft delete, НЕ DELETE FROM!

2. Infrastructure/Persistence/Repositories/CptyPersonRepository.cs:

   GetListAsync:
   ```sql
   SELECT p.id, p.last_name AS LastName, p.first_name AS FirstName,
          p.middle_name AS MiddleName, p.inn, p.phone, p.email,
          p.birth_date AS BirthDate
   FROM cpty_person p
   WHERE p.tenant_id = @TenantId AND p.is_deleted = false
     AND (@Search IS NULL OR p.last_name ILIKE @Search OR p.first_name ILIKE @Search OR p.inn ILIKE @Search)
   ORDER BY p.last_name, p.first_name
   LIMIT @PageSize OFFSET @Offset
   ```
   ⚠️ Фильтр по is_deleted (не is_active — у cpty_person нет is_active!)

   DeleteAsync:
   - UPDATE cpty_person SET is_deleted = true, deleted_at = NOW(), deleted_by = @UserId
   - ⚠️ Soft delete

VERIFY:
- [ ] Все SQL используют tenant_id
- [ ] cpty_person фильтруется по is_deleted (не is_active)
- [ ] cpty_organization фильтруется по is_deleted = false
- [ ] ILIKE для поиска (PostgreSQL)
- [ ] Транзакции при создании/обновлении орг с банк. счетами
- [ ] dotnet build → 0 ошибок
```

---

## TASK-B043: Application Service

```
DO:

1. Application/Services/CptyOrganizationService.cs:
   - GetList(filter, tenantId) → PagedResponse<CptyOrgListDto>
   - GetById(id, tenantId) → CptyOrgDetailDto (+ bankAccounts)
   - Create(dto, tenantId, userId) → CptyOrgDetailDto
     a. Validate dto (FluentValidation)
     b. Проверить LegalFormId EXISTS в org_ref_legal_form
     c. Проверить уникальность ИНН per tenant
     d. Для каждого банк. счёта: проверить CurrencyId EXISTS в fin_ref_currency
     e. INSERT org + bank accounts в транзакции
     f. Audit log
   - Update(id, dto, tenantId, userId) → CptyOrgDetailDto
   - Delete(id, tenantId, userId) → soft delete

2. Application/Services/CptyPersonService.cs:
   - GetList(filter, tenantId) → PagedResponse<CptyPersonListDto>
   - GetById(id, tenantId) → CptyPersonDetailDto
   - Create(dto, tenantId, userId) → CptyPersonDetailDto
     a. Validate
     b. MiddleName = dto.MiddleName ?? "" (NOT NULL в БД)
     c. INSERT
     d. Audit log
   - Update(id, dto, tenantId, userId) → CptyPersonDetailDto
   - Delete(id, tenantId, userId) → soft delete (is_deleted=true)
     ⚠️ НЕ is_active=false! У cpty_person нет is_active

Error handling:
- Организация/физлицо не найдено → EntityNotFoundException (404)
- Дублирующий ИНН per tenant → ConflictException (409)
- Невалидный LegalFormId/CurrencyId → DomainException (422)
- Нет прав → ForbiddenException (403)

VERIFY:
- [ ] Create org + банк. счета в одной транзакции
- [ ] Delete person → is_deleted=true (не is_active!)
- [ ] Duplicate INN → ConflictException
- [ ] Invalid LegalFormId → DomainException
```

---

## TASK-B044: API Controllers

```
DO:

1. API/Controllers/CounterpartyOrgsController.cs:
   Route: /api/counterparties/orgs

   [Authorize]
   [RequirePermission("counterparties.read")]
   GET /api/counterparties/orgs
     Query: page, pageSize, sort, filter.search
     → 200 PagedResponse<CptyOrgListDto>

   [RequirePermission("counterparties.read")]
   GET /api/counterparties/orgs/{id}
     → 200 CptyOrgDetailDto (с bankAccounts[])

   [RequirePermission("counterparties.create")]
   POST /api/counterparties/orgs
     Body: CptyOrgCreateDto (с bankAccounts[])
     → 201 CptyOrgDetailDto

   [RequirePermission("counterparties.update")]
   PUT /api/counterparties/orgs/{id}
     Body: CptyOrgUpdateDto (с bankAccounts[])
     → 200 CptyOrgDetailDto

   [RequirePermission("counterparties.delete")]
   DELETE /api/counterparties/orgs/{id}
     → 204 (soft delete: is_deleted=true)

2. API/Controllers/CounterpartyPersonsController.cs:
   Route: /api/counterparties/persons

   [RequirePermission("counterparties.read")]
   GET /api/counterparties/persons
     → 200 PagedResponse<CptyPersonListDto>

   [RequirePermission("counterparties.read")]
   GET /api/counterparties/persons/{id}
     → 200 CptyPersonDetailDto

   [RequirePermission("counterparties.create")]
   POST /api/counterparties/persons
     → 201 CptyPersonDetailDto

   [RequirePermission("counterparties.update")]
   PUT /api/counterparties/persons/{id}
     → 200 CptyPersonDetailDto

   [RequirePermission("counterparties.delete")]
   DELETE /api/counterparties/persons/{id}
     → 204 (soft delete: is_deleted=true)

VERIFY:
- [ ] Все endpoints доступны через Swagger
- [ ] Правильные HTTP status codes (201 для POST, 204 для DELETE)
- [ ] Permission checks работают (403 для unauthorized)
- [ ] Validation errors → 400 с field-level messages
- [ ] Soft delete (не физическое удаление)
```

---

## TASK-B045: Unit + Integration Tests

```
CONTEXT: Минимум 2 теста на каждый метод сервиса.
  Reference: docs/specs/BACKEND_TESTING_SPEC.md

FILE:
  - tests/ArchiCRM.Application.Tests/Services/CptyOrganizationServiceTests.cs
  - tests/ArchiCRM.Application.Tests/Services/CptyPersonServiceTests.cs
  - tests/ArchiCRM.API.Tests/Controllers/CounterpartyOrgsControllerTests.cs
  - tests/ArchiCRM.API.Tests/Controllers/CounterpartyPersonsControllerTests.cs

NAMING: {MethodName}_{Scenario}_{ExpectedResult}

DO:

1. CptyOrganizationServiceTests.cs (unit, NSubstitute):
   - GetList_ValidFilter_ReturnsPagedResponse
   - GetById_ExistingId_ReturnsDetailWithBankAccounts
   - GetById_NonExistentId_ThrowsEntityNotFoundException
   - Create_ValidData_ReturnsCreatedOrg
   - Create_DuplicateInn_ThrowsConflictException
   - Create_InvalidLegalFormId_ThrowsDomainException
   - Create_WithBankAccounts_SavesInTransaction
   - Update_ValidData_ReturnsUpdatedOrg
   - Update_NonExistentId_ThrowsEntityNotFoundException
   - Delete_ExistingId_SetsIsDeletedTrue
   - Delete_NonExistentId_ThrowsEntityNotFoundException

   Итого: 11 тестов

2. CptyPersonServiceTests.cs (unit, NSubstitute):
   - GetList_ValidFilter_ReturnsPagedResponse
   - GetById_ExistingId_ReturnsDetail
   - GetById_NonExistentId_ThrowsEntityNotFoundException
   - Create_ValidData_ReturnsCreatedPerson
   - Create_EmptyMiddleName_SetsEmptyString
   - Update_ValidData_ReturnsUpdatedPerson
   - Update_NonExistentId_ThrowsEntityNotFoundException
   - Delete_ExistingId_SetsIsDeletedTrue (⚠️ not IsActive!)
   - Delete_NonExistentId_ThrowsEntityNotFoundException

   Итого: 9 тестов

3. API.Tests — integration (WebApplicationFactory<Program>):
   - GET /api/counterparties/orgs → 200
   - GET /api/counterparties/orgs/999 → 404
   - GET /api/counterparties/persons → 200
   - POST /api/counterparties/orgs без Authorization → 401
   - POST /api/counterparties/persons без Authorization → 401

   Итого: 5 integration тестов

VERIFY:
- [ ] dotnet test — все 25 тестов проходят (0 failures)
- [ ] Каждый метод сервиса покрыт минимум 2 тестами
- [ ] Имена тестов следуют конвенции {Method}_{Scenario}_{Result}
- [ ] Тест Delete проверяет is_deleted (не is_active для cpty_person!)
- [ ] dotnet build — без ошибок
```

---

## Сводная таблица файлов Phase 04

| Файл | Задача | Описание |
|------|--------|----------|
| **Domain** | | |
| `src/ArchiCRM.Domain/Entities/Counterparty/CptyOrganization.cs` | B040 | Entity с LegalFormId (FK), soft delete |
| `src/ArchiCRM.Domain/Entities/Counterparty/CptyPerson.cs` | B040 | Entity **без IsActive**, с PatronymicVariant |
| `src/ArchiCRM.Domain/Entities/Counterparty/CptyOrgBankAccount.cs` | B040 | Entity с CurrencyId (FK) |
| **Application** | | |
| `src/ArchiCRM.Application/DTOs/Counterparty/*.cs` | B041 | List/Detail/Create/Update DTOs |
| `src/ArchiCRM.Application/Validators/Counterparty/*.cs` | B041 | FluentValidation validators |
| `src/ArchiCRM.Application/Interfaces/ICptyOrganizationRepository.cs` | B042 | |
| `src/ArchiCRM.Application/Interfaces/ICptyPersonRepository.cs` | B042 | |
| `src/ArchiCRM.Application/Interfaces/ICptyOrganizationService.cs` | B043 | |
| `src/ArchiCRM.Application/Interfaces/ICptyPersonService.cs` | B043 | |
| `src/ArchiCRM.Application/Services/CptyOrganizationService.cs` | B043 | |
| `src/ArchiCRM.Application/Services/CptyPersonService.cs` | B043 | |
| **Infrastructure** | | |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/CptyOrganizationRepository.cs` | B042 | ⚠️ SQL с tenant_id, is_deleted, ILIKE |
| `src/ArchiCRM.Infrastructure/Persistence/Repositories/CptyPersonRepository.cs` | B042 | ⚠️ Нет is_active, только is_deleted |
| **API** | | |
| `src/ArchiCRM.API/Controllers/CounterpartyOrgsController.cs` | B044 | REST + RequirePermission |
| `src/ArchiCRM.API/Controllers/CounterpartyPersonsController.cs` | B044 | REST + RequirePermission |
| **Tests** | | |
| `tests/ArchiCRM.Application.Tests/Services/CptyOrganizationServiceTests.cs` | B045 | 11 unit тестов |
| `tests/ArchiCRM.Application.Tests/Services/CptyPersonServiceTests.cs` | B045 | 9 unit тестов |
| `tests/ArchiCRM.API.Tests/Controllers/CounterpartyOrgsControllerTests.cs` | B045 | Integration |
| `tests/ArchiCRM.API.Tests/Controllers/CounterpartyPersonsControllerTests.cs` | B045 | Integration |
