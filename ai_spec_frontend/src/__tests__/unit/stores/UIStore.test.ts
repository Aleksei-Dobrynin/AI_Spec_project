import { RootStore } from '@/stores/RootStore';
import { UIStore } from '@/stores/UIStore';

describe('UIStore', () => {
  let rootStore: RootStore;
  let uiStore: UIStore;

  beforeEach(() => {
    localStorage.clear();
    rootStore = new RootStore();
    uiStore = rootStore.uiStore;
  });

  // -----------------------------------------------------------------------
  // Defaults
  // -----------------------------------------------------------------------
  describe('default values', () => {
    it('has darkMode=true, sidebarCollapsed=false, mobileMenuOpen=false', () => {
      expect(uiStore.darkMode).toBe(true);
      expect(uiStore.sidebarCollapsed).toBe(false);
      expect(uiStore.mobileMenuOpen).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // toggleSidebar
  // -----------------------------------------------------------------------
  describe('toggleSidebar', () => {
    it('toggles sidebarCollapsed and persists to localStorage', () => {
      expect(uiStore.sidebarCollapsed).toBe(false);

      uiStore.toggleSidebar();

      expect(uiStore.sidebarCollapsed).toBe(true);
      const stored = JSON.parse(localStorage.getItem('ui')!);
      expect(stored.sidebarCollapsed).toBe(true);

      uiStore.toggleSidebar();

      expect(uiStore.sidebarCollapsed).toBe(false);
      const stored2 = JSON.parse(localStorage.getItem('ui')!);
      expect(stored2.sidebarCollapsed).toBe(false);
    });
  });

  // -----------------------------------------------------------------------
  // toggleTheme
  // -----------------------------------------------------------------------
  describe('toggleTheme', () => {
    it('toggles darkMode and persists to localStorage', () => {
      expect(uiStore.darkMode).toBe(true);

      uiStore.toggleTheme();

      expect(uiStore.darkMode).toBe(false);
      const stored = JSON.parse(localStorage.getItem('ui')!);
      expect(stored.darkMode).toBe(false);

      uiStore.toggleTheme();

      expect(uiStore.darkMode).toBe(true);
      const stored2 = JSON.parse(localStorage.getItem('ui')!);
      expect(stored2.darkMode).toBe(true);
    });
  });

  // -----------------------------------------------------------------------
  // setMobileMenuOpen
  // -----------------------------------------------------------------------
  describe('setMobileMenuOpen', () => {
    it('sets value but does NOT persist to localStorage', () => {
      uiStore.setMobileMenuOpen(true);

      expect(uiStore.mobileMenuOpen).toBe(true);
      // mobileMenuOpen is NOT included in saveToStorage
      const stored = localStorage.getItem('ui');
      if (stored) {
        const data = JSON.parse(stored);
        expect(data.mobileMenuOpen).toBeUndefined();
      }
    });
  });

  // -----------------------------------------------------------------------
  // setSidebarCollapsed
  // -----------------------------------------------------------------------
  describe('setSidebarCollapsed', () => {
    it('sets value and persists to localStorage', () => {
      uiStore.setSidebarCollapsed(true);

      expect(uiStore.sidebarCollapsed).toBe(true);
      const stored = JSON.parse(localStorage.getItem('ui')!);
      expect(stored.sidebarCollapsed).toBe(true);
    });
  });

  // -----------------------------------------------------------------------
  // loadFromStorage
  // -----------------------------------------------------------------------
  describe('loadFromStorage', () => {
    it('restores sidebar and darkMode from localStorage on construction', () => {
      localStorage.setItem(
        'ui',
        JSON.stringify({
          sidebarCollapsed: true,
          darkMode: false,
        }),
      );

      const freshStore = new RootStore();

      expect(freshStore.uiStore.sidebarCollapsed).toBe(true);
      expect(freshStore.uiStore.darkMode).toBe(false);
      // mobileMenuOpen should always start as false (not persisted)
      expect(freshStore.uiStore.mobileMenuOpen).toBe(false);
    });

    it('uses defaults when localStorage is empty', () => {
      const freshStore = new RootStore();

      expect(freshStore.uiStore.sidebarCollapsed).toBe(false);
      expect(freshStore.uiStore.darkMode).toBe(true);
    });
  });
});
