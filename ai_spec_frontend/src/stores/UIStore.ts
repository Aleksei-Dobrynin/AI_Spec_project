import { makeAutoObservable } from "mobx";
import type { RootStore } from "./RootStore";

export class UIStore {
  sidebarCollapsed = false;
  darkMode = true;
  mobileMenuOpen = false;

  constructor(_rootStore: RootStore) {
    makeAutoObservable(this);
    this.loadFromStorage();
  }

  toggleSidebar() {
    this.sidebarCollapsed = !this.sidebarCollapsed;
    this.saveToStorage();
  }

  setSidebarCollapsed(value: boolean) {
    this.sidebarCollapsed = value;
    this.saveToStorage();
  }

  toggleTheme() {
    this.darkMode = !this.darkMode;
    this.saveToStorage();
  }

  setMobileMenuOpen(open: boolean) {
    this.mobileMenuOpen = open;
  }

  private loadFromStorage() {
    try {
      const stored = localStorage.getItem("ui");
      if (!stored) return;
      const data = JSON.parse(stored);
      this.sidebarCollapsed = data.sidebarCollapsed ?? false;
      this.darkMode = data.darkMode ?? true;
    } catch {
      /* ignore */
    }
  }

  private saveToStorage() {
    localStorage.setItem(
      "ui",
      JSON.stringify({
        sidebarCollapsed: this.sidebarCollapsed,
        darkMode: this.darkMode,
      })
    );
  }
}
