namespace ArchiCRM.Application.DTOs.Counterparty;

// ── Organisation List ───────────────────────────────────────────────────────

public class CptyOrgListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public string? LegalFormName { get; set; }
    public string Inn { get; set; } = string.Empty;
    public string DirectorName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int ObjectCount { get; set; }
}

// ── Organisation Detail ─────────────────────────────────────────────────────

public class CptyOrgDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public int LegalFormId { get; set; }
    public string? LegalFormName { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Okpo { get; set; } = string.Empty;
    public string DirectorName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<CptyBankAccountDto> BankAccounts { get; set; } = new();
}

// ── Organisation Create ─────────────────────────────────────────────────────

public class CptyOrgCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public int LegalFormId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Okpo { get; set; } = string.Empty;
    public string DirectorName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public List<CptyBankAccountSaveDto> BankAccounts { get; set; } = new();
}

// ── Organisation Update ─────────────────────────────────────────────────────

public class CptyOrgUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string ShortName { get; set; } = string.Empty;
    public int LegalFormId { get; set; }
    public string Address { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Okpo { get; set; } = string.Empty;
    public string DirectorName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public List<CptyBankAccountSaveDto> BankAccounts { get; set; } = new();
}

// ── Organisation Filter ─────────────────────────────────────────────────────

public class CptyOrgFilterDto
{
    public string? Search { get; set; }
    public bool? IsActive { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Sort { get; set; }
    public string? Order { get; set; }
}

// ── Bank Account (response) ─────────────────────────────────────────────────

public class CptyBankAccountDto
{
    public int Id { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string Bik { get; set; } = string.Empty;
    public int CurrencyId { get; set; }
    public string? CurrencyName { get; set; }
    public string? CurrencyCode { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; }
}

// ── Bank Account (save — create/update) ────────────────────────────────────

public class CptyBankAccountSaveDto
{
    public int? Id { get; set; }      // null → INSERT; int → UPDATE
    public string BankName { get; set; } = string.Empty;
    public string BankAccount { get; set; } = string.Empty;
    public string Bik { get; set; } = string.Empty;
    public int CurrencyId { get; set; }
    public bool IsPrimary { get; set; }
    public bool IsActive { get; set; } = true;
}

// ── Person List ─────────────────────────────────────────────────────────────

public class CptyPersonListDto
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;
    public string Inn { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }
    public int ObjectCount { get; set; }
}

// ── Person Detail ───────────────────────────────────────────────────────────

public class CptyPersonDetailDto
{
    public int Id { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;     // NOT NULL in DB
    public string? PatronymicVariant { get; set; }
    public DateTime BirthDate { get; set; }
    public string PassportId { get; set; } = string.Empty;
    public string PassportIssuedBy { get; set; } = string.Empty;
    public DateTime PassportIssuedDate { get; set; }
    public string Inn { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    // ⚠️ No IsActive — cpty_person has no is_active column
}

// ── Person Create / Update ──────────────────────────────────────────────────

public class CptyPersonCreateDto
{
    public string LastName { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string MiddleName { get; set; } = string.Empty;     // send "" if no patronymic
    public string? PatronymicVariant { get; set; }
    public DateTime BirthDate { get; set; }
    public string PassportId { get; set; } = string.Empty;
    public string PassportIssuedBy { get; set; } = string.Empty;
    public DateTime PassportIssuedDate { get; set; }
    public string Inn { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

// ── Person Filter ───────────────────────────────────────────────────────────

public class CptyPersonFilterDto
{
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Sort { get; set; }
    public string? Order { get; set; }
}
