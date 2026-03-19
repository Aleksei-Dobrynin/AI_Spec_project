namespace ArchiCRM.Domain.Entities.Counterparty;

/// <summary>cpty_person — Физлица-контрагенты. ⚠️ Нет IsActive — только IsDeleted!</summary>
public class CptyPerson
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;  // NOT NULL — пустая строка если нет отчества
    public string? PatronymicVariant { get; set; }
    public DateTime BirthDate { get; set; }
    public string PassportId { get; set; } = string.Empty;
    public string PassportIssuedBy { get; set; } = string.Empty;
    public DateTime PassportIssuedDate { get; set; }
    public string Inn { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    // ⚠️ Нет IsActive! Только soft delete через IsDeleted
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }
    public int? DeletedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int? UpdatedBy { get; set; }
}
