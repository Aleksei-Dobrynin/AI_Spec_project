import { AuthStore } from "./AuthStore";
import { UIStore } from "./UIStore";
import { NotificationStore } from "./NotificationStore";

export class RootStore {
  authStore: AuthStore;
  uiStore: UIStore;
  notificationStore: NotificationStore;

  constructor() {
    this.authStore = new AuthStore(this);
    this.uiStore = new UIStore(this);
    this.notificationStore = new NotificationStore(this);
  }
}
