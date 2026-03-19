import { createContext, useContext } from "react";
import { RootStore } from "./RootStore";

const rootStore = new RootStore();

export const StoreContext = createContext<RootStore>(rootStore);

export function useStore(): RootStore {
  return useContext(StoreContext);
}

export function useAuthStore() {
  return useStore().authStore;
}

export function useUIStore() {
  return useStore().uiStore;
}

export function useNotificationStore() {
  return useStore().notificationStore;
}

export { rootStore };
export { RootStore } from "./RootStore";
export { AuthStore } from "./AuthStore";
export { UIStore } from "./UIStore";
export { NotificationStore } from "./NotificationStore";
