import { RootStore } from '@/stores/RootStore';
import { AuthStore } from '@/stores/AuthStore';
import {
  buildUser,
  buildEmployee,
  buildAuthData,
  resetFactoryCounters,
} from '../../utils/factories';

describe('AuthStore', () => {
  let rootStore: RootStore;
  let authStore: AuthStore;

  beforeEach(() => {
    localStorage.clear();
    resetFactoryCounters();
    rootStore = new RootStore();
    authStore = rootStore.authStore;
  });

  // -----------------------------------------------------------------------
  // setAuth
  // -----------------------------------------------------------------------
  describe('setAuth', () => {
    it('stores user, employee, and tokens correctly', () => {
      const data = buildAuthData();

      authStore.setAuth(data);

      expect(authStore.accessToken).toBe(data.accessToken);
      expect(authStore.refreshToken).toBe(data.refreshToken);
      expect(authStore.currentUser).toEqual(data.user);
      expect(authStore.currentEmployee).toEqual(data.employee);
    });

    it('persists auth data to localStorage', () => {
      const data = buildAuthData();

      authStore.setAuth(data);

      const stored = JSON.parse(localStorage.getItem('auth')!);
      expect(stored.accessToken).toBe(data.accessToken);
      expect(stored.refreshToken).toBe(data.refreshToken);
      expect(stored.user).toEqual(data.user);
      expect(stored.employee).toEqual(data.employee);
    });
  });

  // -----------------------------------------------------------------------
  // logout
  // -----------------------------------------------------------------------
  describe('logout', () => {
    it('clears all fields', () => {
      authStore.setAuth(buildAuthData());

      authStore.logout();

      expect(authStore.accessToken).toBeNull();
      expect(authStore.refreshToken).toBeNull();
      expect(authStore.currentUser).toBeNull();
      expect(authStore.currentEmployee).toBeNull();
    });

    it('clears localStorage', () => {
      authStore.setAuth(buildAuthData());
      expect(localStorage.getItem('auth')).not.toBeNull();

      authStore.logout();

      expect(localStorage.getItem('auth')).toBeNull();
    });
  });

  // -----------------------------------------------------------------------
  // isAuthenticated
  // -----------------------------------------------------------------------
  describe('isAuthenticated', () => {
    it('returns true when accessToken exists', () => {
      authStore.setAuth(buildAuthData());

      expect(authStore.isAuthenticated).toBe(true);
    });

    it('returns false when no token', () => {
      expect(authStore.isAuthenticated).toBe(false);
    });

    it('returns false after logout', () => {
      authStore.setAuth(buildAuthData());
      authStore.logout();

      expect(authStore.isAuthenticated).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // permissions
  // -----------------------------------------------------------------------
  describe('permissions', () => {
    it('returns user roles', () => {
      const data = buildAuthData({ user: { roles: ['admin', 'manager'] } });
      authStore.setAuth(data);

      expect(authStore.permissions).toEqual(['admin', 'manager']);
    });

    it('returns empty array when no user', () => {
      expect(authStore.permissions).toEqual([]);
    });
  });

  // -----------------------------------------------------------------------
  // isAdmin
  // -----------------------------------------------------------------------
  describe('isAdmin', () => {
    it('returns true when "admin" role present', () => {
      authStore.setAuth(buildAuthData({ user: { roles: ['admin'] } }));

      expect(authStore.isAdmin).toBe(true);
    });

    it('returns false when no "admin" role', () => {
      authStore.setAuth(buildAuthData({ user: { roles: ['manager'] } }));

      expect(authStore.isAdmin).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // displayName
  // -----------------------------------------------------------------------
  describe('displayName', () => {
    it('returns "LastName FirstName" format when employee exists', () => {
      authStore.setAuth(
        buildAuthData({
          employee: { lastName: 'Петров', firstName: 'Алексей' },
        }),
      );

      expect(authStore.displayName).toBe('Петров Алексей');
    });

    it('returns user login when no employee', () => {
      authStore.setAuth(
        buildAuthData({
          user: { login: 'admin_user' },
          employee: null,
        }),
      );

      expect(authStore.displayName).toBe('admin_user');
    });

    it('returns empty string when no user and no employee', () => {
      expect(authStore.displayName).toBe('');
    });
  });

  // -----------------------------------------------------------------------
  // shortName
  // -----------------------------------------------------------------------
  describe('shortName', () => {
    it('returns "LastName F." format when employee exists', () => {
      authStore.setAuth(
        buildAuthData({
          employee: { lastName: 'Иванов', firstName: 'Иван' },
        }),
      );

      expect(authStore.shortName).toBe('Иванов И.');
    });

    it('returns user login when no employee', () => {
      authStore.setAuth(
        buildAuthData({
          user: { login: 'test_login' },
          employee: null,
        }),
      );

      expect(authStore.shortName).toBe('test_login');
    });

    it('returns empty string when no user and no employee', () => {
      expect(authStore.shortName).toBe('');
    });
  });

  // -----------------------------------------------------------------------
  // loadFromStorage
  // -----------------------------------------------------------------------
  describe('loadFromStorage', () => {
    it('restores state from localStorage on construction', () => {
      const user = buildUser({ roles: ['admin'] });
      const employee = buildEmployee({ lastName: 'Сидоров', firstName: 'Пётр' });

      localStorage.setItem(
        'auth',
        JSON.stringify({
          accessToken: 'stored-access',
          refreshToken: 'stored-refresh',
          user,
          employee,
        }),
      );

      // Create a new store instance which triggers loadFromStorage in constructor
      const freshStore = new RootStore();

      expect(freshStore.authStore.accessToken).toBe('stored-access');
      expect(freshStore.authStore.refreshToken).toBe('stored-refresh');
      expect(freshStore.authStore.currentUser).toEqual(user);
      expect(freshStore.authStore.currentEmployee).toEqual(employee);
    });

    it('handles corrupted localStorage gracefully', () => {
      localStorage.setItem('auth', 'not-valid-json');

      const freshStore = new RootStore();

      expect(freshStore.authStore.accessToken).toBeNull();
      expect(freshStore.authStore.currentUser).toBeNull();
      // Corrupted data should be cleaned up
      expect(localStorage.getItem('auth')).toBeNull();
    });
  });
});
