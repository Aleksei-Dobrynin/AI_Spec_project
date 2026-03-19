/** Standard paginated response from backend */
export interface PaginatedResponse<T> {
  items: T[];
  total: number;
  page: number;
}

/** Auth login response */
export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  expiresIn: number;
  user: {
    id: number;
    login: string;
    email: string;
    roles: string[];
    employeeId: number | null;
  };
  employee: {
    id: number;
    firstName: string;
    lastName: string;
    middleName?: string;
    position?: string;
    avatarUrl?: string;
  } | null;
}

/** Standard error response from backend */
export interface ApiErrorResponse {
  code: string;
  message: string;
  errors?: Record<string, string[]>;
  traceId?: string;
}
