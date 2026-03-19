# Backend Testing Specification — ArchiCRM

> Версия: 1.0 | Дата: 2026-03-17 | Покрытие: Фазы 00–03

---

## 1. Стратегия тестирования

### 1.1 Пирамида тестов

| Уровень | Доля | Проект | Назначение |
|---------|------|--------|------------|
| Domain | 30% | ArchiCRM.Domain.Tests | Entities, Value Objects, Exceptions |
| Application (Services + Validators) | 55% | ArchiCRM.Application.Tests | Services, Validators, бизнес-логика |
| API Integration | 15% | ArchiCRM.API.Tests | Controllers, Middleware, Filters, HTTP pipeline |

### 1.2 Целевые метрики покрытия

| Категория | Целевое покрытие |
|-----------|-----------------|
| Domain (Entities, Exceptions) | ≥ 90% |
| Application — Validators | 100% |
| Application — Services | ≥ 80% |
| API — Controllers | ≥ 70% |
| API — Middleware | ≥ 70% |

### 1.3 Стек

- **Фреймворк:** xUnit 2.9.x
- **Моки:** NSubstitute 5.3.x
- **Ассерты:** FluentAssertions 8.8.x
- **Покрытие:** coverlet.collector 6.0.x
- **API тесты:** Microsoft.AspNetCore.Mvc.Testing 9.0.x (WebApplicationFactory)

---

## 2. Инфраструктура тестирования

### 2.1 Тестовые проекты (существующие)

```
tests/
├── ArchiCRM.Domain.Tests/          # → Domain entities, exceptions
│   └── ArchiCRM.Domain.Tests.csproj
├── ArchiCRM.Application.Tests/     # → Services, validators
│   └── ArchiCRM.Application.Tests.csproj
└── ArchiCRM.API.Tests/             # → Controllers, middleware (WebApplicationFactory)
    └── ArchiCRM.API.Tests.csproj
```

### 2.2 Базовые классы и хелперы

#### `tests/ArchiCRM.Domain.Tests/TestBase.cs`

```csharp
public abstract class TestBase
{
    protected static int NextId() => Interlocked.Increment(ref _idCounter);
    private static int _idCounter;
}
```

#### `tests/ArchiCRM.Application.Tests/ServiceTestBase.cs`

```csharp
using NSubstitute;
using FluentAssertions;

public abstract class ServiceTestBase<TService> where TService : class
{
    protected TService Sut { get; set; } = default!;
    protected const int TenantId = 1;
    protected const int UserId = 1;

    /// Создаёт мок интерфейса
    protected static T Mock<T>() where T : class => Substitute.For<T>();
}
```

#### `tests/ArchiCRM.API.Tests/CustomWebApplicationFactory.cs`

```csharp
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    // Моки сервисов — устанавливаются тестами
    public IAuthService AuthServiceMock { get; } = Substitute.For<IAuthService>();
    public IUserService UserServiceMock { get; } = Substitute.For<IUserService>();
    public IRoleService RoleServiceMock { get; } = Substitute.For<IRoleService>();
    public ICompanyService CompanyServiceMock { get; } = Substitute.For<ICompanyService>();
    public IDepartmentService DepartmentServiceMock { get; } = Substitute.For<IDepartmentService>();
    public IEmployeeService EmployeeServiceMock { get; } = Substitute.For<IEmployeeService>();
    public IReferenceService ReferenceServiceMock { get; } = Substitute.For<IReferenceService>();
    public IProfileService ProfileServiceMock { get; } = Substitute.For<IProfileService>();
    public IAuditService AuditServiceMock { get; } = Substitute.For<IAuditService>();
    public ITemplateService TemplateServiceMock { get; } = Substitute.For<ITemplateService>();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Замена реальных сервисов на моки
            services.AddSingleton(AuthServiceMock);
            services.AddSingleton(UserServiceMock);
            services.AddSingleton(RoleServiceMock);
            services.AddSingleton(CompanyServiceMock);
            services.AddSingleton(DepartmentServiceMock);
            services.AddSingleton(EmployeeServiceMock);
            services.AddSingleton(ReferenceServiceMock);
            services.AddSingleton(ProfileServiceMock);
            services.AddSingleton(AuditServiceMock);
            services.AddSingleton(TemplateServiceMock);

            // Фейковая аутентификация
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });
        });
    }
}
```

#### `tests/ArchiCRM.API.Tests/TestAuthHandler.cs`

```csharp
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public static int TestUserId { get; set; } = 1;
    public static string TestLogin { get; set; } = "admin";
    public static string[] TestRoles { get; set; } = ["admin"];
    public static string[] TestPermissions { get; set; } = [
        "users.read", "users.create", "users.update", "users.delete",
        "employees.read", "employees.create", "employees.update", "employees.delete",
        "templates.read", "templates.create", "templates.update", "templates.delete"
    ];
    public static bool IsAuthenticated { get; set; } = true;

    public TestAuthHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : base(options, logger, encoder) { }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!IsAuthenticated)
            return Task.FromResult(AuthenticateResult.Fail("Not authenticated"));

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, TestUserId.ToString()),
            new(ClaimTypes.Name, TestLogin),
        };
        claims.AddRange(TestRoles.Select(r => new Claim(ClaimTypes.Role, r)));
        claims.AddRange(TestPermissions.Select(p => new Claim("permission", p)));

        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "Test");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}
```

#### `tests/ArchiCRM.Application.Tests/TestDataBuilders/`

