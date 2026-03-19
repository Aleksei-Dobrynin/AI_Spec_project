namespace ArchiCRM.Application.DTOs.Organization;

public class DepartmentNodeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int? ParentId { get; set; }
    public int? HeadEmployeeId { get; set; }
    public string? HeadEmployeeName { get; set; }
    public int EmployeeCount { get; set; }
    public List<DepartmentNodeDto> Children { get; set; } = new();
}

public class DepartmentFlatDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
    public int? ParentId { get; set; }
}

public class DepartmentCreateDto
{
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public string? Code { get; set; }
}

public class DepartmentUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Code { get; set; }
}
