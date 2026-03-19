# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

ArchiCRM — CRM system for an architectural/construction company (Bishkek, Kyrgyzstan). This is the **frontend** repository. The backend is a separate C# .NET 8 API with PostgreSQL.

**Language:** Russian (UI labels, validation messages, all user-facing text are in Russian).

## Tech Stack

- **Framework:** Refine 5 + React 18
- **UI:** MUI 7 (`@mui/material`, `@mui/x-data-grid`, `@mui/x-date-pickers`)
- **State:** MobX 6 (`mobx-react-lite` bindings)
- **Forms:** react-hook-form 7 + Zod 4 validation
- **Build:** Vite 8, TypeScript 5 (strict mode)
- **Routing:** `@refinedev/react-router` + `react-router-dom` v6
- **HTTP:** Axios with interceptors (JWT Bearer auth)
- **Icons:** lucide-react
- **Dates:** dayjs (format: DD.MM.YYYY)
- **Money format:** "1 500 000 сом" (space-separated thousands, KGS currency) — see `src/utils/formatMoney.ts`

## Commands

```bash
npm run dev          # Start Vite dev server (port 3000)
npm run build        # tsc + Vite production build
npm run preview      # Preview production build
npm run lint         # ESLint (src/)
npm run lint:fix     # ESLint with auto-fix
npm run typecheck    # tsc --noEmit
npm run test         # Vitest unit tests
npm run test:watch   # Vitest in watch mode
npm run test:cov     # Vitest with coverage
npm run e2e          # Cypress E2E tests
npm run e2e:open     # Cypress interactive mode
```

## Architecture

### Path Aliases

`@/` maps to `src/` (configured in both `tsconfig.json` and `vite.config.ts`).

### Refine Resource Pattern

Every CRUD entity is a Refine resource defined in `App.tsx`. Pages follow `List`, `Show`, `Create` naming. Data fetching uses Refine hooks (`useList`, `useShow`, `useCreate`, `useUpdate`, `useDelete`). The `dataProvider` (`src/providers/dataProvider.ts`) connects to the .NET backend REST API at `VITE_API_URL`.

### MobX Stores (src/stores/)

Only for **cross-cutting concerns** — not for entity data (that's Refine's job):
- `RootStore` — composes all stores, provided via React context (`StoreContext`)
- `AuthStore` — current user, tokens, permissions; persists to `localStorage.auth`
- `UIStore` — sidebar state, dark/light theme, mobile menu; persists to `localStorage.ui`
- `NotificationStore` — bell panel items, unread count

Access stores in components via hooks: `useStore()`, `useAuthStore()`, `useUIStore()`, `useNotificationStore()` from `@/stores`.

### Provider Layer (src/providers/)

- `authProvider.ts` — Refine AuthProvider (JWT login/logout/check/getIdentity/getPermissions)
- `dataProvider.ts` — Refine DataProvider (REST: getList, getOne, create, update, deleteOne)
- `axiosInstance.ts` — Axios instance with JWT interceptor + automatic token refresh on 401
- `accessControlProvider.ts` — Role-based access (admin, manager, architect, office, sales)
- `notificationProvider.ts` — CustomEvent-based bridge to MUI Snackbar in App.tsx

### Notification System

`notificationProvider` dispatches `CustomEvent("refine-notification")` events. `App.tsx` (AppContent) listens and renders MUI `<Snackbar>`. To show a toast from anywhere:
```typescript
window.dispatchEvent(new CustomEvent("refine-notification", {
  detail: { message: "Текст", type: "success" | "error" | "info" | "warning" }
}));
```

### Form Pattern

Forms use react-hook-form + Zod schemas (in `src/schemas/`). Backend 422 errors map field-level errors to `setError()` via `src/utils/errorHandler.ts`. Validation messages are in Russian.

### Layout System

`AppLayout.tsx` wraps authenticated pages: `<Sidebar>` on desktop, `<MobileDrawer>` on mobile (<900px), `<Header>` with search/theme/bell/avatar. Navigation config is in `src/config/navigation.ts` (`NAV_GROUPS` array). Sidebar widths: 248px expanded, 60px collapsed (constants in `src/config/constants.ts`).

