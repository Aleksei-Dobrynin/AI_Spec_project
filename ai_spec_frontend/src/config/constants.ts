export const API_URL = import.meta.env.VITE_API_URL || "http://localhost:5159/api";

export const SENTRY_DSN = import.meta.env.VITE_SENTRY_DSN || "";

export const MAP_CENTER = {
  lat: Number(import.meta.env.VITE_MAP_CENTER_LAT) || 42.8746,
  lng: Number(import.meta.env.VITE_MAP_CENTER_LNG) || 74.5698,
  zoom: Number(import.meta.env.VITE_MAP_DEFAULT_ZOOM) || 13,
};

export const SIDEBAR_WIDTH = 248;
export const SIDEBAR_COLLAPSED_WIDTH = 60;

export const ROLES = {
  ADMIN: "admin",
  MANAGER: "manager",
  ARCHITECT: "architect",
  OFFICE: "office",
  SALES: "sales",
} as const;

export const PAGINATION_OPTIONS = [20, 50, 100];
