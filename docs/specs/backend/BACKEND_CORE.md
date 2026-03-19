# ArchiCRM — Backend: Core (стек, архитектура, API)

> **Version:** 2.0 | **Stack:** C# .NET 9, Dapper, PostgreSQL, Clean Architecture
> **Выделено из:** BACKEND_SPEC.md (секции 1–4)

## 1. Technology Stack

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| Runtime | **.NET** | 8.0 LTS | ASP.NET Core Web API |
| ORM | **Dapper** | ^2.1 | Micro-ORM, raw SQL, stored procedures |
| Database | **PostgreSQL** | 16.x | Primary database |
| Migrations | **FluentMigrator** | ^5.x | Database schema migrations |
| Auth | **JWT Bearer** | Built-in | Access + Refresh tokens |
| Validation | **FluentValidation** | ^11.x | Request validation |
| Mapping | **Mapster** | ^7.x | DTO ↔ Domain mapping |
| Logging | **Serilog** | ^3.x | Structured logging → Grafana Loki |
| Metrics | **Prometheus-net** | ^8.x | Metrics endpoint for Grafana |
| API Docs | **Swagger / Swashbuckle** | ^6.x | OpenAPI 3.0 spec |
| Testing | **xUnit** + **NSubstitute** + **FluentAssertions** | Latest | Unit + integration tests |
| Containerization | **Docker** | Latest | Dockerfile + docker-compose |

---

## 2. Clean Architecture (DDD) — Project Structure

