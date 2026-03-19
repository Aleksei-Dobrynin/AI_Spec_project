export interface IEmployee {
  id: number;
  firstName: string;
  lastName: string;
  middleName?: string;
  position?: string;
  email?: string;
  phone?: string;
  departmentId?: number;
  specializationId?: number;
  avatarUrl?: string;
  hireDate?: string;
  isActive: boolean;
}

export interface ISpecialization {
  id: number;
  name: string;
}

export interface IDepartment {
  id: number;
  name: string;
  parentId: number | null;
  headEmployeeId: number | null;
  children?: IDepartment[];
}
