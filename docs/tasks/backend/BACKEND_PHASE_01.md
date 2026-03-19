# ArchiCRM Backend — Phase 01: Organization Module

> **Stack:** C# .NET 8, Dapper, PostgreSQL, Clean Architecture  
> **Dependencies:** Phase 0 complete, Phase 0 recommended  
> **Reference:** BACKEND_SPEC.md

---

## Tables

org_company, org_department, org_employee, org_employee_specialization, org_ref_specialization, org_ref_position

## Migration

M002_CreateOrgTables (already in Phase 0)

---

## TASK-B010: Database Migration

```
DO:
Create migration M002_CreateOrgTables (already in Phase 0)

Tables: org_company, org_department, org_employee, org_employee_specialization, org_ref_specialization, org_ref_position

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

## TASK-B011: Domain Entities + DTOs

```
DO:
1. Create Domain/Entities/ classes for: org_company, org_department, org_employee, org_employee_specialization, org_ref_specialization, org_ref_position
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

## TASK-B012: Repository Layer (Dapper)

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

## TASK-B013: Application Service

```
DO:
Create Application/Services/ implementing:
CRUD employees, departments, company card, specializations, org tree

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

## TASK-B014: API Controller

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

## TASK-B015: Unit + Integration Tests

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
