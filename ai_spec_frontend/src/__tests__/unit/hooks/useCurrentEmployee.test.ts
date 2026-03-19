import { describe, it, expect, beforeEach } from 'vitest';
import { renderHook } from '@testing-library/react';
import React from 'react';
import { StoreContext, RootStore } from '@/stores';
import { useCurrentEmployee } from '@/hooks/useCurrentEmployee';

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

describe('useCurrentEmployee', () => {
  let store: RootStore;

  beforeEach(() => {
    localStorage.clear();
    store = new RootStore();
  });

  it('returns null when no employee is set', () => {
    const { result } = renderHook(() => useCurrentEmployee(), {
      wrapper: createWrapper(store),
    });

    expect(result.current).toBeNull();
  });

  it('returns the employee when set in auth store', () => {
    const employee = {
      id: 42,
      firstName: 'Алексей',
      lastName: 'Иванов',
      middleName: 'Петрович',
      position: 'Архитектор',
      avatarUrl: '/avatars/42.png',
    };

    store.authStore.setAuth({
      accessToken: 'token-123',
      refreshToken: 'refresh-456',
      user: { id: 1, login: 'a.ivanov', email: 'a@test.com', roles: ['architect'], employeeId: 42 },
      employee,
    });

    const { result } = renderHook(() => useCurrentEmployee(), {
      wrapper: createWrapper(store),
    });

    expect(result.current).toEqual(employee);
  });

  it('returns null after logout', () => {
    store.authStore.setAuth({
      accessToken: 'token',
      refreshToken: 'refresh',
      user: { id: 1, login: 'user', email: 'u@t.com', roles: ['manager'], employeeId: 1 },
      employee: { id: 1, firstName: 'A', lastName: 'B' },
    });

    // Verify employee is set
    const { result, rerender } = renderHook(() => useCurrentEmployee(), {
      wrapper: createWrapper(store),
    });
    expect(result.current).not.toBeNull();

    // Logout clears the employee
    store.authStore.logout();
    rerender();

    expect(result.current).toBeNull();
  });
});