## Module Structure (12 modules, 45 forms)

Each form has a unique ID: `M{module}.F{number}` (referenced in specs and code comments).

| Module | Pages dir | Key entities |
|--------|-----------|-------------|
| M1: Objects | `pages/objects/` | Construction objects, types, statuses |
| M2: Counterparties | `pages/counterparties/` | Organizations, persons, bank accounts |
| M3: Contracts | `pages/contracts/` | Contracts (5-step wizard), amendments, acceptance acts |
| M4: Templates | `pages/templates/` | Service templates, stage templates |
| M5: Execution | `pages/execution/` | Stage groups, stage items, documents |
| M6: Finance | `pages/finance/` | Payment schedule, invoices, payments |
| M7: Tasks | `pages/tasks/` | Tasks (list + Kanban), meetings, comments |
| M8: Organization | `pages/organization/` | Company, departments (tree), employees |
| M9: Notifications | `pages/notifications/` | Notification channels, templates |
| M10: Auth | `pages/settings/` | Users, roles, permissions matrix |
| M11: Settings | `pages/settings/` | Reference tables, audit log |
| M12: Dashboard | `pages/dashboard/` | 6 sub-dashboards |

## Key Patterns

### API Error Handling

Axios interceptor in `axiosInstance.ts` handles: 401→token refresh→retry (or logout), 403→toast "Нет прав доступа", 500→Sentry+toast. Error response format: `{ code, message, errors: { field: [messages] }, traceId }`.

### Auth Flow

Login → POST `/api/auth/login` → store JWT in `localStorage.auth` + AuthStore. Axios attaches `Authorization: Bearer` header. On 401 → try refresh via `/api/auth/refresh` (with queue for concurrent requests) → if fails, redirect to `/login`.

### Backend API Convention

Standard REST: `GET /api/{resource}` (paged list), `GET /api/{resource}/{id}`, `POST`, `PUT`, `DELETE` (soft delete). Pagination params: `page`, `pageSize`, `sort`, `filter`. Response: `{ items, total, page }`.

### Testing Conventions

- Every interactive element must have `data-cy="[page]-[element]-[action?]"` attribute
- Unit tests: Vitest + React Testing Library (stores, utils, pure components)
- E2E tests: Cypress (auth, objects, contracts, tasks, finance flows)

### Responsive Breakpoints

xs: 0–599px (single column, hamburger), sm: 600–899px, md: 900–1199px (collapsible sidebar), lg: 1200+ (full layout). Sidebar: 248px expanded / 60px collapsed / hidden on mobile with overlay drawer.

### Theming

Dark mode by default. Theme toggle in UIStore. Theme defined in `src/styles/theme.ts`. Colors: primary `#4f8cff`, secondary `#7c5cfc`, success `#22c55e`, warning `#f59e0b`, error `#ef4444`. Font: Inter.

## Environment Variables

```
VITE_API_URL           # Backend API base URL (default: http://localhost:5000/api)
VITE_SENTRY_DSN        # Sentry error tracking
VITE_ENV               # Environment name
VITE_GRAFANA_LOKI_URL  # Logging endpoint
VITE_MAP_CENTER_LAT    # Map default center (42.8746)
VITE_MAP_CENTER_LNG    # Map default center (74.5698)
VITE_MAP_DEFAULT_ZOOM  # Map default zoom (13)
```

## Spec Documents

Full specifications are in `docs/`:
- `docs/specs/FRONTEND_SPEC.md` — tech stack, project structure, code patterns
- `docs/specs/UX_FORMS_SPECIFICATION_v2.md` — all 45 forms with fields, validation, layouts
- `docs/specs/BACKEND_SPEC.md` — API endpoints, DB schema, error handling
- `docs/tasks/frontend/FRONTEND_PHASE_*.md` — implementation phases (00–12)
- `docs/tasks/backend/BACKEND_PHASE_*.md` — backend implementation phases

## Current Progress

**Phase 0 (Complete):** Project scaffolding, login page, app layout (sidebar/header/mobile drawer), roles matrix (M10.F03), user list (M10.F01), user modal (M10.F02).
