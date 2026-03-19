/** Organization counterparty — list row */
export interface ICptyOrgListDto {
  id: number;
  name: string;
  shortName: string;
  legalFormId: number;
  legalFormName: string;
  inn: string;
  okpo: string;
  directorName: string;
  phone: string;
  email: string;
  address: string;
  isActive: boolean;
  objectCount: number;
}

/** Organization counterparty — full detail (modal) */
export interface ICptyOrgDetailDto {
  id: number;
  name: string;
  shortName: string;
  legalFormId: number;
  legalFormName: string;
  inn: string;
  okpo: string;
  directorName: string;
  address: string;
  phone: string;
  email: string;
  isActive: boolean;
  bankAccounts: ICptyBankAccountDto[];
}

/** Bank account of organization counterparty (response) */
export interface ICptyBankAccountDto {
  id: number;
  bankName: string;
  bankAccount: string;
  bik: string;
  currencyId: number;
  currencyName: string;
  currencyCode: string;
  isPrimary: boolean;
  isActive: boolean;
}

/** Bank account — save shape (create / update in POST/PUT body) */
export interface ICptyBankAccountSaveDto {
  id?: number | null;    // null → INSERT new; number → UPDATE existing
  bankName: string;
  bankAccount: string;
  bik: string;
  currencyId: number;    // int FK — NOT a string!
  isPrimary: boolean;
  isActive: boolean;
}

/** Organization counterparty — create payload */
export interface ICptyOrgCreateDto {
  name: string;
  shortName: string;
  legalFormId: number;   // int FK — NOT a string!
  address: string;
  inn: string;
  okpo: string;
  directorName: string;
  phone: string;
  email: string;
  bankAccounts: ICptyBankAccountSaveDto[];
}

/** Organization counterparty — update payload */
export interface ICptyOrgUpdateDto extends ICptyOrgCreateDto {
  isActive: boolean;
}

/** Person counterparty — list row */
export interface ICptyPersonListDto {
  id: number;
  lastName: string;
  firstName: string;
  middleName: string;
  inn: string;
  phone: string;
  email: string;
  birthDate: string;     // "YYYY-MM-DD" from API
  address: string;
  objectCount: number;
}

/** Person counterparty — full detail (modal) */
export interface ICptyPersonDetailDto {
  id: number;
  lastName: string;
  firstName: string;
  middleName: string;            // "" if no patronymic (NOT NULL in DB)
  patronymicVariant?: string | null;
  birthDate: string;             // "YYYY-MM-DD"
  passportId: string;
  passportIssuedBy: string;
  passportIssuedDate: string;   // "YYYY-MM-DD"
  inn: string;
  phone: string;
  email: string;
  address: string;
  // ⚠️ NO isActive — cpty_person has no is_active column
}

/** Person counterparty — create/update payload */
export interface ICptyPersonCreateDto {
  lastName: string;
  firstName: string;
  middleName: string;            // send "" if empty (NOT NULL in DB!)
  patronymicVariant?: string | null;
  birthDate: string;             // "YYYY-MM-DD"
  passportId: string;
  passportIssuedBy: string;
  passportIssuedDate: string;   // "YYYY-MM-DD"
  inn: string;
  phone: string;
  email: string;
  address: string;
}

/** Reference: legal form (org_ref_legal_form) */
export interface ILegalFormRef {
  id: number;
  name: string;
  code: string;
  isActive: boolean;
}

/** Reference: currency (fin_ref_currency) */
export interface ICurrencyRef {
  id: number;
  name: string;
  code: string;
  symbol: string;
  isActive: boolean;
}
