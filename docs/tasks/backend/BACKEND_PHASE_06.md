# ArchiCRM Backend — Phase 6: Contracts (Core Business Process)

> **This is the most complex phase.** Contract creation triggers template cloning into execution stages and payment schedules.  
> **Dependencies:** Phases 0–5 must be complete.  
> **Reference:** BACKEND_SPEC.md, UX_FORMS_SPECIFICATION_v2.md section 4

---

## TASK-B060: Contract Tables Migration

```
DO:
Create migration M007_CreateContractTables:

  cont_ref_contract_type (id SERIAL PK, name VARCHAR(100), code VARCHAR(20), color VARCHAR(7),
    sort_order INT, is_active BOOL DEFAULT true)
  cont_ref_contract_status (id SERIAL PK, name VARCHAR(100), code VARCHAR(20), color VARCHAR(7),
    sort_order INT, is_active BOOL DEFAULT true)
  cont_ref_court (id SERIAL PK, name VARCHAR(255), is_active BOOL DEFAULT true)
  cont_ref_act_status (id SERIAL PK, name VARCHAR(100), is_active BOOL DEFAULT true)

  cont_contract (
    id SERIAL PK,
    contract_number VARCHAR(50) UNIQUE NOT NULL,
    contract_date DATE NOT NULL,
    contract_type_id INT FK → cont_ref_contract_type,
    status_id INT FK → cont_ref_contract_status,
    object_id INT FK → obj_object NOT NULL,
    service_template_id INT FK → tmpl_service,
    customer_type VARCHAR(10) NOT NULL CHECK (customer_type IN ('org', 'person')),
    customer_org_id INT FK → cpty_organization,
    customer_person_id INT FK → cpty_person,
    responsible_employee_id INT FK → org_employee,
    company_id INT FK → org_company,
    total_amount DECIMAL(18,2) NOT NULL DEFAULT 0,
    currency_id INT FK → fin_ref_currency,
    prepayment_percent DECIMAL(5,2) DEFAULT 0,
    court_id INT FK → cont_ref_court,
    force_majeure_limit_days INT DEFAULT 30,
    template_id INT FK → cont_template,
    created_by INT FK → auth_user_account,
    created_at TIMESTAMPTZ DEFAULT NOW(),
    updated_at TIMESTAMPTZ DEFAULT NOW(),
    is_deleted BOOL DEFAULT false
  )

  cont_contract_status_history (
    id SERIAL PK,
    contract_id INT FK → cont_contract,
    old_status_id INT FK → cont_ref_contract_status,
    new_status_id INT FK → cont_ref_contract_status,
    changed_by INT FK → auth_user_account,
    comment TEXT,
    changed_at TIMESTAMPTZ DEFAULT NOW()
  )

  cont_amendment (
    id SERIAL PK,
    contract_id INT FK → cont_contract,
    amendment_number VARCHAR(50) NOT NULL,
    amendment_date DATE NOT NULL,
    subject TEXT NOT NULL,
    new_total_amount DECIMAL(18,2),
    new_planned_end_date DATE,
    new_force_majeure_limit_days INT,
    changes_description TEXT,
    file_id INT FK → fs_file,
    created_by INT FK → auth_user_account,
    created_at TIMESTAMPTZ DEFAULT NOW()
  )

  cont_acceptance_act (
    id SERIAL PK,
    contract_id INT FK → cont_contract,
    act_number VARCHAR(50) NOT NULL,
    act_date DATE NOT NULL,
    stage_group_id INT FK → exec_stage_group,
    executor_signatory_id INT FK → org_employee,
    customer_signatory_text VARCHAR(255),
    status_id INT FK → cont_ref_act_status,
    created_at TIMESTAMPTZ DEFAULT NOW()
  )

  cont_act_deliverable (
    id SERIAL PK,
    acceptance_act_id INT FK → cont_acceptance_act,
    item_number INT NOT NULL,
    deliverable_name VARCHAR(500) NOT NULL,
    quantity DECIMAL(10,2) DEFAULT 1,
    notes TEXT
  )

Seed cont_ref_contract_type: Проектирование, Авторский надзор, Экспертиза, Строительство
Seed cont_ref_contract_status: Черновик, Действующий, На паузе, Завершён, Расторгнут
Seed cont_ref_court: Первомайский суд, Свердловский суд, Октябрьский суд, Ленинский суд
Seed cont_ref_act_status: Черновик, Подписан, Отклонён

VERIFY:
- All tables created
- FK constraints valid
- Reference data seeded
```

---

## TASK-B061: Contract Domain Entities + DTOs

