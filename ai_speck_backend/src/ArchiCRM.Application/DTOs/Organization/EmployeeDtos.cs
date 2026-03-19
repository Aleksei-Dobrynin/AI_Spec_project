namespace ArchiCRM.Application.DTOs.Organization;

public class EmployeeListDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string? Position { get; set; }
    public int PositionId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? DismissDate { get; set; }
    public bool IsActive { get; set; }
    public List<SpecializationItemDto> Specializations { get; set; } = new();
}

public class EmployeeDetailDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string? Position { get; set; }
    public int PositionId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? DismissDate { get; set; }
    public bool IsActive { get; set; }
    public int? UserAccountId { get; set; }
    public List<SpecializationItemDto> Specializations { get; set; } = new();
}

public class EmployeeCreateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public int PositionId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime HireDate { get; set; }
    public bool IsActive { get; set; } = true;
    public List<SpecializationCreateDto> Specializations { get; set; } = new();
}

public class EmployeeUpdateDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public int PositionId { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public int? DepartmentId { get; set; }
    public DateTime HireDate { get; set; }
    public DateTime? DismissDate { get; set; }
    public bool IsActive { get; set; } = true;
    public List<SpecializationCreateDto> Specializations { get; set; } = new();
}

public class EmployeeLookupDto
{
    public int Id { get; set; }
    public string Label { get; set; } = string.Empty;
    public string? Position { get; set; }
    public string? DepartmentName { get; set; }
    public string? Email { get; set; }
}

public class EmployeeFilterDto
{
    public string? Search { get; set; }
    public int? DepartmentId { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Sort { get; set; }
}

public class SpecializationItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public string? CertificateNumber { get; set; }
    public DateTime? CertificateIssued { get; set; }
    public DateTime? CertificateExpires { get; set; }
}

public class SpecializationCreateDto
{
    public int SpecializationId { get; set; }
    public bool IsPrimary { get; set; }
    public string? CertificateNumber { get; set; }
    public DateTime? CertificateIssued { get; set; }
    public DateTime? CertificateExpires { get; set; }
}
