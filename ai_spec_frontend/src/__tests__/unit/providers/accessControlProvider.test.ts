import { describe, it, expect, vi, beforeEach } from 'vitest';

// ---------------------------------------------------------------------------
// Mock rootStore — must use vi.hoisted so the mock factory can reference it
// ---------------------------------------------------------------------------
const { mockAuthStore } = vi.hoisted(() => ({
  mockAuthStore: {
    permissions: [] as string[],
  },
}));

vi.mock('@/stores', () => ({
  rootStore: {
    authStore: mockAuthStore,
  },
}));

// ---------------------------------------------------------------------------
// Import the provider AFTER mocks are set up
// ---------------------------------------------------------------------------
import { accessControlProvider } from '@/providers/accessControlProvider';

describe('accessControlProvider', () => {
  beforeEach(() => {
    mockAuthStore.permissions = [];
  });

  // =========================================================================
  // Admin access
  // =========================================================================
  it('admin can access any resource', async () => {
    mockAuthStore.permissions = ['admin'];

    const result = await accessControlProvider.can!({
      resource: 'users',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: true });
  });

  it('admin can access roles resource', async () => {
    mockAuthStore.permissions = ['admin'];

    const result = await accessControlProvider.can!({
      resource: 'roles',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: true });
  });

  // =========================================================================
  // Non-admin restricted access
  // =========================================================================
  it('non-admin cannot access users resource', async () => {
    mockAuthStore.permissions = ['manager'];

    const result = await accessControlProvider.can!({
      resource: 'users',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: false, reason: 'Нет прав доступа' });
  });

  it('non-admin cannot access roles resource', async () => {
    mockAuthStore.permissions = ['architect'];

    const result = await accessControlProvider.can!({
      resource: 'roles',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: false, reason: 'Нет прав доступа' });
  });

  it('non-admin cannot access audit resource', async () => {
    mockAuthStore.permissions = ['office'];

    const result = await accessControlProvider.can!({
      resource: 'audit',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: false, reason: 'Нет прав доступа' });
  });

  // =========================================================================
  // Manager access to templates
  // =========================================================================
  it('manager can create templates', async () => {
    mockAuthStore.permissions = ['manager'];

    const result = await accessControlProvider.can!({
      resource: 'templates',
      action: 'create',
      params: {},
    });

    expect(result).toEqual({ can: true });
  });

  it('architect cannot create templates', async () => {
    mockAuthStore.permissions = ['architect'];

    const result = await accessControlProvider.can!({
      resource: 'templates',
      action: 'create',
      params: {},
    });

    expect(result).toEqual({ can: false, reason: 'Нет прав доступа' });
  });

  // =========================================================================
  // Non-restricted resource access
  // =========================================================================
  it('any role can access unrestricted resources', async () => {
    mockAuthStore.permissions = ['architect'];

    const result = await accessControlProvider.can!({
      resource: 'objects',
      action: 'list',
      params: {},
    });

    expect(result).toEqual({ can: true });
  });
});