**UserAccountBuilder.cs:**
```csharp
public class UserAccountBuilder
{
    private int _id = 1;
    private int _tenantId = 1;
    private string _login = "testuser";
    private string _passwordHash = "$2a$12$hashed";
    private string? _email = "test@example.com";
    private bool _isActive = true;
    private string? _refreshToken;
    private DateTime? _refreshTokenExpires;
    private List<Role> _roles = [];

    public UserAccountBuilder WithId(int id) { _id = id; return this; }
    public UserAccountBuilder WithLogin(string login) { _login = login; return this; }
    public UserAccountBuilder WithPasswordHash(string hash) { _passwordHash = hash; return this; }
    public UserAccountBuilder WithEmail(string? email) { _email = email; return this; }
    public UserAccountBuilder IsActive(bool active) { _isActive = active; return this; }
    public UserAccountBuilder WithRefreshToken(string token, DateTime expires)
    {
        _refreshToken = token; _refreshTokenExpires = expires; return this;
    }
    public UserAccountBuilder WithRoles(params Role[] roles) { _roles = [..roles]; return this; }

    public UserAccount Build() => new()
    {
        Id = _id, TenantId = _tenantId, Login = _login,
        PasswordHash = _passwordHash, Email = _email,
        IsActive = _isActive, RefreshToken = _refreshToken,
        RefreshTokenExpires = _refreshTokenExpires,
        Roles = _roles,
        CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };
}
```

**EmployeeBuilder.cs:**
```csharp
public class EmployeeBuilder
{
    private int _id = 1;
    private int _tenantId = 1;
    private int _companyId = 1;
    private string _lastName = "Иванов";
    private string _firstName = "Пётр";
    private string _middleName = "Сергеевич";
    private int _positionId = 1;
    private int? _departmentId = 1;
    private int? _userAccountId;
    private bool _isActive = true;
    private DateTime _hireDate = new(2024, 1, 15);

    public EmployeeBuilder WithId(int id) { _id = id; return this; }
    public EmployeeBuilder WithName(string last, string first, string middle)
    {
        _lastName = last; _firstName = first; _middleName = middle; return this;
    }
    public EmployeeBuilder WithUserAccountId(int? id) { _userAccountId = id; return this; }
    public EmployeeBuilder WithDepartmentId(int? id) { _departmentId = id; return this; }
    public EmployeeBuilder IsActive(bool active) { _isActive = active; return this; }
    public EmployeeBuilder WithDismissDate(DateTime? date) { _dismissDate = date; return this; }
    private DateTime? _dismissDate;

    public Employee Build() => new()
    {
        Id = _id, TenantId = _tenantId, CompanyId = _companyId,
        LastName = _lastName, FirstName = _firstName, MiddleName = _middleName,
        PositionId = _positionId, DepartmentId = _departmentId,
        UserAccountId = _userAccountId, IsActive = _isActive,
        HireDate = _hireDate, DismissDate = _dismissDate,
        Phone = "+996555000001", Email = "test@example.com",
        CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };
}
```

**RoleBuilder.cs:**
```csharp
public class RoleBuilder
{
    private int _id = 1;
    private string _name = "Администратор";
    private string _code = "admin";
    private bool _isSystem = true;
    private bool _isActive = true;
    private List<Permission> _permissions = [];

    public RoleBuilder WithId(int id) { _id = id; return this; }
    public RoleBuilder WithCode(string code) { _code = code; return this; }
    public RoleBuilder WithName(string name) { _name = name; return this; }
    public RoleBuilder IsSystem(bool system) { _isSystem = system; return this; }
    public RoleBuilder WithPermissions(params Permission[] perms) { _permissions = [..perms]; return this; }

    public Role Build() => new()
    {
        Id = _id, TenantId = 1, Name = _name, Code = _code,
        IsSystem = _isSystem, IsActive = _isActive,
        Permissions = _permissions,
        CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };
}
```

**ServiceTemplateBuilder.cs:**
```csharp
public class ServiceTemplateBuilder
{
    private int _id = 1;
    private string _name = "Тестовый шаблон";
    private string _code = "test_template";
    private int _contractTypeId = 1;
    private bool _isActive = true;

    public ServiceTemplateBuilder WithId(int id) { _id = id; return this; }
    public ServiceTemplateBuilder WithName(string name) { _name = name; return this; }
    public ServiceTemplateBuilder WithCode(string code) { _code = code; return this; }
    public ServiceTemplateBuilder IsActive(bool active) { _isActive = active; return this; }

    public ServiceTemplate Build() => new()
    {
        Id = _id, TenantId = 1, Name = _name, Code = _code,
        ContractTypeId = _contractTypeId, Description = "",
        IsActive = _isActive, SortOrder = 0,
        CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow,
    };
}
```

---

## 3. Конвенции

### 3.1 Именование

- **Файлы:** `<ClassName>Tests.cs` (e.g., `AuthServiceTests.cs`)
- **Тесты:** `MethodName_Scenario_ExpectedResult` (e.g., `Login_ValidCredentials_ReturnsTokenResponse`)
- **Классы:** `public class <ClassName>Tests` (один тестовый класс на один production-класс)

### 3.2 Структура каталогов

