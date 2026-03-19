import type { NotificationProvider } from "@refinedev/core";

export const notificationProvider: NotificationProvider = {
  open: ({ message, type, description }) => {
    // Will be replaced with MUI Snackbar integration
    // For now, using a simple approach that the App component will handle
    const event = new CustomEvent("refine-notification", {
      detail: { message, type, description },
    });
    window.dispatchEvent(event);
  },
  close: () => {
    // handled by snackbar auto-hide
  },
};
