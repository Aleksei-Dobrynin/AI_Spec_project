import { makeAutoObservable } from "mobx";
import type { RootStore } from "./RootStore";

export interface INotification {
  id: number;
  title: string;
  message: string;
  isRead: boolean;
  createdAt: string;
  link?: string;
}

export class NotificationStore {
  notifications: INotification[] = [];
  panelOpen = false;

  constructor(_rootStore: RootStore) {
    makeAutoObservable(this);
  }

  get unreadCount(): number {
    return this.notifications.filter((n) => !n.isRead).length;
  }

  togglePanel() {
    this.panelOpen = !this.panelOpen;
  }

  setPanelOpen(open: boolean) {
    this.panelOpen = open;
  }

  setNotifications(items: INotification[]) {
    this.notifications = items;
  }

  markAsRead(id: number) {
    const notif = this.notifications.find((n) => n.id === id);
    if (notif) notif.isRead = true;
  }

  markAllRead() {
    this.notifications.forEach((n) => (n.isRead = true));
  }
}
