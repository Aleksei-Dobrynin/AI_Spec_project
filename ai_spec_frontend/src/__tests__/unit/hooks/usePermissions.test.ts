import { describe, it, expect, beforeEach } from 'vitest';
import { renderHook } from '@testing-library/react';
import React from 'react';
import { StoreContext, RootStore } from '@/stores';
import { usePermissions } from '@/hooks/usePermissions';

// ---------------------------------------------------------------------------
// Helper: creates a wrapper component that provides a RootStore via context
// ---------------------------------------------------------------------------
function createWrapper(store: RootStore) {
  return function Wrapper({ children }: { children: React.ReactNode }) {
    return React.createElement(
      StoreContext.Provider,
      { value: store },
      children,
    );
  };
}

describe('usePermissions', () => {
  let store: RootStore;

  beforeEach(() => {
    localStorage.clear();
    store = new RootStore();
  });

  it('returns permissions from authStore', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user1', email: 'u@t.com', roles: ['manager', 'architect'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.permissions).toEqual(['manager', 'architect']);
  });

  it('isAdmin is true when user has admin role', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'admin', email: 'a@t.com', roles: ['admin'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.isAdmin).toBe(true);
  });

  it('isAdmin is false when user does not have admin role', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user', email: 'u@t.com', roles: ['manager'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.isAdmin).toBe(false);
  });

  it('hasRole returns true for a matching role', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user', email: 'u@t.com', roles: ['architect', 'manager'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.hasRole('architect')).toBe(true);
    expect(result.current.hasRole('admin')).toBe(false);
  });

  it('hasAnyRole returns true when any role matches', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user', email: 'u@t.com', roles: ['office'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.hasAnyRole('admin', 'office')).toBe(true);
  });

  it('hasAnyRole returns false when no role matches', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user', email: 'u@t.com', roles: ['office'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.hasAnyRole('admin', 'manager')).toBe(false);
  });

  it('returns empty permissions when no user is authenticated', () => {
    const { result } = renderHook(() => usePermissions(), {
      wrapper: createWrapper(store),
    });

    expect(result.current.permissions).toEqual([]);
    expect(result.current.isAdmin).toBe(false);
  });
});
