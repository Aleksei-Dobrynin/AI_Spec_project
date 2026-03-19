import { describe, it, expect, vi, beforeEach } from 'vitest';

// ---------------------------------------------------------------------------
// Mock axiosInstance — must use vi.hoisted so the mock factory can reference it
// ---------------------------------------------------------------------------
const { mockAxios, mockAuthStore } = vi.hoisted(() => ({
  mockAxios: {
    post: vi.fn(),
    get: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    defaults: { baseURL: 'http://localhost:5000/api' },
  },
  mockAuthStore: {
    accessToken: null as string | null,
    refreshToken: null as string | null,
    currentUser: null as any,
    currentEmployee: null as any,
    permissions: [] as string[],
    isAdmin: false,
    isManager: false,
    setAuth: vi.fn(),
    logout: vi.fn(),
  },
}));

vi.mock('@/providers/axiosInstance', () => ({
  axiosInstance: mockAxios,
}));

vi.mock('@/stores', () => ({
  rootStore: {
    authStore: mockAuthStore,
  },
}));

// ---------------------------------------------------------------------------
// Import the provider AFTER mocks are set up
// ---------------------------------------------------------------------------
import { authProvider } from '@/providers/authProvider';

// ---------------------------------------------------------------------------
// Helpers
// ---------------------------------------------------------------------------

/** Create a fake JWT token with the given payload */
function createFakeToken(payload: Record<string, unknown>): string {
  const header = btoa(JSON.stringify({ alg: 'HS256', typ: 'JWT' }));
  const body = btoa(JSON.stringify(payload));
  return `${header}.${body}.fake-sig`;
}

