import { RootStore } from '@/stores/RootStore';
import { NotificationStore, INotification } from '@/stores/NotificationStore';
import { buildNotification, resetFactoryCounters } from '../../utils/factories';

describe('NotificationStore', () => {
  let rootStore: RootStore;
  let notifStore: NotificationStore;

  beforeEach(() => {
    localStorage.clear();
    resetFactoryCounters();
    rootStore = new RootStore();
    notifStore = rootStore.notificationStore;
  });

  // -----------------------------------------------------------------------
  // Initial state
  // -----------------------------------------------------------------------
  describe('initial state', () => {
    it('has empty notifications and panelOpen=false', () => {
      expect(notifStore.notifications).toEqual([]);
      expect(notifStore.panelOpen).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // INotification id type
  // -----------------------------------------------------------------------
  describe('INotification', () => {
    it('id is number type', () => {
      const notification = buildNotification({ id: 42 });

      expect(typeof notification.id).toBe('number');
    });
  });

  // -----------------------------------------------------------------------
  // setNotifications
  // -----------------------------------------------------------------------
  describe('setNotifications', () => {
    it('replaces the notifications array', () => {
      const items: INotification[] = [
        buildNotification({ id: 1, isRead: false }),
        buildNotification({ id: 2, isRead: true }),
      ];

      notifStore.setNotifications(items);

      expect(notifStore.notifications).toHaveLength(2);
      expect(notifStore.notifications[0]!.id).toBe(1);
      expect(notifStore.notifications[1]!.id).toBe(2);
    });
  });

  // -----------------------------------------------------------------------
  // unreadCount
  // -----------------------------------------------------------------------
  describe('unreadCount', () => {
    it('returns correct count of unread notifications', () => {
      notifStore.setNotifications([
        buildNotification({ id: 1, isRead: false }),
        buildNotification({ id: 2, isRead: false }),
        buildNotification({ id: 3, isRead: true }),
      ]);

      expect(notifStore.unreadCount).toBe(2);
    });

    it('returns 0 when all notifications are read', () => {
      notifStore.setNotifications([
        buildNotification({ id: 1, isRead: true }),
        buildNotification({ id: 2, isRead: true }),
      ]);

      expect(notifStore.unreadCount).toBe(0);
    });

    it('returns 0 when notifications array is empty', () => {
      expect(notifStore.unreadCount).toBe(0);
    });
  });

  // -----------------------------------------------------------------------
  // markAsRead
  // -----------------------------------------------------------------------
  describe('markAsRead', () => {
    it('marks a specific notification by id as read', () => {
      notifStore.setNotifications([
        buildNotification({ id: 1, isRead: false }),
        buildNotification({ id: 2, isRead: false }),
      ]);

      notifStore.markAsRead(1);

      expect(notifStore.notifications.find((n) => n.id === 1)!.isRead).toBe(true);
      expect(notifStore.notifications.find((n) => n.id === 2)!.isRead).toBe(false);
    });

    it('does nothing when notification id does not exist', () => {
      notifStore.setNotifications([
        buildNotification({ id: 1, isRead: false }),
      ]);

      notifStore.markAsRead(999);

      expect(notifStore.notifications[0]!.isRead).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // markAllRead
  // -----------------------------------------------------------------------
  describe('markAllRead', () => {
    it('marks all notifications as read', () => {
      notifStore.setNotifications([
        buildNotification({ id: 1, isRead: false }),
        buildNotification({ id: 2, isRead: false }),
        buildNotification({ id: 3, isRead: false }),
      ]);

      notifStore.markAllRead();

      expect(notifStore.notifications.every((n) => n.isRead)).toBe(true);
      expect(notifStore.unreadCount).toBe(0);
    });
  });

  // -----------------------------------------------------------------------
  // togglePanel
  // -----------------------------------------------------------------------
  describe('togglePanel', () => {
    it('toggles panelOpen', () => {
      expect(notifStore.panelOpen).toBe(false);

      notifStore.togglePanel();
      expect(notifStore.panelOpen).toBe(true);

      notifStore.togglePanel();
      expect(notifStore.panelOpen).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // setPanelOpen
  // -----------------------------------------------------------------------
  describe('setPanelOpen', () => {
    it('sets panelOpen to the given value', () => {
      notifStore.setPanelOpen(true);
      expect(notifStore.panelOpen).toBe(true);

      notifStore.setPanelOpen(false);
      expect(notifStore.panelOpen).toBe(false);
    });
  });
});