```
tests/
├── ArchiCRM.Domain.Tests/
│   ├── TestBase.cs
│   └── Entities/
│       ├── Auth/
│       │   ├── UserAccountTests.cs
│       │   ├── RoleTests.cs
│       │   └── PermissionTests.cs
│       ├── Organization/
│       │   ├── CompanyTests.cs
│       │   ├── DepartmentTests.cs
│       │   └── EmployeeTests.cs
│       ├── Templates/
│       │   └── ServiceTemplateTests.cs
│       └── Exceptions/
│           ├── EntityNotFoundExceptionTests.cs
│           └── DomainExceptionTests.cs
│
├── ArchiCRM.Application.Tests/
│   ├── ServiceTestBase.cs
│   ├── TestDataBuilders/
│   │   ├── UserAccountBuilder.cs
│   │   ├── EmployeeBuilder.cs
│   │   ├── RoleBuilder.cs
│   │   └── ServiceTemplateBuilder.cs
│   ├── Validators/
│   │   ├── LoginValidatorTests.cs
│   │   ├── UserCreateValidatorTests.cs
│   │   ├── ChangePasswordValidatorTests.cs
│   │   ├── CompanyUpdateValidatorTests.cs
│   │   ├── DepartmentCreateValidatorTests.cs
│   │   ├── EmployeeCreateValidatorTests.cs
│   │   └── TemplateSaveValidatorTests.cs
│   └── Services/
│       ├── AuthServiceTests.cs
│       ├── UserServiceTests.cs
│       ├── RoleServiceTests.cs
│       ├── CompanyServiceTests.cs
│       ├── DepartmentServiceTests.cs
│       ├── EmployeeServiceTests.cs
│       ├── ProfileServiceTests.cs
│       ├── ReferenceServiceTests.cs
│       ├── AuditServiceTests.cs
│       └── TemplateServiceTests.cs
│
└── ArchiCRM.API.Tests/
    ├── CustomWebApplicationFactory.cs
    ├── TestAuthHandler.cs
    └── Controllers/
        ├── AuthControllerTests.cs
        ├── UsersControllerTests.cs
        ├── RolesControllerTests.cs
        ├── CompanyControllerTests.cs
        ├── DepartmentsControllerTests.cs
        ├── EmployeesControllerTests.cs
        ├── ReferencesControllerTests.cs
        ├── ProfileControllerTests.cs
        ├── TemplatesControllerTests.cs
        └── AuditControllerTests.cs
```

### 3.3 Паттерны

**AAA (Arrange → Act → Assert):**
```csharp
[Fact]
public async Task Login_ValidCredentials_ReturnsTokenResponse()
{
    // Arrange
    var dto = new LoginDto { Login = "admin", Password = "admin123" };
    _authRepo.GetByLogin("admin", TenantId).Returns(new UserAccountBuilder().Build());
    _passwordHasher.Verify("admin123", Arg.Any<string>()).Returns(true);
    _jwtGenerator.GenerateAccessToken(Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string[]>(), Arg.Any<string[]>())
        .Returns(("jwt-token", 900));

    // Act
    var result = await Sut.Login(dto);

    // Assert
    result.AccessToken.Should().Be("jwt-token");
    result.RefreshToken.Should().NotBeNullOrEmpty();
    result.User.Login.Should().Be("admin");
}
```

**NSubstitute — настройка и проверка:**
```csharp
// Настройка возвращаемого значения
_repo.GetById(1, TenantId).Returns(someEntity);

// Проверка вызова
await _repo.Received(1).Delete(1, TenantId);

// Проверка отсутствия вызова
await _repo.DidNotReceive().Delete(Arg.Any<int>(), Arg.Any<int>());
```

**FluentAssertions — ассерты:**
```csharp
result.Should().NotBeNull();
result.Items.Should().HaveCount(3);
result.Total.Should().Be(10);
action.Should().ThrowAsync<EntityNotFoundException>();
action.Should().ThrowAsync<DomainException>().WithMessage("*CONFLICT*");
```

**Один логический assert per test:**
```csharp
// Допустимо: несколько .Should() проверяющих один результат
result.Id.Should().Be(1);
result.Name.Should().Be("Test");
result.IsActive.Should().BeTrue();

// Недопустимо: разные действия в одном тесте
```

### 3.4 Мокирование зависимостей

- Сервисы — мокируются через NSubstitute в `ServiceTestBase`
- Repositories — мокируются для service-тестов (никогда не тестируем реальную БД в unit-тестах)
- `IPasswordHasher`, `IJwtTokenGenerator` — мокируются для AuthService
- `IFileStorageService` — мокируется для ProfileService, CompanyService
- `IValidator<T>` — мокируется в service-тестах (валидаторы тестируются отдельно)

---

## 4. Тест-спеки для фаз 00–03

---

### 4.1 Domain Tests

#### `tests/ArchiCRM.Domain.Tests/Entities/Auth/UserAccountTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `Constructor_DefaultValues_IsActiveTrue` — IsActive по умолчанию true |
| 2 | `Constructor_DefaultValues_RolesEmptyList` — Roles инициализируется как пустой List |
| 3 | `Properties_SetValues_AllPropertiesAccessible` — все свойства устанавливаются и читаются |
| 4 | `IAuditableEntity_Implementation_HasAuditFields` — реализует IAuditableEntity (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy) |
| 5 | `RefreshToken_SetAndGet_Nullable` — RefreshToken может быть null |
| 6 | `RefreshTokenExpires_SetAndGet_Nullable` — RefreshTokenExpires может быть null |
| 7 | `Email_SetAndGet_Nullable` — Email может быть null |
| 8 | `TenantId_Required_MustBeSet` — TenantId устанавливается |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.Domain.Tests/Entities/Auth/RoleTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `Constructor_DefaultValues_PermissionsEmptyList` |
| 2 | `Properties_SetValues_AllPropertiesAccessible` |
| 3 | `IsSystem_Default_False` |
| 4 | `Code_KnownValues_AdminManagerArchitectOfficeSales` |