describe('authProvider', () => {
  beforeEach(() => {
    vi.clearAllMocks();
    mockAuthStore.accessToken = null;
    mockAuthStore.refreshToken = null;
    mockAuthStore.currentUser = null;
    mockAuthStore.currentEmployee = null;
    mockAuthStore.permissions = [];
    mockAuthStore.isAdmin = false;
    mockAuthStore.isManager = false;
  });

  // =========================================================================
  // login
  // =========================================================================
  describe('login', () => {
    it('calls API and sets auth store on success', async () => {
      const apiResponse = {
        accessToken: 'access-123',
        refreshToken: 'refresh-456',
        user: { id: 1, login: 'admin', email: 'admin@test.com', roles: ['admin'], employeeId: 1 },
        employee: { id: 1, firstName: 'Admin', lastName: 'User' },
      };
      mockAxios.post.mockResolvedValueOnce({ data: apiResponse });

      const result = await authProvider.login!({ login: 'admin', password: 'pass123' });

      expect(mockAxios.post).toHaveBeenCalledWith('/auth/login', {
        login: 'admin',
        password: 'pass123',
      });
      expect(mockAuthStore.setAuth).toHaveBeenCalledWith({
        accessToken: 'access-123',
        refreshToken: 'refresh-456',
        user: apiResponse.user,
        employee: apiResponse.employee,
      });
      expect(result).toEqual({ success: true, redirectTo: '/' });
    });

    it('returns error on invalid credentials (401)', async () => {
      mockAxios.post.mockRejectedValueOnce({
        response: { status: 401 },
      });

      const result = await authProvider.login!({ login: 'wrong', password: 'wrong' });

      expect(result).toEqual({
        success: false,
        error: { name: 'LoginError', message: 'Неверный логин или пароль' },
      });
    });

    it('returns blocked error on 403', async () => {
      mockAxios.post.mockRejectedValueOnce({
        response: { status: 403 },
      });

      const result = await authProvider.login!({ login: 'blocked', password: 'pass' });

      expect(result).toEqual({
        success: false,
        error: { name: 'LoginError', message: 'Учётная запись заблокирована' },
      });
    });

    it('returns server unavailable error when no response', async () => {
      mockAxios.post.mockRejectedValueOnce(new Error('Network Error'));

      const result = await authProvider.login!({ login: 'user', password: 'pass' });

      expect(result).toEqual({
        success: false,
        error: { name: 'LoginError', message: 'Сервер недоступен. Проверьте подключение.' },
      });
    });
  });

  // =========================================================================
  // logout
  // =========================================================================
  describe('logout', () => {
    it('calls API logout, clears auth store, and returns redirect', async () => {
      mockAxios.post.mockResolvedValueOnce({});

      const result = await authProvider.logout!({} as any);

      expect(mockAxios.post).toHaveBeenCalledWith('/auth/logout');
      expect(mockAuthStore.logout).toHaveBeenCalled();
      expect(result).toEqual({ success: true, redirectTo: '/login' });
    });

    it('clears auth store even if API logout fails', async () => {
      mockAxios.post.mockRejectedValueOnce(new Error('Network error'));

      const result = await authProvider.logout!({} as any);

      expect(mockAuthStore.logout).toHaveBeenCalled();
      expect(result).toEqual({ success: true, redirectTo: '/login' });
    });
  });

  // =========================================================================
  // check
  // =========================================================================
  describe('check', () => {
    it('returns authenticated when valid token exists', async () => {
      const futureExp = Math.floor(Date.now() / 1000) + 3600; // 1 hour from now
      mockAuthStore.accessToken = createFakeToken({ sub: 'admin', exp: futureExp });

      const result = await authProvider.check!({} as any);

      expect(result).toEqual({ authenticated: true });
    });

    it('returns unauthenticated when no token', async () => {
      mockAuthStore.accessToken = null;

      const result = await authProvider.check!({} as any);

      expect(result).toEqual({ authenticated: false, redirectTo: '/login' });
    });

    it('returns unauthenticated when token is expired', async () => {
      const pastExp = Math.floor(Date.now() / 1000) - 3600; // 1 hour ago
      mockAuthStore.accessToken = createFakeToken({ sub: 'admin', exp: pastExp });

      const result = await authProvider.check!({} as any);

      expect(result).toEqual({ authenticated: false, redirectTo: '/login' });
    });
  });

  // =========================================================================
  // getPermissions
  // =========================================================================
  describe('getPermissions', () => {
    it('returns user roles from auth store', async () => {
      mockAuthStore.permissions = ['admin', 'manager'];

      const result = await authProvider.getPermissions!({} as any);

      expect(result).toEqual(['admin', 'manager']);
    });
  });

  // =========================================================================
  // getIdentity
  // =========================================================================
  describe('getIdentity', () => {
    it('returns user info with employee name and avatar', async () => {
      mockAuthStore.currentUser = {
        id: 1,
        login: 'a.ivanov',
        email: 'a@test.com',
        roles: ['architect'],
        employeeId: 1,
      };
      mockAuthStore.currentEmployee = {
        id: 1,
        firstName: 'Алексей',
        lastName: 'Иванов',
        avatarUrl: '/avatars/1.png',
      };

      const result = await authProvider.getIdentity!({} as any);

      expect(result).toEqual({
        id: 1,
        name: 'Иванов Алексей',
        avatar: '/avatars/1.png',
      });
    });

    it('returns login as name when no employee', async () => {
      mockAuthStore.currentUser = {
        id: 1,
        login: 'admin',
        email: 'admin@test.com',
        roles: ['admin'],
        employeeId: null,
      };
      mockAuthStore.currentEmployee = null;

      const result = await authProvider.getIdentity!({} as any);

      expect(result).toEqual({
        id: 1,
        name: 'admin',
        avatar: undefined,
      });
    });

    it('returns null when no current user', async () => {
      mockAuthStore.currentUser = null;
      mockAuthStore.currentEmployee = null;

      const result = await authProvider.getIdentity!({} as any);

      expect(result).toBeNull();
    });
  });

  // =========================================================================
  // onError
  // =========================================================================
  describe('onError', () => {
    it('returns logout + redirect on 401', async () => {
      const result = await authProvider.onError!({ statusCode: 401 });

      expect(result).toEqual({ logout: true, redirectTo: '/login' });
    });

    it('passes through non-401 errors', async () => {
      const error = { statusCode: 500, message: 'Server error' };

      const result = await authProvider.onError!(error);

      expect(result).toEqual({ error });
    });
  });
});
