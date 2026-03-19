import { makeAutoObservable } from "mobx";
import type { RootStore } from "./RootStore";

export interface IUser {
  id: number;
  login: string;
  email: string;
  roles: string[];
  employeeId: number | null;
}

export interface IEmployee {
  id: number;
  firstName: string;
  lastName: string;
  middleName?: string;
  position?: string;
  avatarUrl?: string;
}

export class AuthStore {
  currentUser: IUser | null = null;
  currentEmployee: IEmployee | null = null;
  accessToken: string | null = null;
  refreshToken: string | null = null;

  constructor(_rootStore: RootStore) {
    makeAutoObservable(this);
    this.loadFromStorage();
  }

  get isAuthenticated(): boolean {
    return !!this.accessToken;
  }

  get permissions(): string[] {
    return this.currentUser?.roles ?? [];
  }

  get isAdmin(): boolean {
    return this.permissions.includes("admin");
  }

  get isManager(): boolean {
    return this.permissions.includes("manager");
  }

  get displayName(): string {
    if (!this.currentEmployee) return this.currentUser?.login ?? "";
    const { lastName, firstName } = this.currentEmployee;
    return `${lastName} ${firstName}`;
  }

  get shortName(): string {
    if (!this.currentEmployee) return this.currentUser?.login ?? "";
    const { lastName, firstName } = this.currentEmployee;
    return `${lastName} ${firstName.charAt(0)}.`;
  }

  setAuth(data: {
    accessToken: string;
    refreshToken: string;
    user: IUser;
    employee: IEmployee | null;
  }) {
    this.accessToken = data.accessToken;
    this.refreshToken = data.refreshToken;
    this.currentUser = data.user;
    this.currentEmployee = data.employee;
    this.saveToStorage();
  }

  logout() {
    this.accessToken = null;
    this.refreshToken = null;
    this.currentUser = null;
    this.currentEmployee = null;
    localStorage.removeItem("auth");
  }

  private loadFromStorage() {
    try {
      const stored = localStorage.getItem("auth");
      if (!stored) return;
      const data = JSON.parse(stored);
      this.accessToken = data.accessToken ?? null;
      this.refreshToken = data.refreshToken ?? null;
      this.currentUser = data.user ?? null;
      this.currentEmployee = data.employee ?? null;
    } catch {
      localStorage.removeItem("auth");
    }
  }

  private saveToStorage() {
    localStorage.setItem(
      "auth",
      JSON.stringify({
        accessToken: this.accessToken,
        refreshToken: this.refreshToken,
        user: this.currentUser,
        employee: this.currentEmployee,
      })
    );
  }
}
