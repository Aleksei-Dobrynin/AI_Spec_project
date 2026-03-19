# ArchiCRM Backend — Phase 08: Finance

> **Stack:** C# .NET 8, Dapper, PostgreSQL, Clean Architecture  
> **Dependencies:** Phase 0 complete, Phase 7 recommended  
> **Reference:** BACKEND_SPEC.md

---

## Tables

fin_schedule_item, fin_invoice, fin_payment, fin_ref_currency, fin_ref_schedule_item_type, fin_ref_amount_mode, fin_ref_invoice_status, fin_ref_payment_method

## Migration

M009_CreateFinanceTables

---

## TASK-B080: Database Migration

```
DO:
Create migration M009_CreateFinanceTables

Tables: fin_schedule_item, fin_invoice, fin_payment, fin_ref_currency, fin_ref_schedule_item_type, fin_ref_amount_mode, fin_ref_invoice_status, fin_ref_payment_method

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

## TASK-B081: Domain Entities + DTOs

```
DO:
1. Create Domain/Entities/ classes for: fin_schedule_item, fin_invoice, fin_payment, fin_ref_currency, fin_ref_schedule_item_type, fin_ref_amount_mode, fin_ref_invoice_status, fin_ref_payment_method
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

## TASK-B082: Repository Layer (Dapper)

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

## TASK-B083: Application Service

```
DO:
Create Application/Services/ implementing:
Ledger-based balances, invoice creation, payment registration, trigger-based activation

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

## TASK-B084: API Controller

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

## TASK-B085: Unit + Integration Tests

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

## TASK-B086: Ledger-Based Balance Computation (CRITICAL)

```
CONTEXT: Financial balances are NEVER stored. Always computed from immutable entries.

DO:
FinanceService:

1. GetScheduleBalance(int scheduleItemId):
   - computed_amount: from fin_schedule_item (set at creation)
   - invoiced: SUM(fin_invoice.amount WHERE schedule_item_id = X)
   - paid: SUM(fin_payment.amount WHERE invoice_id IN (invoices for this schedule))
   - status: PENDING → ACTIVATED → INVOICED → PARTIAL → PAID
   Status is COMPUTED, not stored.

2. GetContractBalance(int contractId):
   - For each schedule item → GetScheduleBalance
   - totalPlan = SUM(computed_amount)
   - totalInvoiced = SUM(invoiced)
   - totalPaid = SUM(paid)
   - debtAmount = totalInvoiced - totalPaid

3. CreateInvoice(InvoiceCreateDto):
   - Validate: schedule_item must exist, amount > 0
   - Validate: total invoiced for this schedule ≤ computed_amount
   - INSERT fin_invoice
   - Auto-set due_date = invoice_date + payment_term_days (from schedule)
   - Send notification: "Выставлен счёт {number} на {amount}"

4. RegisterPayment(PaymentCreateDto):
   - Validate: invoice must exist, amount > 0
   - Validate: total paid for this invoice ≤ invoice.amount
   - INSERT fin_payment
   - If total paid = invoice.amount → mark invoice status PAID
   - Send notification: "Получена оплата {amount} по счёту {number}"

ERROR CASES:
- Over-invoicing: amount exceeds schedule → 422 "Сумма превышает плановую"
- Over-payment: amount exceeds invoice → 422 "Сумма превышает сумму счёта"
- Invoice for inactive schedule item → 422 "Строка графика не активирована"

VERIFY:
- Invoice 450000 for schedule with computed=450000 → OK
- Invoice 500000 for schedule with computed=450000 → 422
- Payment 200000 for invoice 450000 → OK, invoice status = PARTIAL
- Payment 250000 more → OK, invoice status = PAID
- Balance always computed, never stored in DB
```

## TASK-B087: Dashboard Finance Aggregation

```
DO:
GET /api/dashboard/finance:
{
  totalPlan: sum of all contract amounts,
  totalInvoiced: sum of all invoices,
  totalPaid: sum of all payments,
  debtAmount: totalInvoiced - totalPaid,
  executionPercent: totalPaid / totalPlan * 100,
  perContract: [{
    contractId, contractNumber, objectName,
    plan, invoiced, paid, percent
  }],
  recentPayments: last 5 payments with invoice info
}

Use single efficient SQL query with CTEs, not N+1 queries.

VERIFY:
- Response matches computed values
- Query executes in < 100ms for 100 contracts
```

---

## Дополнения по PHASE_WORKFLOW.md

### Расширенные требования к тестам (TASK-B085)

Тесты являются обязательным шагом для завершения фазы.

**Файлы тестов:**
- `tests/ArchiCRM.Application.Tests/Services/ExecutionServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/StageGroupServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/StageItemServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/DocumentServiceTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/ExecutionControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/StageGroupControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/StageItemControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/DocumentControllerTests.cs`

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

Минимум 9 тестов на каждый из сервисов: StageGroup, StageItem, Document. Итого минимум **27** unit-тестов.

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
