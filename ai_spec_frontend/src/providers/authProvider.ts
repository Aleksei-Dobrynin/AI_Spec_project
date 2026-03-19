import type { AuthProvider } from "@refinedev/core";
import { axiosInstance } from "./axiosInstance";
import { rootStore } from "@/stores";

/**
 * DEV_MODE = true  → мок-авторизация (без бэкенда)
 * DEV_MODE = false → реальная авторизация через API
 */
const DEV_MODE = false;

// Мок-данные для разработки без бэкенда
const MOCK_USERS: Record<string, { password: string; roles: string[]; name: string }> = {
  admin:    { password: "admin123", roles: ["admin"],     name: "Администратор" },
  "a.ivanov": { password: "pass123",  roles: ["architect"], name: "Иванов Алексей" },
  "p.petrov": { password: "pass123",  roles: ["manager"],  name: "Петров Павел" },
};

function createMockToken(login: string): string {
  const header = btoa(JSON.stringify({ alg: "HS256", typ: "JWT" }));
  const payload = btoa(JSON.stringify({
    sub: login,
    exp: Math.floor(Date.now() / 1000) + 86400, // 24 часа
    roles: MOCK_USERS[login]?.roles ?? ["admin"],
  }));
  return `${header}.${payload}.mock-signature`;
}

const devAuthProvider: AuthProvider = {
  login: async ({ login, password }: { login: string; password: string }) => {
    const mockUser = MOCK_USERS[login];
    if (!mockUser || mockUser.password !== password) {
      return { success: false, error: { name: "LoginError", message: "Неверный логин или пароль" } };
    }

    const [lastName = "", firstName = ""] = mockUser.name.split(" ");
    rootStore.authStore.setAuth({
      accessToken: createMockToken(login),
      refreshToken: "mock-refresh-token",
      user: {
        id: 1,
        login,
        email: `${login}@archicrm.local`,
        roles: mockUser.roles,
        employeeId: 1,
      },
      employee: {
        id: 1,
        firstName,
        lastName,
        position: mockUser.roles[0] ?? "admin",
      },
    });
    return { success: true, redirectTo: "/" };
  },

  logout: async () => {
    rootStore.authStore.logout();
    return { success: true, redirectTo: "/login" };
  },

  check: async () => {
    return rootStore.authStore.accessToken
      ? { authenticated: true }
      : { authenticated: false, redirectTo: "/login" };
  },

  getPermissions: async () => {
    return rootStore.authStore.permissions;
  },

  getIdentity: async () => {
    const { currentUser, currentEmployee } = rootStore.authStore;
    if (!currentUser) return null;
    return {
      id: currentUser.id,
      name: currentEmployee
        ? `${currentEmployee.lastName} ${currentEmployee.firstName}`
        : currentUser.login,
      avatar: currentEmployee?.avatarUrl,
    };
  },

  onError: async (error) => {
    if (error?.statusCode === 401) {
      return { logout: true, redirectTo: "/login" };
    }
    return { error };
  },
};

const realAuthProvider: AuthProvider = {
  login: async ({ login, password }: { login: string; password: string }) => {
    try {
      const { data } = await axiosInstance.post("/auth/login", { login, password });
      rootStore.authStore.setAuth({
        accessToken: data.accessToken,
        refreshToken: data.refreshToken,
        user: data.user,
        employee: data.employee,
      });
      return { success: true, redirectTo: "/" };
    } catch (error: any) {
      const status = error?.response?.status;
      let message = "Неверный логин или пароль";
      if (status === 403) message = "Учётная запись заблокирована";
      else if (!error?.response) message = "Сервер недоступен. Проверьте подключение.";
      return { success: false, error: { name: "LoginError", message } };
    }
  },

  logout: async () => {
    try { await axiosInstance.post("/auth/logout"); } catch { /* ignore */ }
    rootStore.authStore.logout();
    return { success: true, redirectTo: "/login" };
  },

  check: async () => {
    const token = rootStore.authStore.accessToken;
    if (!token) return { authenticated: false, redirectTo: "/login" };
    try {
      const payload = JSON.parse(atob(token.split(".")[1]!));
      if (payload.exp * 1000 < Date.now()) return { authenticated: false, redirectTo: "/login" };
    } catch {
      return { authenticated: false, redirectTo: "/login" };
    }
    return { authenticated: true };
  },

  getPermissions: async () => rootStore.authStore.permissions,

  getIdentity: async () => {
    const { currentUser, currentEmployee } = rootStore.authStore;
    if (!currentUser) return null;
    return {
      id: currentUser.id,
      name: currentEmployee
        ? `${currentEmployee.lastName} ${currentEmployee.firstName}`
        : currentUser.login,
      avatar: currentEmployee?.avatarUrl,
    };
  },

  onError: async (error) => {
    if (error?.statusCode === 401) return { logout: true, redirectTo: "/login" };
    return { error };
  },
};

export const authProvider: AuthProvider = DEV_MODE ? devAuthProvider : realAuthProvider;