**Итого: 4 кейса**

#### `tests/ArchiCRM.Domain.Tests/Entities/Auth/PermissionTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `Properties_SetValues_AllPropertiesAccessible` |
| 2 | `Code_Pattern_ResourceDotAction` — Code format: `"resource.action"` |
| 3 | `Resource_And_Action_ExtractedFromCode` — Resource и Action соответствуют частям Code |
| 4 | `Description_Nullable` |

**Итого: 4 кейса**

#### `tests/ArchiCRM.Domain.Tests/Entities/Organization/CompanyTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `Properties_SetValues_AllPropertiesAccessible` |
| 2 | `IAuditableEntity_Implementation_HasAuditFields` |
| 3 | `LegalFormId_Nullable_CanBeNull` |
| 4 | `HeadOfOrgId_Nullable_CanBeNull` |
| 5 | `ShortName_Nullable_CanBeNull` |
| 6 | `IsActive_Default_True` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Domain.Tests/Entities/Organization/DepartmentTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `Properties_SetValues_AllPropertiesAccessible` |
| 2 | `IAuditableEntity_Implementation_HasAuditFields` |
| 3 | `ParentId_Nullable_SupportsHierarchy` |
| 4 | `HeadEmployeeId_Nullable_CanBeNull` |
| 5 | `Code_Required_IsString` |
| 6 | `CompanyId_Required_MustBeSet` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Domain.Tests/Entities/Organization/EmployeeTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `FullName_Computed_ReturnsLastFirstMiddle` — "Иванов Пётр Сергеевич" |
| 2 | `FullName_NoMiddleName_ReturnsLastFirst` — "Иванов Пётр" (если middleName пустое) |
| 3 | `Properties_SetValues_AllPropertiesAccessible` |
| 4 | `IAuditableEntity_Implementation_HasAuditFields` |
| 5 | `IsActive_Default_True` |
| 6 | `DismissDate_Nullable_CanBeNull` — поле `DismissDate`, НЕ `FireDate` |
| 7 | `UserAccountId_Nullable_ReverseLink` — связь Employee → UserAccount |
| 8 | `DepartmentId_Nullable_CanBeNull` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.Domain.Tests/Entities/Templates/ServiceTemplateTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `ServiceTemplate_Properties_AllAccessible` |
| 2 | `StageGroup_Properties_AllAccessible` |
| 3 | `StageItem_OffsetReference_DefaultContractStart` |
| 4 | `RequiredDoc_Properties_AuthorityIdNullable` |
| 5 | `PaymentScheduleItem_TriggerFields_Nullable` |

**Итого: 5 кейсов**

#### `tests/ArchiCRM.Domain.Tests/Entities/Exceptions/DomainExceptionTests.cs`

| # | Тест-кейс |
|---|-----------|
| 1 | `DomainException_DefaultCode_BusinessError` |
| 2 | `DomainException_CustomCode_Preserved` |
| 3 | `EntityNotFoundException_Code_NotFound` |
| 4 | `EntityNotFoundException_Message_ContainsEntityNameAndId` — "... с ID=N не найден" |
| 5 | `ConflictException_Code_Conflict` |
| 6 | `ForbiddenException_Code_Forbidden` |
| 7 | `ForbiddenException_DefaultMessage_НетПравДоступа` |

**Итого: 7 кейсов**

---

### 4.2 Application Tests — Validators