```
DO:
1. Domain/Entities/Contracts/:
   - ContractEntity.cs (all fields from cont_contract)
   - ContractType.cs, ContractStatus.cs, Court.cs, ActStatus.cs (refs)
   - Amendment.cs, AcceptanceAct.cs, ActDeliverable.cs

2. Application/DTOs/Contracts/:
   ContractCreateDto:
   {
     ContractNumber: string,
     ContractDate: DateTime,
     ContractTypeId: int,
     ServiceTemplateId: int?,  // if provided → clone stages + payments
     ObjectId: int,
     CustomerType: "org" | "person",
     CustomerOrgId: int?,
     CustomerPersonId: int?,
     ResponsibleEmployeeId: int,
     TotalAmount: decimal,
     CurrencyId: int,
     PrepaymentPercent: decimal?,
     CourtId: int?,
     ForceMajeureLimitDays: int?,
     // Stages can be sent directly (edited from template) or empty (clone as-is)
     Stages: StageGroupCreateDto[]?,
     // Payments can be sent directly or empty (clone as-is)
     Payments: ScheduleItemCreateDto[]?
   }

   ContractDetailDto:
   {
     ...all fields...,
     Stages: StageGroupDetailDto[],  // with nested items
     Payments: ScheduleItemDetailDto[],  // with computed balances
     Amendments: AmendmentDto[],
     AcceptanceActs: ActDto[],
     StatusHistory: StatusHistoryDto[]
   }

   ContractListDto:
   {
     Id, ContractNumber, ContractDate, ContractTypeName, ContractTypeColor,
     ObjectName, CustomerName, ResponsibleEmployeeName,
     TotalAmount, CurrencyCode, StatusName, StatusColor
   }

3. Validators:
   ContractCreateValidator (FluentValidation):
   - ContractNumber: required, max 50
   - ContractDate: required
   - ContractTypeId: must exist in DB
   - ObjectId: must exist in DB
   - CustomerType: must be "org" or "person"
   - If CustomerType == "org" → CustomerOrgId required + must exist
   - If CustomerType == "person" → CustomerPersonId required + must exist
   - ResponsibleEmployeeId: must exist and be active
   - TotalAmount: > 0
   - If Payments provided → sum must equal TotalAmount (within 1% tolerance for rounding)

VERIFY:
- ContractCreateDto validates correctly
- Missing required fields → 400 with field errors
- Invalid customer type → 422 "Укажите корректный тип заказчика"
- Payment sum mismatch → 422 "Сумма платежей не совпадает с суммой контракта"
```

---

## TASK-B062: Template Clone Service (CRITICAL)

```
CONTEXT: When creating a contract with ServiceTemplateId, the system must clone
the entire template structure into execution tables + finance tables.

DO:
Create Application/Services/TemplateCloneService.cs:

public class TemplateCloneService : ITemplateCloneService
{
    /// Clones tmpl_service → exec_stage_group + exec_stage_item + exec_document + fin_schedule_item
    public async Task<CloneResult> CloneTemplate(
        int templateId,
        int contractId,
        decimal totalAmount,
        int currencyId,
        StageGroupCreateDto[]? overrides = null)
    {
        // 1. Load template: tmpl_stage_group → tmpl_stage_item → tmpl_required_doc
        //    + tmpl_payment_schedule

        // 2. For each tmpl_stage_group:
        //    INSERT into exec_stage_group (contract_id, name, sort_order, source_template_group_id)
        //    → get new group ID

        // 3. For each tmpl_stage_item in group:
        //    If overrides provided, apply: enabled flag, modified name/days, executor assignment
        //    If item disabled (enabled=false) → skip
        //    INSERT into exec_stage_item (stage_group_id, name, code, planned_duration_days,
        //      offset_days, offset_reference, specialization_id, sort_order, status_id=NOT_STARTED,
        //      source_template_item_id)

        // 4. For each tmpl_required_doc on cloned items:
        //    INSERT into exec_document (stage_item_id, doc_name, doc_type_id, doc_purpose_id,
        //      authority_id, is_mandatory, has_expiry, default_notify_days, status_id=ABSENT,
        //      source_template_doc_id)

        // 5. For each tmpl_payment_schedule:
        //    If overrides provided, apply modified values
        //    Compute: if mode=percentage → computed_amount = totalAmount * value / 100
        //             if mode=fixed → computed_amount = value
        //    INSERT into fin_schedule_item (contract_id, item_type_id, amount_mode_id,
        //      amount_value, computed_amount, currency_id, description, sort_order,
        //      source_template_schedule_id)

        // 6. Return CloneResult { StageGroupIds[], StageItemIds[], DocumentIds[], ScheduleItemIds[] }
    }
}

CRITICAL RULES:
- All INSERTs in a single DB transaction (Dapper + IDbTransaction)
- If any INSERT fails → rollback entire transaction
- source_template_*_id fields maintain traceability back to template
- Status defaults: stages=NOT_STARTED, documents=ABSENT, payments=PENDING

VERIFY:
- Create contract with templateId=1 (Проектирование) →
  4 exec_stage_groups, 12 exec_stage_items, 10 exec_documents, 3 fin_schedule_items
- Computed amounts: 30% of 1500000 = 450000, 40% = 600000, 30% = 450000
- All source_template_*_id fields populated
- Kill connection mid-transaction → no partial data (rollback works)
```