```
ArchiCRM/
├── ArchiCRM.sln
│
├── src/
│   ├── ArchiCRM.Domain/                    # Layer 1: Domain (innermost)
│   │   ├── Entities/
│   │   │   ├── Objects/
│   │   │   │   ├── ObjectEntity.cs         # obj_object
│   │   │   │   ├── ObjectType.cs           # obj_ref_object_type
│   │   │   │   └── ObjectStatus.cs         # obj_ref_object_status
│   │   │   ├── Contracts/
│   │   │   │   ├── ContractEntity.cs       # cont_contract
│   │   │   │   ├── ContractType.cs         # cont_ref_contract_type
│   │   │   │   ├── ContractStatus.cs       # cont_ref_contract_status
│   │   │   │   ├── Amendment.cs            # cont_amendment
│   │   │   │   └── AcceptanceAct.cs        # cont_acceptance_act
│   │   │   ├── Counterparties/
│   │   │   │   ├── Organization.cs         # cpty_organization
│   │   │   │   ├── Person.cs               # cpty_person
│   │   │   │   └── OrgBankAccount.cs       # cpty_org_bank_account
│   │   │   ├── Execution/
│   │   │   │   ├── StageGroup.cs           # exec_stage_group
│   │   │   │   ├── StageItem.cs            # exec_stage_item
│   │   │   │   ├── Document.cs             # exec_document
│   │   │   │   └── DocumentVersion.cs      # exec_document_version
│   │   │   ├── Finance/
│   │   │   │   ├── ScheduleItem.cs         # fin_schedule_item
│   │   │   │   ├── Invoice.cs              # fin_invoice
│   │   │   │   └── Payment.cs              # fin_payment
│   │   │   ├── Tasks/
│   │   │   │   ├── TaskEntity.cs           # task_task
│   │   │   │   ├── TaskAssignee.cs         # task_assignee
│   │   │   │   ├── TaskComment.cs          # task_comment
│   │   │   │   └── Meeting.cs              # task_meeting
│   │   │   ├── Organization/
│   │   │   │   ├── Company.cs              # org_company
│   │   │   │   ├── Department.cs           # org_department
│   │   │   │   ├── Employee.cs             # org_employee
│   │   │   │   └── EmployeeSpecialization.cs
│   │   │   ├── Auth/
│   │   │   │   ├── UserAccount.cs          # auth_user_account
│   │   │   │   ├── Role.cs                 # auth_role
│   │   │   │   └── Permission.cs           # auth_permission
│   │   │   ├── Notifications/
│   │   │   │   ├── Notification.cs         # ntf_notification
│   │   │   │   ├── NotifTemplate.cs        # ntf_template
│   │   │   │   └── EmployeeChannel.cs      # ntf_employee_channel
│   │   │   └── Templates/
│   │   │       ├── ServiceTemplate.cs      # tmpl_service
│   │   │       ├── StageGroupTemplate.cs   # tmpl_stage_group
│   │   │       ├── StageItemTemplate.cs    # tmpl_stage_item
│   │   │       ├── RequiredDocTemplate.cs  # tmpl_required_doc
│   │   │       └── PaymentScheduleTemplate.cs # tmpl_payment_schedule
│   │   ├── ValueObjects/
│   │   │   ├── Money.cs                    # Amount + Currency
│   │   │   ├── DateRange.cs               # From + To
│   │   │   ├── GeoPoint.cs                # Lat + Lng
│   │   │   └── PhoneNumber.cs             # Validated phone
│   │   ├── Enums/
│   │   │   ├── CustomerType.cs            # Organization | Person
│   │   │   ├── AmountMode.cs              # Fixed | Percentage
│   │   │   └── OffsetReference.cs         # ContractStart | PreviousEnd | GroupStart
│   │   ├── Interfaces/
│   │   │   ├── IRepository.cs             # Generic CRUD interface
│   │   │   ├── IAuditableEntity.cs        # CreatedAt, UpdatedAt, CreatedBy
│   │   │   └── ISoftDeletable.cs          # IsDeleted, DeletedAt
│   │   └── Exceptions/
│   │       ├── DomainException.cs         # Base domain exception
│   │       ├── EntityNotFoundException.cs  # → 404
│   │       ├── ConflictException.cs       # → 409
│   │       ├── ValidationException.cs     # → 422
│   │       └── ForbiddenException.cs      # → 403
│   │
│   ├── ArchiCRM.Application/              # Layer 2: Application (use cases)
│   │   ├── Interfaces/
│   │   │   ├── IObjectService.cs
│   │   │   ├── IContractService.cs
│   │   │   ├── IFinanceService.cs
│   │   │   ├── ITaskService.cs
│   │   │   ├── IAuthService.cs
│   │   │   ├── INotificationService.cs
│   │   │   ├── IAuditService.cs
│   │   │   └── IFileStorageService.cs
│   │   ├── DTOs/
│   │   │   ├── Objects/
│   │   │   │   ├── ObjectCreateDto.cs
│   │   │   │   ├── ObjectUpdateDto.cs
│   │   │   │   ├── ObjectListDto.cs
│   │   │   │   └── ObjectDetailDto.cs
│   │   │   ├── Contracts/
│   │   │   │   ├── ContractCreateDto.cs   # Includes stages + payments
│   │   │   │   ├── ContractDetailDto.cs
│   │   │   │   └── ContractListDto.cs
│   │   │   ├── ... (same pattern per module)
│   │   │   └── Common/
│   │   │       ├── PagedRequest.cs        # Page, PageSize, Sort, Filter
│   │   │       ├── PagedResponse.cs       # Items, Total, Page
│   │   │       └── ErrorResponse.cs       # Code, Message, Errors{}
│   │   ├── Services/
│   │   │   ├── ObjectService.cs
│   │   │   ├── ContractService.cs         # Complex: clones templates
│   │   │   ├── FinanceService.cs          # Ledger-based balance calc
│   │   │   ├── TaskService.cs
│   │   │   ├── AuthService.cs             # JWT generation, refresh
│   │   │   ├── NotificationService.cs     # Event → channels → send
│   │   │   ├── AuditService.cs            # Write audit log entries
│   │   │   └── TemplateCloneService.cs    # Clone tmpl → exec + fin
│   │   ├── Validators/
│   │   │   ├── ObjectCreateValidator.cs
│   │   │   ├── ContractCreateValidator.cs
│   │   │   └── ... (FluentValidation per DTO)
│   │   └── Mappings/
│   │       └── MappingConfig.cs           # Mapster TypeAdapterConfig
│   │
│   ├── ArchiCRM.Infrastructure/           # Layer 3: Infrastructure
│   │   ├── Persistence/
│   │   │   ├── DapperContext.cs            # IDbConnection factory
│   │   │   ├── Repositories/
│   │   │   │   ├── ObjectRepository.cs
│   │   │   │   ├── ContractRepository.cs
│   │   │   │   ├── FinanceRepository.cs
│   │   │   │   ├── TaskRepository.cs
│   │   │   │   ├── EmployeeRepository.cs
│   │   │   │   ├── ReferenceRepository.cs  # Generic for all ref tables
│   │   │   │   ├── AuditRepository.cs
│   │   │   │   └── ... 
│   │   │   └── Migrations/
│   │   │       ├── M001_CreateAuthTables.cs
│   │   │       ├── M002_CreateOrgTables.cs
│   │   │       ├── M003_CreateRefTables.cs
│   │   │       ├── M004_CreateObjectTables.cs
│   │   │       ├── M005_CreateCounterpartyTables.cs
│   │   │       ├── M006_CreateTemplateTables.cs
│   │   │       ├── M007_CreateContractTables.cs
│   │   │       ├── M008_CreateExecutionTables.cs
│   │   │       ├── M009_CreateFinanceTables.cs
│   │   │       ├── M010_CreateTaskTables.cs
│   │   │       ├── M011_CreateNotificationTables.cs
│   │   │       ├── M012_CreateAuditTable.cs
│   │   │       └── M013_SeedReferenceData.cs
│   │   ├── Auth/
│   │   │   ├── JwtTokenGenerator.cs
│   │   │   └── PasswordHasher.cs          # BCrypt
│   │   ├── ExternalServices/
│   │   │   ├── EmailSender.cs             # SMTP
│   │   │   ├── TelegramSender.cs          # Bot API
│   │   │   ├── SmsSender.cs               # SMS gateway
│   │   │   └── FileStorageService.cs      # Local / S3
│   │   ├── Monitoring/
│   │   │   ├── SerilogConfig.cs           # Serilog → Loki sink
│   │   │   └── MetricsConfig.cs           # Prometheus metrics
│   │   └── DependencyInjection.cs         # IServiceCollection extensions
│   │
│   └── ArchiCRM.API/                      # Layer 4: Presentation (outermost)
│       ├── Program.cs                     # App builder + middleware
│       ├── appsettings.json
│       ├── Controllers/
│       │   ├── AuthController.cs          # POST /api/auth/login, /refresh, /logout
│       │   ├── ObjectsController.cs       # CRUD /api/objects
│       │   ├── ContractsController.cs     # CRUD /api/contracts
│       │   ├── CounterpartiesController.cs # /api/counterparties/orgs, /persons
│       │   ├── TemplatesController.cs     # CRUD /api/templates
│       │   ├── StagesController.cs        # /api/stages, /api/stages/{id}
│       │   ├── DocumentsController.cs     # /api/documents
│       │   ├── FinanceController.cs       # /api/invoices, /api/payments, /api/schedule
│       │   ├── TasksController.cs         # CRUD /api/tasks
│       │   ├── MeetingsController.cs      # CRUD /api/meetings
│       │   ├── EmployeesController.cs     # CRUD /api/employees
│       │   ├── NotificationsController.cs # /api/notifications, /api/notif-settings
│       │   ├── ReferencesController.cs    # Generic /api/refs/{tableName}
│       │   ├── AuditController.cs         # GET /api/audit (read-only)
│       │   ├── ProfileController.cs       # GET/PUT /api/profile, POST /api/profile/avatar
│       │   └── DashboardController.cs     # GET /api/dashboard/{widget}
│       ├── Middleware/
│       │   ├── ExceptionMiddleware.cs     # Global error handler
│       │   ├── AuditMiddleware.cs         # Auto-log CUD operations
│       │   └── RequestLoggingMiddleware.cs # Log all requests to Serilog
│       ├── Filters/
│       │   ├── ValidationFilter.cs        # Auto-validate DTOs
│       │   └── PermissionFilter.cs        # [RequirePermission("objects.create")]
│       └── Dockerfile
│
├── tests/
│   ├── ArchiCRM.Domain.Tests/
│   │   ├── Entities/
│   │   └── ValueObjects/
│   ├── ArchiCRM.Application.Tests/
│   │   ├── Services/
│   │   └── Validators/
│   └── ArchiCRM.API.Tests/
│       ├── Controllers/
│       └── Integration/
│
└── docker-compose.yml                     # API + PostgreSQL + Grafana + Loki + Prometheus
```

