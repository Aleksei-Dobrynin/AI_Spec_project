using ArchiCRM.Domain.Entities.Organization;

namespace ArchiCRM.Application.Tests.TestDataBuilders;

/// <summary>
/// Builder pattern for Employee entity used in unit tests.
/// </summary>
public class EmployeeBuilder
{
    private int _id = 10;
    private int _tenantId = 1;
    private int _companyId = 1;
    private int? _departmentId;
    private int _positionId = 1;
    private int? _userAccountId;
    private string _lastName = "Иванов";
    private string _firstName = "Иван";
    private string _middleName = "Иванович";
    private string _phone = "+996555123456";
    private string _email = "ivanov@company.kg";
    private DateTime _hireDate = new(2024, 1, 15);
    private DateTime? _dismissDate;
    private bool _isActive = true;
    private int? _idPhoto;
    private DateTime _createdAt = DateTime.UtcNow;
    private int? _createdBy = null;
    private DateTime _updatedAt = DateTime.UtcNow;
    private int? _updatedBy = null;

    public EmployeeBuilder WithId(int id)
    {
        _id = id;
        return this;
    }

    public EmployeeBuilder WithTenantId(int tenantId)
    {
        _tenantId = tenantId;
        return this;
    }

    public EmployeeBuilder WithCompanyId(int companyId)
    {
        _companyId = companyId;
        return this;
    }

    public EmployeeBuilder WithDepartmentId(int? departmentId)
    {
        _departmentId = departmentId;
        return this;
    }

    public EmployeeBuilder WithPositionId(int positionId)
    {
        _positionId = positionId;
        return this;
    }

    public EmployeeBuilder WithUserAccountId(int? userAccountId)
    {
        _userAccountId = userAccountId;
        return this;
    }

    public EmployeeBuilder WithLastName(string lastName)
    {
        _lastName = lastName;
        return this;
    }

    public EmployeeBuilder WithFirstName(string firstName)
    {
        _firstName = firstName;
        return this;
    }

    public EmployeeBuilder WithMiddleName(string middleName)
    {
        _middleName = middleName;
        return this;
    }

    public EmployeeBuilder WithPhone(string phone)
    {
        _phone = phone;
        return this;
    }

    public EmployeeBuilder WithEmail(string email)
    {
        _email = email;
        return this;
    }

    public EmployeeBuilder WithHireDate(DateTime hireDate)
    {
        _hireDate = hireDate;
        return this;
    }

    public EmployeeBuilder WithDismissDate(DateTime? dismissDate)
    {
        _dismissDate = dismissDate;
        return this;
    }

    public EmployeeBuilder WithIsActive(bool isActive)
    {
        _isActive = isActive;
        return this;
    }

    public EmployeeBuilder WithIdPhoto(int? idPhoto)
    {
        _idPhoto = idPhoto;
        return this;
    }

    public EmployeeBuilder WithCreatedBy(int? createdBy)
    {
        _createdBy = createdBy;
        return this;
    }

    public EmployeeBuilder WithUpdatedBy(int? updatedBy)
    {
        _updatedBy = updatedBy;
        return this;
    }

    public Employee Build() => new()
    {
        Id = _id,
        TenantId = _tenantId,
        CompanyId = _companyId,
        DepartmentId = _departmentId,
        PositionId = _positionId,
        UserAccountId = _userAccountId,
        LastName = _lastName,
        FirstName = _firstName,
        MiddleName = _middleName,
        Phone = _phone,
        Email = _email,
        HireDate = _hireDate,
        DismissDate = _dismissDate,
        IsActive = _isActive,
        IdPhoto = _idPhoto,
        CreatedAt = _createdAt,
        CreatedBy = _createdBy,
        UpdatedAt = _updatedAt,
        UpdatedBy = _updatedBy
    };
}
