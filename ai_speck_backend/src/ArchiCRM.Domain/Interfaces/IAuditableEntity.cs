namespace ArchiCRM.Domain.Interfaces;

public interface IAuditableEntity
{
    DateTime CreatedAt { get; set; }
    int? CreatedBy { get; set; }
    DateTime UpdatedAt { get; set; }
    int? UpdatedBy { get; set; }
}
