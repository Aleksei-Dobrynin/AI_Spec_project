import { useAuthStore } from "@/stores";

/**
 * Returns the current user's linked employee record (or null).
 */
export function useCurrentEmployee() {
  const authStore = useAuthStore();
  return authStore.currentEmployee;
}
