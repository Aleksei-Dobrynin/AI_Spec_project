/** Standard pagination/sort/filter params for list endpoints */
export interface ListParams {
  page?: number;
  pageSize?: number;
  sort?: string;
  filter?: Record<string, unknown>;
}

/** Auth login request */
export interface LoginRequest {
  login: string;
  password: string;
}

/** Auth refresh request */
export interface RefreshRequest {
  refreshToken: string;
}