---

## 3. Error Handling

### 3.1 Exception Middleware

```csharp
// Middleware/ExceptionMiddleware.cs
public class ExceptionMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        try { await next(context); }
        catch (Exception ex)
        {
            var (statusCode, response) = ex switch
            {
                FluentValidation.ValidationException ve => 
                    (400, new ErrorResponse("VALIDATION_ERROR", "Ошибка валидации", 
                        ve.Errors.GroupBy(e => e.PropertyName)
                          .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()))),
                        
                EntityNotFoundException enf => 
                    (404, new ErrorResponse("NOT_FOUND", enf.Message)),
                    
                ForbiddenException fe => 
                    (403, new ErrorResponse("FORBIDDEN", fe.Message)),
                    
                ConflictException ce => 
                    (409, new ErrorResponse("CONFLICT", ce.Message)),
                    
                DomainException de => 
                    (422, new ErrorResponse("BUSINESS_ERROR", de.Message)),
                    
                _ => (500, new ErrorResponse("INTERNAL_ERROR", "Внутренняя ошибка сервера"))
            };
            
            if (statusCode == 500) _logger.LogError(ex, "Unhandled exception");
            
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(response);
        }
    }
}
```

### 3.2 Error Response Format

```json
{
  "code": "VALIDATION_ERROR",
  "message": "Ошибка валидации",
  "errors": {
    "name": ["Обязательное поле"],
    "totalAmount": ["Должно быть больше 0"],
    "customerId": ["Контрагент не найден"]
  },
  "traceId": "00-abc123-def456-01"
}
```

