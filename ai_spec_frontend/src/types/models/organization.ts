/** Company / Organization card */
export interface ICompany {
  id: number;
  name: string;
  shortName: string;
  legalFormId: number | null;
  legalFormName: string;
  inn: string;
  okpo: string;
  address: string;
  headOfOrgId: number | null;
  headOfOrgName: string;
  phone: string;
  email: string;
  logoUrl?: string;
}

/** Bank account attached to the company */
export interface IBankAccount {
  id: number;
  bankName: string;
  bankAccount: string;
  bik: string;
  currencyId: number | null;
  currencyCode: string;
  isPrimary: boolean;
  isActive: boolean;
}

/** Department tree node */
export interface IDepartmentNode {
  id: number;
  name: string;
  code?: string;
  parentId: number | null;
  headEmployeeId: number | null;
  headEmployeeName?: string;
  employeeCount: number;
  children: IDepartmentNode[];
}

/** Full employee (extends the AuthStore slim version) */
export interface IEmployeeFull {
  id: number;
  firstName: string;
  lastName: string;
  middleName?: string;
  position?: string;
  positionId?: number;
  email?: string;
  phone?: string;
  departmentId?: number;
  departmentName?: string;
  avatarUrl?: string;
  hireDate?: string;
  dismissDate?: string;
  isActive: boolean;
  specializations: IEmployeeSpecialization[];
}

/** Specialization assigned to an employee */
export interface IEmployeeSpecialization {
  id: number;
  name: string;
  code?: string;
  certificateNumber?: string;
  certificateIssued?: string;
  certificateExpires?: string;
}

/** Employee lookup item for autocomplete selectors */
export interface IEmployeeLookup {
  id: number;
  label: string;
  position?: string;
  departmentName?: string;
  email?: string;
}
