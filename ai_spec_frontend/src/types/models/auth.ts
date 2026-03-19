export interface IUser {
  id: number;
  login: string;
  email: string;
  roles: string[];
  employeeId: number | null;
  isActive: boolean;
  createdAt: string;
  updatedAt: string;
}

export interface IRole {
  id: number;
  name: string;
  code: string;
  description?: string;
}

export interface IPermission {
  id: number;
  name: string;
  code: string;
  group: string;
}

export interface IRoleMatrix {
  roles: IRole[];
  permissions: IPermission[];
  assignments: Record<string, boolean>;
}
