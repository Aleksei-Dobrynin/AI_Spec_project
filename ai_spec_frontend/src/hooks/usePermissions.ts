import { useAuthStore } from "@/stores";

/**
 * Role-based UI guard hook. Returns permission check functions.
 */
export function usePermissions() {
  const authStore = useAuthStore();

  return {
    permissions: authStore.permissions,
    isAdmin: authStore.isAdmin,
    isManager: authStore.isManager,
    hasRole: (role: string) => authStore.permissions.includes(role),
    hasAnyRole: (...roles: string[]) =>
      roles.some((r) => authStore.permissions.includes(r)),
  };
}