### 3.3 HTTP Status Code Usage

| Code | When | Exception Class |
|------|------|----------------|
| 200 | Successful GET, PUT | — |
| 201 | Successful POST (create) | — |
| 204 | Successful DELETE | — |
| 400 | Invalid request format, validation | `FluentValidation.ValidationException` |
| 401 | Missing/expired token | JWT middleware auto |
| 403 | Insufficient permissions | `ForbiddenException` |
| 404 | Entity not found | `EntityNotFoundException` |
| 409 | Concurrent modification, duplicate | `ConflictException` |
| 422 | Business rule violation | `DomainException` |
| 500 | Unhandled exception | Any other |

---

## 4. API Endpoints

### 4.1 Auth

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | Login → { accessToken, refreshToken } |
| POST | `/api/auth/refresh` | Refresh token |
| POST | `/api/auth/logout` | Revoke refresh token |
| GET | `/api/auth/me` | Current user info |

### 4.2 CRUD Resources (standard pattern)

Each resource follows:

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/{resource}` | List (paged, filtered, sorted) |
| GET | `/api/{resource}/{id}` | Get by ID |
| POST | `/api/{resource}` | Create |
| PUT | `/api/{resource}/{id}` | Update |
| DELETE | `/api/{resource}/{id}` | Soft delete |

Resources: `objects`, `contracts`, `counterparties/orgs`, `counterparties/persons`, `templates`, `stages`, `documents`, `invoices`, `payments`, `tasks`, `meetings`, `employees`, `departments`, `users`, `roles`

### 4.3 Batch/Bulk Update Endpoints

Для матриц и массовых обновлений используется паттерн **PATCH с delta** — клиент отправляет только изменённые записи, а не полный массив данных.

**Принцип:** Receive changes array → Validate → Apply transactionally → Return affected count

| Method | Endpoint | Description |
|--------|----------|-------------|
| PATCH | `/api/roles/permissions` | Обновить связи роль-право (delta) |
| PATCH | `/api/schedule-items/bulk` | Массовое обновление графика платежей |
| PATCH | `/api/stages/bulk` | Массовое обновление этапов |

**Request format (роли-права):**
```json
{
  "changes": [
    { "roleCode": "manager", "permissionCode": "finance.approve", "granted": true },
    { "roleCode": "architect", "permissionCode": "objects.delete", "granted": false }
  ]
}
```

**Response format:**
```json
{
  "affected": 2,
  "errors": []
}
```

**Implementation pattern:**
```csharp
[HttpPatch("permissions")]
[RequirePermission("roles.update")]
public async Task<IActionResult> UpdatePermissions([FromBody] BulkPermissionUpdateDto dto)
{
    var affected = 0;
    using var transaction = await _context.BeginTransactionAsync();

    foreach (var change in dto.Changes)
    {
        if (change.Granted)
            affected += await _repo.AddRolePermission(change.RoleCode, change.PermissionCode);
        else
            affected += await _repo.RemoveRolePermission(change.RoleCode, change.PermissionCode);
    }

    await transaction.CommitAsync();
    return Ok(new { affected });
}
```

**Важно:**
- Клиент отслеживает initial state и отправляет только diff
- Сервер применяет изменения в одной транзакции
- При ошибке валидации одного элемента — вся операция откатывается
- Возвращается количество затронутых записей

### 4.4 Special Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/contracts` | Create contract (clones template → stages + payments) |
| POST | `/api/contracts/{id}/amendments` | Create amendment |
| POST | `/api/contracts/{id}/acceptance-acts` | Create acceptance act |
| POST | `/api/invoices` | Create invoice for schedule item |
| POST | `/api/payments` | Register payment against invoice |
| GET | `/api/dashboard/overview` | Aggregated dashboard data |
| GET | `/api/dashboard/finance` | Financial summary |
| GET | `/api/dashboard/workload` | Employee workload |
| GET | `/api/refs/{tableName}` | Generic reference table CRUD |
| GET | `/api/profile` | Current employee profile |
| PUT | `/api/profile` | Update own profile |
| POST | `/api/profile/avatar` | Upload avatar (multipart) |
| PUT | `/api/profile/password` | Change password |
| GET | `/api/notifications` | Current user notifications |
| PUT | `/api/notifications/read-all` | Mark all as read |
| GET | `/api/audit` | Audit log (admin only) |

---

