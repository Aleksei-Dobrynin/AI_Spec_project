import { RootStore } from '@/stores/RootStore';
import { AuthStore } from '@/stores/AuthStore';
import { UIStore } from '@/stores/UIStore';
import { NotificationStore } from '@/stores/NotificationStore';

describe('RootStore', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('creates all sub-stores', () => {
    const rootStore = new RootStore();

    expect(rootStore.authStore).toBeInstanceOf(AuthStore);
    expect(rootStore.uiStore).toBeInstanceOf(UIStore);
    expect(rootStore.notificationStore).toBeInstanceOf(NotificationStore);
  });

  it('sub-stores are accessible and functional', () => {
    const rootStore = new RootStore();

    // Verify each sub-store is a distinct object with expected properties
    expect(rootStore.authStore).toBeDefined();
    expect(rootStore.uiStore).toBeDefined();
    expect(rootStore.notificationStore).toBeDefined();

    // Verify sub-stores work independently
    expect(rootStore.authStore.isAuthenticated).toBe(false);
    expect(rootStore.uiStore.darkMode).toBe(true);
    expect(rootStore.notificationStore.notifications).toEqual([]);
  });
});
