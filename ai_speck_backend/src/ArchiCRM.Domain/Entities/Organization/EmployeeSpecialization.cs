namespace ArchiCRM.Domain.Entities.Organization;

public class EmployeeSpecialization
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int EmployeeId { get; set; }
    public int SpecializationId { get; set; }
    public bool IsPrimary { get; set; }
    public string? CertificateSeries { get; set; }
    public string? CertificateNumber { get; set; }
    public DateTime? CertificateIssued { get; set; }
    public DateTime? CertificateExpires { get; set; }
}
