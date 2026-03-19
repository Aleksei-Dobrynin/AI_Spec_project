import { hasPermission, hasAnyRole, isAdmin } from '@/utils/permissions';

// Mock the rootStore singleton used by permissions.ts.
// vi.mock is hoisted so we use vi.hoisted to create the shared mock object.
const mockAuthStore = vi.hoisted(() => ({
  permissions: [] as string[],
  isAdmin: false,
}));

vi.mock('@/stores', () => ({
  rootStore: {
    authStore: mockAuthStore,
  },
}));

describe('permissions utils', () => {
  beforeEach(() => {
    mockAuthStore.permissions = [];
    mockAuthStore.isAdmin = false;
  });

  // -----------------------------------------------------------------------
  // hasPermission
  // -----------------------------------------------------------------------
  describe('hasPermission', () => {
    it('returns true when permission is in rootStore.authStore.permissions', () => {
      mockAuthStore.permissions = ['admin', 'manager', 'architect'];

      expect(hasPermission('manager')).toBe(true);
    });

    it('returns false when permission is not in rootStore.authStore.permissions', () => {
      mockAuthStore.permissions = ['manager'];

      expect(hasPermission('admin')).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // hasAnyRole
  // -----------------------------------------------------------------------
  describe('hasAnyRole', () => {
    it('returns true when any role matches', () => {
      mockAuthStore.permissions = ['manager', 'architect'];

      expect(hasAnyRole('admin', 'manager')).toBe(true);
    });

    it('returns false when no roles match', () => {
      mockAuthStore.permissions = ['office'];

      expect(hasAnyRole('admin', 'manager')).toBe(false);
    });

    it('returns false when permissions are empty', () => {
      mockAuthStore.permissions = [];

      expect(hasAnyRole('admin', 'manager')).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // isAdmin
  // -----------------------------------------------------------------------
  describe('isAdmin', () => {
    it('returns true when admin role is present', () => {
      mockAuthStore.isAdmin = true;

      expect(isAdmin()).toBe(true);
    });

    it('returns false when no admin role', () => {
      mockAuthStore.isAdmin = false;

      expect(isAdmin()).toBe(false);
    });
  });
});
