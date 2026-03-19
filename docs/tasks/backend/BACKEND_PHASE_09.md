# ArchiCRM Backend — Phase 09: Tasks and Meetings

> **Stack:** C# .NET 8, Dapper, PostgreSQL, Clean Architecture  
> **Dependencies:** Phase 0 complete, Phase 8 recommended  
> **Reference:** BACKEND_SPEC.md

---

## Tables

task_task, task_assignee, task_comment, task_comment_file, task_meeting, task_status_history, task_ref_task_status, task_ref_task_priority, task_ref_meeting_type

## Migration

M010_CreateTaskTables

---

## TASK-B090: Database Migration

```
DO:
Create migration M010_CreateTaskTables

Tables: task_task, task_assignee, task_comment, task_comment_file, task_meeting, task_status_history, task_ref_task_status, task_ref_task_priority, task_ref_meeting_type

Include appropriate:
- Primary keys (SERIAL)
- Foreign keys with ON DELETE behavior
- Indexes on FK columns and frequently filtered columns
- created_at/updated_at TIMESTAMPTZ DEFAULT NOW()
- is_active BOOL DEFAULT true (for refs)
- is_deleted BOOL DEFAULT false (for main entities — soft delete)

Seed reference data where applicable.

VERIFY:
- Migration runs without errors
- All FK constraints valid
- Reference data present
```

---

## TASK-B091: Domain Entities + DTOs

```
DO:
1. Create Domain/Entities/ classes for: task_task, task_assignee, task_comment, task_comment_file, task_meeting, task_status_history, task_ref_task_status, task_ref_task_priority, task_ref_meeting_type
2. Create Application/DTOs/:
   - {Entity}CreateDto, {Entity}UpdateDto, {Entity}ListDto, {Entity}DetailDto
3. Create Application/Validators/ (FluentValidation) for each CreateDto/UpdateDto
4. Create Mapster mapping configuration

Follow patterns established in Phase 0 (BACKEND_PHASE_00.md).

VERIFY:
- All DTOs have matching validators
- Required fields validated
- FK references validated (must exist in DB)
```

---

## TASK-B092: Repository Layer (Dapper)

```
DO:
Create Infrastructure/Persistence/Repositories/ for each entity:
- GetByIdAsync(int id) → Entity?
- GetListAsync(FilterDto filter) → PagedResponse<ListDto>
- CreateAsync(Entity entity) → int (new ID)
- UpdateAsync(Entity entity) → bool
- DeleteAsync(int id) → bool (soft delete)

Use Dapper with parameterized SQL queries.
Include JOINs for list queries (resolve FK names).
Implement pagination: LIMIT @PageSize OFFSET (@Page - 1) * @PageSize
Implement sorting: ORDER BY {column} {direction} (whitelist allowed columns)
Implement filtering: WHERE clauses built dynamically

VERIFY:
- All CRUD operations work
- Pagination returns correct total count
- Filters narrow results correctly
- SQL injection impossible (parameterized queries)
```

---

## TASK-B093: Application Service

```
DO:
Create Application/Services/ implementing:
CRUD tasks with multi-assignees, comments, meeting integration, Kanban status

Each service method:
1. Validate input (FluentValidation)
2. Check permissions (via injected ICurrentUser)
3. Execute business logic
4. Call repository
5. Write audit log entry
6. Return DTO

Error handling:
- Entity not found → throw EntityNotFoundException (→ 404)
- Duplicate unique field → throw ConflictException (→ 409)
- Business rule violation → throw DomainException (→ 422)
- Insufficient permissions → throw ForbiddenException (→ 403)

VERIFY:
- Service methods handle all error cases
- Audit entries written for CUD operations
- Transactions used where multiple tables modified
```

---

## TASK-B094: API Controller

```
DO:
Create API/Controllers/ with standard CRUD endpoints:
- GET    /api/{resource}     → List (paged)
- GET    /api/{resource}/{id} → Get by ID
- POST   /api/{resource}     → Create → 201
- PUT    /api/{resource}/{id} → Update → 200
- DELETE /api/{resource}/{id} → Soft delete → 204

Add [RequirePermission] attributes.
Add [ProducesResponseType] for Swagger documentation.
Return appropriate HTTP status codes per BACKEND_SPEC.md section 3.

VERIFY:
- All endpoints accessible via Swagger
- Correct status codes returned
- Permission checks work (403 for unauthorized)
- Validation errors return 400 with field-level messages
```

---

## TASK-B095: Unit + Integration Tests

```
DO:
1. Domain.Tests: test entity validation logic, value objects
2. Application.Tests: test service methods with mocked repositories (NSubstitute)
   - Happy path for each CRUD operation
   - Error cases (not found, duplicate, validation)
3. API.Tests: integration tests with WebApplicationFactory
   - Test endpoint responses
   - Test auth + permission checks

VERIFY:
- All tests pass
- Coverage > 80% for service layer
```

---

## Дополнения по PHASE_WORKFLOW.md

### Расширенные требования к тестам (TASK-B095)

Тесты являются обязательным шагом для завершения фазы.

**Файлы тестов:**
- `tests/ArchiCRM.Application.Tests/Services/TaskServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/MeetingServiceTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/TasksControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/MeetingsControllerTests.cs`

**Naming convention:** `{MethodName}_{Scenario}_{ExpectedResult}`

**Минимум тестов per CRUD endpoint:**

| Метод сервиса | Happy path | Error case | Итого |
|---------------|-----------|------------|-------|
| GetList | Возвращает PagedResponse | — | 1 |
| GetById | Возвращает DTO | EntityNotFoundException | 2 |
| Create | Возвращает DetailDto | ConflictException / ValidationException | 2 |
| Update | Возвращает DetailDto | EntityNotFoundException | 2 |
| Delete | Успешно (void) | EntityNotFoundException | 2 |
| **Итого** | | | **9** |

Минимум 9 тестов на каждый из сервисов: Task, Meeting. Итого минимум **18** unit-тестов.

**Application.Tests (unit):**
- Мокать репозиторий через NSubstitute
- Тестировать только логику сервиса
- Не обращаться к БД

**API.Tests (integration):**
- Использовать WebApplicationFactory<Program>
- Минимум 3 теста на каждый контроллер:
  - GET /api/{resource} → 200
  - GET /api/{resource}/999 → 404
  - POST /api/{resource} без Authorization → 401

**VERIFY:**
- [ ] `dotnet test` — 0 failures
- [ ] Каждый метод сервиса покрыт минимум 2 тестами
- [ ] Имена тестов: {Method}_{Scenario}_{Result}