#### `tests/ArchiCRM.Application.Tests/Validators/LoginValidatorTests.cs` → (`Validators/LoginValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Login_Empty_ValidationFails` |
| 2 | `Login_Null_ValidationFails` |
| 3 | `Login_Valid_ValidationPasses` |
| 4 | `Password_Empty_ValidationFails` |
| 5 | `Password_Null_ValidationFails` |
| 6 | `Password_Valid_ValidationPasses` |
| 7 | `AllFieldsValid_ValidationPasses` |
| 8 | `AllFieldsEmpty_MultipleErrors` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/UserCreateValidatorTests.cs` → (`Validators/UserCreateValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Login_Empty_ValidationFails` |
| 2 | `Login_TooLong_ValidationFails` (> 100) |
| 3 | `Login_Valid_ValidationPasses` |
| 4 | `Password_Empty_ValidationFails` |
| 5 | `Password_TooShort_ValidationFails` (< 8) |
| 6 | `Password_Valid_ValidationPasses` |
| 7 | `Email_InvalidFormat_ValidationFails` |
| 8 | `Email_Valid_ValidationPasses` |
| 9 | `Email_Empty_ValidationPasses` (не обязательное) |
| 10 | `Roles_Empty_ValidationFails` (минимум 1 роль) |

**Итого: 10 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/ChangePasswordValidatorTests.cs` → (`Validators/ChangePasswordValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `CurrentPassword_Empty_ValidationFails` |
| 2 | `NewPassword_Empty_ValidationFails` |
| 3 | `NewPassword_TooShort_ValidationFails` (< 8) |
| 4 | `NewPassword_NoDigit_ValidationFails` |
| 5 | `NewPassword_NoLetter_ValidationFails` |
| 6 | `NewPassword_Valid_ValidationPasses` ("Test1234") |
| 7 | `ConfirmPassword_NotEqual_ValidationFails` |
| 8 | `AllFieldsValid_ValidationPasses` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/CompanyUpdateValidatorTests.cs` → (`Validators/CompanyUpdateValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Name_Empty_ValidationFails` |
| 2 | `Name_TooLong_ValidationFails` (> 255) |
| 3 | `Name_Valid_ValidationPasses` |
| 4 | `Inn_InvalidFormat_ValidationFails` (не 14 цифр) |
| 5 | `Inn_Valid14Digits_ValidationPasses` |
| 6 | `Inn_Empty_ValidationPasses` (не обязательное) |
| 7 | `Email_InvalidFormat_ValidationFails` |
| 8 | `BankAccounts_BankNameEmpty_ValidationFails` |
| 9 | `BankAccounts_AccountEmpty_ValidationFails` |
| 10 | `BankAccounts_MultiplePrimary_ValidationFails` (> 1 isPrimary) |

**Итого: 10 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/DepartmentCreateValidatorTests.cs` → (`Validators/DepartmentCreateValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Name_Empty_ValidationFails` |
| 2 | `Name_TooLong_ValidationFails` (> 255) |
| 3 | `Name_Valid_ValidationPasses` |
| 4 | `DepartmentUpdateValidator_Name_Empty_ValidationFails` |
| 5 | `DepartmentUpdateValidator_Name_TooLong_ValidationFails` |
| 6 | `DepartmentUpdateValidator_Name_Valid_ValidationPasses` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/EmployeeCreateValidatorTests.cs` → (`Validators/EmployeeCreateValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `FirstName_Empty_ValidationFails` |
| 2 | `FirstName_TooLong_ValidationFails` (> 255) |
| 3 | `LastName_Empty_ValidationFails` |
| 4 | `LastName_TooLong_ValidationFails` |
| 5 | `Email_InvalidFormat_ValidationFails` |
| 6 | `Email_Valid_ValidationPasses` |
| 7 | `Email_Empty_ValidationPasses` (не обязательное) |
| 8 | `PositionId_Zero_ValidationFails` (GreaterThan(0)) |
| 9 | `PositionId_Positive_ValidationPasses` |
| 10 | `EmployeeUpdateValidator_SameRules_Apply` |

**Итого: 10 кейсов**

#### `tests/ArchiCRM.Application.Tests/Validators/TemplateSaveValidatorTests.cs` → (`Validators/TemplateSaveValidator.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Name_Empty_ValidationFails` |
| 2 | `Name_TooLong_ValidationFails` (> 255) |
| 3 | `Code_Empty_ValidationFails` |
| 4 | `Code_InvalidFormat_ValidationFails` (не `^[a-z0-9_]+$`) |
| 5 | `Code_Valid_ValidationPasses` ("my_template_01") |
| 6 | `ContractTypeId_Zero_ValidationFails` |
| 7 | `SortOrder_Negative_ValidationFails` |
| 8 | `StageGroup_Name_Empty_ValidationFails` |
| 9 | `StageItem_Name_Empty_ValidationFails` |
| 10 | `StageItem_Code_Empty_ValidationFails` |
| 11 | `StageItem_PlannedDurationDays_Zero_ValidationFails` |
| 12 | `StageItem_OffsetDays_Negative_ValidationFails` |
| 13 | `StageItem_OffsetReference_Invalid_ValidationFails` (не из ["contract_start", "previous_item", "group_start"]) |
| 14 | `StageItem_SpecializationId_Zero_ValidationFails` |
| 15 | `RequiredDoc_DocName_Empty_ValidationFails` |
| 16 | `RequiredDoc_DocTypeId_Zero_ValidationFails` |
| 17 | `RequiredDoc_DocPurposeId_Zero_ValidationFails` |
| 18 | `PaymentSchedule_ItemTypeId_Zero_ValidationFails` |
| 19 | `PaymentSchedule_AmountModeId_Zero_ValidationFails` |
| 20 | `PaymentSchedule_AmountValue_Zero_ValidationFails` |
| 21 | `PaymentSchedule_PaymentTermDays_Zero_ValidationFails` |
| 22 | `AllFieldsValid_CompleteTemplate_ValidationPasses` |

**Итого: 22 кейса**

---

### 4.3 Application Tests — Services

#### `tests/ArchiCRM.Application.Tests/Services/AuthServiceTests.cs` → (`Services/AuthService.cs`)

Зависимости для мокирования: `IAuthRepository`, `IJwtTokenGenerator`, `IPasswordHasher`

| # | Тест-кейс |
|---|-----------|
| 1 | `Login_ValidCredentials_ReturnsTokenResponse` |
| 2 | `Login_UserNotFound_ThrowsDomainException_INVALID_CREDENTIALS` |
| 3 | `Login_WrongPassword_ThrowsDomainException_INVALID_CREDENTIALS` |
| 4 | `Login_InactiveUser_ThrowsDomainException_USER_DISABLED` |
| 5 | `Login_UpdatesLastLogin_Called` |
| 6 | `Login_GeneratesRefreshToken_64ByteBase64` |
| 7 | `Login_SetsRefreshTokenExpiry_7Days` |
| 8 | `Login_WithLinkedEmployee_ReturnsEmployeeInfo` |
| 9 | `Login_WithoutEmployee_ReturnsNullEmployeeInfo` |
| 10 | `Refresh_ValidToken_ReturnsNewTokens` |
| 11 | `Refresh_ExpiredToken_ThrowsDomainException_TOKEN_EXPIRED` |
| 12 | `Refresh_InvalidToken_ThrowsDomainException` |
| 13 | `Logout_ValidUser_ClearsRefreshToken` |
| 14 | `GetCurrentUser_ValidId_ReturnsUserDetailDto` |
| 15 | `GetCurrentUser_NotFound_ThrowsEntityNotFoundException` |

**Итого: 15 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/UserServiceTests.cs` → (`Services/UserService.cs`)

Зависимости: `IUserRepository`, `IAuthRepository`, `IPasswordHasher`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetList_ValidRequest_ReturnsPagedResponse` |
| 2 | `GetById_Exists_ReturnsUserDetailDto` |
| 3 | `GetById_NotFound_ThrowsEntityNotFoundException` |
| 4 | `Create_ValidData_CreatesUserAndReturnsDto` |
| 5 | `Create_DuplicateLogin_ThrowsConflictException` |
| 6 | `Create_HashesPassword_CallsPasswordHasher` |
| 7 | `Create_AssignsRolesByCodes_CallsSetRoles` |
| 8 | `Create_BindsEmployee_WhenEmployeeIdProvided` |
| 9 | `Update_ValidData_UpdatesUser` |
| 10 | `Update_NotFound_ThrowsEntityNotFoundException` |
| 11 | `Update_DuplicateLogin_ThrowsConflictException` |
| 12 | `Delete_Exists_DeactivatesUser` |

**Итого: 12 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/RoleServiceTests.cs` → (`Services/RoleService.cs`)

Зависимости: `IRoleRepository`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetAll_ReturnsListOfRoleDtos` |
| 2 | `GetAll_MapsCodeToName_NameToLabel` |
| 3 | `GetById_Exists_ReturnsRoleDto` |
| 4 | `GetById_NotFound_ThrowsEntityNotFoundException` |
| 5 | `GetAllPermissions_ReturnsPermissionDtos` |
| 6 | `UpdatePermissions_ValidData_CallsSetPermissions` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/CompanyServiceTests.cs` → (`Services/CompanyService.cs`)

Зависимости: `ICompanyRepository`, `IFileStorageService`

| # | Тест-кейс |
|---|-----------|
| 1 | `Get_ExistingCompany_ReturnsCompanyDetailDto` |
| 2 | `Get_NoCompanyForTenant_ThrowsEntityNotFoundException` |
| 3 | `Update_ValidData_UpdatesCompanyAndBankAccounts` |
| 4 | `Update_CallsUpdateBankAccounts` |
| 5 | `UploadLogo_ValidFile_SavesAndReturnsUrl` |
| 6 | `UploadLogo_CallsFileStorageService` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/DepartmentServiceTests.cs` → (`Services/DepartmentService.cs`)

Зависимости: `IDepartmentRepository`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetTree_ReturnsFlatListBuiltIntoTree` |
| 2 | `GetTree_BuildsTree_ParentChildRelationships` |
| 3 | `GetTree_RootNodes_HaveNullParentId` |
| 4 | `GetFlatList_ReturnsFlatDtos` |
| 5 | `Create_ValidData_ReturnsDepartmentFlatDto` |
| 6 | `Create_DuplicateName_SameParent_ThrowsConflictException` |
| 7 | `Create_DuplicateCode_ThrowsConflictException` |
| 8 | `Update_ValidData_ReturnsUpdatedDto` |
| 9 | `Update_NotFound_ThrowsEntityNotFoundException` |
| 10 | `Delete_NoChildren_NoEmployees_Deletes` |
| 11 | `Delete_HasChildren_ThrowsConflictException` |
| 12 | `Delete_HasEmployees_ThrowsConflictException` |

**Итого: 12 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/EmployeeServiceTests.cs` → (`Services/EmployeeService.cs`)

Зависимости: `IEmployeeRepository`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetList_ValidFilter_ReturnsPagedResponse` |
| 2 | `GetList_WithSearch_PassesFilterToRepo` |
| 3 | `GetList_WithDepartmentFilter_PassesFilterToRepo` |
| 4 | `GetList_WithIsActiveFilter_PassesFilterToRepo` |
| 5 | `GetById_Exists_ReturnsEmployeeDetailDto` |
| 6 | `GetById_NotFound_ThrowsEntityNotFoundException` |
| 7 | `Create_ValidData_ReturnsEmployeeDetailDto` |
| 8 | `Create_WithSpecializations_SavesSpecializations` |
| 9 | `Update_ValidData_ReturnsUpdatedDto` |
| 10 | `Update_NotFound_ThrowsEntityNotFoundException` |
| 11 | `Delete_Exists_ClearsHeadReferences_ClearsUserBinding_SoftDeletes` |
| 12 | `Delete_CallsClearHeadEmployee` |
| 13 | `Delete_CallsClearUserAccount` |
| 14 | `GetLookup_ReturnsLookupDtos` |

**Итого: 14 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/ProfileServiceTests.cs` → (`Services/ProfileService.cs`)

Зависимости: `IProfileRepository`, `IAuthRepository`, `IPasswordHasher`, `IFileStorageService`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetProfile_ValidUser_ReturnsProfileDto` |
| 2 | `GetProfile_NotFound_ThrowsEntityNotFoundException` |
| 3 | `UpdateProfile_ValidData_UpdatesPhoneAndEmail` |
| 4 | `UploadAvatar_ValidImage_SavesAndReturnsUrl` |
| 5 | `UploadAvatar_InvalidExtension_ThrowsDomainException` |
| 6 | `UploadAvatar_NoLinkedEmployee_ThrowsDomainException` |
| 7 | `ChangePassword_ValidCurrentPassword_Updates` |
| 8 | `ChangePassword_WrongCurrentPassword_ThrowsDomainException` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/ReferenceServiceTests.cs` → (`Services/ReferenceService.cs`)

Зависимости: `IReferenceRepository`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetAll_ValidTable_ReturnsItems` |
| 2 | `GetAll_InvalidTable_ThrowsDomainException_INVALID_TABLE` |
| 3 | `Create_ValidTable_ReturnsId` |
| 4 | `Create_InvalidTable_ThrowsDomainException` |
| 5 | `Update_ValidTable_Succeeds` |
| 6 | `Update_InvalidTable_ThrowsDomainException` |
| 7 | `Delete_ValidTable_Deactivates` |
| 8 | `Delete_InvalidTable_ThrowsDomainException` |
| 9 | `Whitelist_ContainsAllExpectedTables` (проверяет все 15 допустимых таблиц) |

**Итого: 9 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/AuditServiceTests.cs` → (`Services/AuditService.cs`)

Зависимости: `IAuditRepository`

| # | Тест-кейс |
|---|-----------|
| 1 | `Log_ValidEntry_CallsInsertAsync` |
| 2 | `GetList_DefaultFilter_ReturnsPagedResponse` |
| 3 | `GetList_WithActionFilter_PassesToRepo` |
| 4 | `GetList_WithEntityTableFilter_PassesToRepo` |
| 5 | `GetList_WithDateRangeFilter_PassesToRepo` |
| 6 | `GetList_WithUserIdFilter_PassesToRepo` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.Application.Tests/Services/TemplateServiceTests.cs` → (`Services/TemplateService.cs`)

Зависимости: `ITemplateRepository`, `IValidator<TemplateSaveDto>`

| # | Тест-кейс |
|---|-----------|
| 1 | `GetList_ValidFilter_ReturnsPagedResponse` |
| 2 | `GetList_WithSearch_PassesFilterToRepo` |
| 3 | `GetList_WithContractTypeFilter_PassesFilterToRepo` |
| 4 | `GetById_Exists_ReturnsTemplateDetailDto` |
| 5 | `GetById_NotFound_ThrowsEntityNotFoundException` |
| 6 | `Create_ValidData_ValidatesAndCreates` |
| 7 | `Create_ValidationFails_ThrowsValidationException` |
| 8 | `Create_DuplicateCode_ThrowsConflictException` |
| 9 | `Create_ReturnsDetailDtoWithNestedData` |
| 10 | `Update_ValidData_ValidatesAndUpdates` |
| 11 | `Update_NotFound_ThrowsEntityNotFoundException` |
| 12 | `Update_DuplicateCode_ThrowsConflictException` |
| 13 | `Delete_NoContracts_SoftDeletes` |
| 14 | `Delete_HasContracts_ThrowsConflictException` |
| 15 | `Delete_NotFound_ThrowsEntityNotFoundException` |

**Итого: 15 кейсов**

---

### 4.4 API Integration Tests

> Все тесты используют `CustomWebApplicationFactory` и `TestAuthHandler`.
> Проверяется HTTP status code, JSON-контракт ответа, вызовы сервисов.

#### `tests/ArchiCRM.API.Tests/Controllers/AuthControllerTests.cs` → (`Controllers/AuthController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `POST_Login_ValidCredentials_Returns200WithTokenResponse` |
| 2 | `POST_Login_InvalidCredentials_Returns401` |
| 3 | `POST_Login_InactiveUser_Returns401` |
| 4 | `POST_Refresh_ValidToken_Returns200WithNewTokens` |
| 5 | `POST_Refresh_ExpiredToken_Returns401` |
| 6 | `POST_Logout_Authenticated_Returns204` |
| 7 | `POST_Logout_NotAuthenticated_Returns401` |
| 8 | `GET_Me_Authenticated_Returns200WithUserDto` |
| 9 | `GET_Me_NotAuthenticated_Returns401` |
| 10 | `POST_Login_EmptyBody_Returns400_ValidationError` |

**Итого: 10 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/UsersControllerTests.cs` → (`Controllers/UsersController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Users_Authorized_Returns200WithPagedList` |
| 2 | `GET_Users_NoPermission_Returns403` |
| 3 | `GET_UsersById_Exists_Returns200` |
| 4 | `GET_UsersById_NotFound_Returns404` |
| 5 | `POST_Users_ValidData_Returns201` |
| 6 | `POST_Users_DuplicateLogin_Returns409` |
| 7 | `PUT_Users_ValidData_Returns200` |
| 8 | `DELETE_Users_Exists_Returns204` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/RolesControllerTests.cs` → (`Controllers/RolesController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Roles_Authenticated_Returns200WithList` |
| 2 | `GET_RolesById_Exists_Returns200` |
| 3 | `GET_Permissions_Returns200WithList` |
| 4 | `PUT_RolePermissions_ValidData_Returns200` |

**Итого: 4 кейса**

#### `tests/ArchiCRM.API.Tests/Controllers/CompanyControllerTests.cs` → (`Controllers/CompanyController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Company_Authorized_Returns200` |
| 2 | `GET_Company_NoPermission_Returns403` |
| 3 | `PUT_Company_ValidData_Returns200` |
| 4 | `PUT_Company_ValidationError_Returns400` |
| 5 | `POST_CompanyLogo_ValidFile_Returns200WithUrl` |

**Итого: 5 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/DepartmentsControllerTests.cs` → (`Controllers/DepartmentsController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_DepartmentsTree_Returns200WithNestedList` |
| 2 | `GET_DepartmentsFlat_Returns200WithFlatList` |
| 3 | `POST_Departments_ValidData_Returns201` |
| 4 | `POST_Departments_DuplicateName_Returns409` |
| 5 | `PUT_Departments_ValidData_Returns200` |
| 6 | `PUT_Departments_NotFound_Returns404` |
| 7 | `DELETE_Departments_NoChildren_Returns204` |
| 8 | `DELETE_Departments_HasChildren_Returns409` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/EmployeesControllerTests.cs` → (`Controllers/EmployeesController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Employees_Returns200WithPagedList` |
| 2 | `GET_Employees_WithSearchFilter_Returns200` |
| 3 | `GET_EmployeesById_Exists_Returns200` |
| 4 | `GET_EmployeesById_NotFound_Returns404` |
| 5 | `POST_Employees_ValidData_Returns201` |
| 6 | `PUT_Employees_ValidData_Returns200` |
| 7 | `DELETE_Employees_Exists_Returns204` |
| 8 | `GET_EmployeesLookup_Returns200WithList` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/ReferencesControllerTests.cs` → (`Controllers/ReferencesController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Refs_ValidTable_Returns200WithList` |
| 2 | `GET_Refs_InvalidTable_Returns422` |
| 3 | `POST_Refs_ValidData_Returns201` |
| 4 | `PUT_Refs_ValidData_Returns200` |
| 5 | `DELETE_Refs_ValidTable_Returns204` |
| 6 | `POST_Refs_NoPermission_Returns403` |

**Итого: 6 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/ProfileControllerTests.cs` → (`Controllers/ProfileController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Profile_Authenticated_Returns200` |
| 2 | `PUT_Profile_ValidData_Returns200` |
| 3 | `POST_Avatar_ValidFile_Returns200WithUrl` |
| 4 | `PUT_Password_ValidData_Returns204` |
| 5 | `PUT_Password_WrongCurrent_Returns422` |

**Итого: 5 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/TemplatesControllerTests.cs` → (`Controllers/TemplatesController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Templates_Returns200WithPagedList` |
| 2 | `GET_TemplatesById_Exists_Returns200WithNestedData` |
| 3 | `GET_TemplatesById_NotFound_Returns404` |
| 4 | `POST_Templates_ValidData_Returns201` |
| 5 | `POST_Templates_ValidationError_Returns400` |
| 6 | `PUT_Templates_ValidData_Returns200` |
| 7 | `DELETE_Templates_NoContracts_Returns204` |
| 8 | `DELETE_Templates_HasContracts_Returns409` |

**Итого: 8 кейсов**

#### `tests/ArchiCRM.API.Tests/Controllers/AuditControllerTests.cs` → (`Controllers/AuditController.cs`)

| # | Тест-кейс |
|---|-----------|
| 1 | `GET_Audit_Authorized_Returns200WithPagedList` |
| 2 | `GET_Audit_WithFilters_Returns200` |
| 3 | `GET_Audit_NoPermission_Returns403` |

**Итого: 3 кейса**

---

## 5. Сводная таблица

| Категория | Файлов | Кейсов |
|-----------|--------|--------|
| Domain — Entities | 7 | 41 |
| Domain — Exceptions | 1 | 7 |
| Application — Validators | 7 | 74 |
| Application — Services | 10 | 103 |
| API — Controllers | 10 | 65 |
| **ИТОГО** | **35** | **290** |

---

## 6. Маппинг исключений → HTTP-статусов

Для API-тестов — референс из `ExceptionMiddleware.cs`:

| Exception | HTTP Status | JSON code |
|-----------|-------------|-----------|
| `ValidationException` (FluentValidation) | 400 | `VALIDATION_ERROR` |
| `EntityNotFoundException` | 404 | `NOT_FOUND` |
| `ForbiddenException` | 403 | `FORBIDDEN` |
| `ConflictException` | 409 | `CONFLICT` |
| `DomainException(INVALID_CREDENTIALS)` | 401 | `INVALID_CREDENTIALS` |
| `DomainException(TOKEN_EXPIRED)` | 401 | `TOKEN_EXPIRED` |
| `DomainException(USER_DISABLED)` | 401 | `USER_DISABLED` |
| `DomainException` (другое) | 422 | custom code |
| `Exception` (unhandled) | 500 | `INTERNAL_ERROR` |

Все ответы содержат `ErrorResponse { code, message, errors?, traceId }`.

---

## 7. Шаблон-чеклист для будущих фаз

При реализации каждой новой backend-фазы (Phase 04+):

### Domain Tests
- [ ] Новые entities — свойства, computed-поля, значения по умолчанию
- [ ] Новые value objects
- [ ] Новые exceptions

### Validator Tests
- [ ] Каждый новый Validator — 100% покрытие правил
- [ ] Пограничные случаи: null, empty, too long, invalid format
- [ ] Позитивный тест: все поля валидны

### Service Tests
- [ ] Каждый публичный метод сервиса
- [ ] Happy path + все ветки ошибок
- [ ] Проверка вызовов репозитория (Received/DidNotReceive)
- [ ] Проверка транзакционности (если применимо)

### API Integration Tests
- [ ] Каждый endpoint: success + основные ошибки
- [ ] Проверка HTTP-статусов (200, 201, 204, 400, 401, 403, 404, 409)
- [ ] Проверка JSON-контракта ответа
- [ ] Проверка авторизации (permission checks)

### Чеклист перед мержем
- [ ] Все тесты зелёные: `dotnet test`
- [ ] Покрытие не упало ниже порогов
- [ ] Нет TODO/FIXME в тестовых файлах
- [ ] Именование: `MethodName_Scenario_ExpectedResult`
- [ ] AAA-паттерн соблюдён
