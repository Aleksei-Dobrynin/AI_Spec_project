/**
 * Test data factories — provide sensible defaults for commonly-used
 * interfaces. Every factory accepts an optional partial override so tests
 * can specify only the fields they care about.
 */

import type { IUser, IEmployee } from '@/stores/AuthStore';
import type { INotification } from '@/stores/NotificationStore';

// ---------------------------------------------------------------------------
// Counters for unique IDs across factory calls
// ---------------------------------------------------------------------------
let nextUserId = 1;
let nextEmployeeId = 1;
let nextNotificationId = 1;

/**
 * Reset all internal ID counters.
 * Call this in beforeEach() if your tests depend on deterministic IDs.
 */
export function resetFactoryCounters(): void {
  nextUserId = 1;
  nextEmployeeId = 1;
  nextNotificationId = 1;
}

// ---------------------------------------------------------------------------
// buildUser
// ---------------------------------------------------------------------------
export function buildUser(overrides?: Partial<IUser>): IUser {
  const id = overrides?.id ?? nextUserId++;
  return {
    id,
    login: `user${id}`,
    email: `user${id}@test.com`,
    roles: ['manager'],
    employeeId: id,
    ...overrides,
  };
}

// ---------------------------------------------------------------------------
// buildEmployee
// ---------------------------------------------------------------------------
export function buildEmployee(overrides?: Partial<IEmployee>): IEmployee {
  const id = overrides?.id ?? nextEmployeeId++;
  return {
    id,
    firstName: 'Иван',
    lastName: 'Иванов',
    middleName: 'Иванович',
    position: 'Архитектор',
    avatarUrl: undefined,
    ...overrides,
  };
}

// ---------------------------------------------------------------------------
// buildNotification
// ---------------------------------------------------------------------------
export function buildNotification(
  overrides?: Partial<INotification>,
): INotification {
  const id = overrides?.id ?? nextNotificationId++;
  return {
    id,
    title: `Уведомление #${id}`,
    message: `Текст уведомления ${id}`,
    isRead: false,
    createdAt: new Date().toISOString(),
    link: undefined,
    ...overrides,
  };
}

// ---------------------------------------------------------------------------
// buildAuthData — full payload accepted by AuthStore.setAuth()
// ---------------------------------------------------------------------------
export function buildAuthData(
  overrides?: Partial<{
    accessToken: string;
    refreshToken: string;
    user: Partial<IUser>;
    employee: Partial<IEmployee> | null;
  }>,
): {
  accessToken: string;
  refreshToken: string;
  user: IUser;
  employee: IEmployee | null;
} {
  return {
    accessToken: overrides?.accessToken ?? 'test-access-token',
    refreshToken: overrides?.refreshToken ?? 'test-refresh-token',
    user: buildUser(overrides?.user),
    employee:
      overrides?.employee === null
        ? null
        : buildEmployee(overrides?.employee ?? {}),
  };
}
