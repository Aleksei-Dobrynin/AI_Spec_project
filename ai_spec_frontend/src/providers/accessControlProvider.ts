import type { AccessControlProvider } from "@refinedev/core";
import { rootStore } from "@/stores";

export const accessControlProvider: AccessControlProvider = {
  can: async ({ resource, action }) => {
    const roles = rootStore.authStore.permissions;

    // Admins can do everything
    if (roles.includes("admin")) {
      return { can: true };
    }

    // Define role-based access rules
    const restrictedResources: Record<string, string[]> = {
      users: ["admin"],
      roles: ["admin"],
      audit: ["admin"],
      "notif-settings": ["admin"],
    };

    const allowedRoles = restrictedResources[resource ?? ""];
    if (allowedRoles && !allowedRoles.some((r) => roles.includes(r))) {
      return { can: false, reason: "Нет прав доступа" };
    }

    // Settings-level resources: admin + manager
    const managerResources: Record<string, string[]> = {
      templates: ["admin", "manager"],
      references: ["admin", "manager"],
    };

    const managerAllowed = managerResources[resource ?? ""];
    if (
      managerAllowed &&
      action === "create" &&
      !managerAllowed.some((r) => roles.includes(r))
    ) {
      return { can: false, reason: "Нет прав доступа" };
    }

    return { can: true };
  },
};
