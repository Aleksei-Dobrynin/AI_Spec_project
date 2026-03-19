import { rootStore } from "@/stores";

/**
 * Check if the current user has a specific permission.
 */
export function hasPermission(permission: string): boolean {
  return rootStore.authStore.permissions.includes(permission);
}

/**
 * Check if the current user has any of the specified roles.
 */
export function hasAnyRole(...roles: string[]): boolean {
  return roles.some((role) => rootStore.authStore.permissions.includes(role));
}

/**
 * Check if the current user is an admin.
 */
export function isAdmin(): boolean {
  return rootStore.authStore.isAdmin;
}