---

## TASK-B063: Contract Service — Create

```
DO:
ContractService.CreateAsync(ContractCreateDto dto, int userId):

1. Validate DTO (FluentValidation)
2. Generate contract_number if empty (format: "ТМА-{YEAR}/{SEQ:000}")
3. Begin transaction
4. INSERT cont_contract → get contractId
5. INSERT cont_contract_status_history (status = Черновик)
6. If dto.ServiceTemplateId provided:
   Call TemplateCloneService.CloneTemplate(templateId, contractId, totalAmount, currencyId, dto.Stages)
7. Else if dto.Stages provided (manual stages without template):
   Insert stages/items/docs directly
8. If dto.Payments provided:
   Insert fin_schedule_items directly (with computed_amount calculation)
9. Commit transaction
10. Write audit log
11. Send notification: "Новый контракт {number}" to responsible employee

RETURN: ContractDetailDto (full contract with all nested data)

ERROR CASES:
- Duplicate contract_number → 409 ConflictException
- Object not found → 404
- Customer not found → 404
- Template not found → 404
- Payment sum mismatch → 422
- Any FK violation → 400

VERIFY:
- POST /api/contracts with full DTO → 201 + complete response
- Response includes cloned stages, documents, payments
- Audit log entry created
- Duplicate number → 409
```

---

## TASK-B064: Contract Service — Read, Update, List

```
DO:
1. GetByIdAsync(int id) → ContractDetailDto
   - JOIN all related tables: stages, items, documents, payments, amendments, acts
   - Compute payment balances (invoiced, paid) via finance ledger pattern
   - Include status history

2. GetListAsync(ContractFilterDto filter) → PagedResponse<ContractListDto>
   - Filters: statusId[], typeId[], objectId, customerId, employeeId, dateRange, search
   - Sorting by any column
   - Pagination (default 20)

3. UpdateAsync(int id, ContractUpdateDto dto)
   - Only editable fields (not stages/payments — those have own endpoints)
   - Status change → insert status_history entry
   - Audit log

VERIFY:
- GET /api/contracts → paginated list with correct counts
- GET /api/contracts/1 → full detail with nested data
- PUT /api/contracts/1 with status change → history entry created
```

---

## TASK-B065: Amendments + Acceptance Acts

```
DO:
1. POST /api/contracts/{id}/amendments → Create cont_amendment
   Validation: contract must exist, amendment_number unique within contract

2. POST /api/contracts/{id}/acceptance-acts → Create cont_acceptance_act + deliverables
   Validation: stage_group_id must belong to this contract

3. GET endpoints for listing amendments and acts per contract

VERIFY:
- Create amendment → 201
- Create acceptance act with 3 deliverables → 201
- Get contract detail → includes amendments and acts
```

---

## TASK-B066: Contract Reference Data Seed

```
DO:
Seed data in M013_SeedReferenceData (add to existing):
- 3 sample contracts matching alpha prototype mock data
- Contract ТМА-2022/001: object=ЖК Ахунбаева, customer=Жаныбек кызы Айсулуу, amount=1500000
- With cloned stages (4 groups, 8 items) and payments (3 schedule items)
- 1 amendment (ДС-001)

VERIFY:
- GET /api/contracts → 3 contracts
- GET /api/contracts/1 → full nested data matching alpha prototype
```

---

## Дополнения по PHASE_WORKFLOW.md

### Расширенные требования к тестам (TASK-B065)

Тесты являются обязательным шагом для завершения фазы.

**Файлы тестов:**
- `tests/ArchiCRM.Application.Tests/Services/ContractServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/AmendmentServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/AcceptanceActServiceTests.cs`
- `tests/ArchiCRM.Application.Tests/Services/TemplateCloneServiceTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/ContractControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/AmendmentControllerTests.cs`
- `tests/ArchiCRM.API.Tests/Controllers/AcceptanceActControllerTests.cs`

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

Минимум 9 тестов на каждый из сервисов: Contract, Amendment, AcceptanceAct. Итого минимум **27** unit-тестов + тесты TemplateCloneService.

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
