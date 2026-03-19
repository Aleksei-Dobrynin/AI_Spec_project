# ArchiCRM — Frontend: Паттерны (ошибки, тесты, responsive, auth, i18n)

> **Version:** 2.0
> **Выделено из:** FRONTEND_SPEC.md (секции 4–10 + i18n)

## 4. Error Handling

### 4.1 HTTP Error Mapping

| Code | Meaning | Frontend Behavior |
|------|---------|------------------|
| 400 | Bad Request (validation) | Show field-level errors from response body |
| 401 | Unauthorized | Redirect to /login, clear tokens |
| 403 | Forbidden | Show "Нет прав доступа" toast, hide action buttons |
| 404 | Not Found | Show "Не найдено" page with back button |
| 409 | Conflict | Show "Конфликт данных" dialog (e.g., concurrent edit) |
| 422 | Unprocessable Entity | Show business logic errors (e.g., "Сумма платежей ≠ сумме контракта") |
| 500 | Server Error | Show generic error, log to Sentry |

### 4.2 Axios Interceptor

```typescript
// providers/dataProvider.ts
axios.interceptors.response.use(
  response => response,
  error => {
    const status = error.response?.status;
    
    if (status === 401) {
      authStore.logout();
      window.location.href = '/login';
    }
    
    if (status === 403) {
      notification.error({ message: "Нет прав доступа" });
    }

    if (status >= 500) {
      Sentry.captureException(error);
      notification.error({ message: "Ошибка сервера. Попробуйте позже." });
    }

    return Promise.reject(error);
  }
);
```

### 4.3 Form Validation Error Display

```typescript
// Backend returns 422:
// { errors: { "totalAmount": ["Must be positive"], "customerId": ["Required"] } }

// Frontend maps to react-hook-form:
if (status === 422) {
  const fieldErrors = response.data.errors;
  Object.entries(fieldErrors).forEach(([field, messages]) => {
    setError(field, { type: 'server', message: messages[0] });
  });
}
```

---

## 5. Logging & Monitoring

### 5.1 Sentry Integration

```typescript
// main.tsx
Sentry.init({
  dsn: process.env.VITE_SENTRY_DSN,
  environment: process.env.VITE_ENV,
  integrations: [
    Sentry.browserTracingIntegration(),
    Sentry.replayIntegration(),
  ],
  tracesSampleRate: 0.2,
  replaysSessionSampleRate: 0.1,
});
```

### 5.2 Custom Logger (Grafana Loki)

```typescript
// utils/logger.ts
class Logger {
  private static instance: Logger;

  info(message: string, context?: Record<string, any>) {
    console.info(`[INFO] ${message}`, context);
    this.sendToLoki('info', message, context);
  }

  warn(message: string, context?: Record<string, any>) {
    console.warn(`[WARN] ${message}`, context);
    this.sendToLoki('warn', message, context);
  }

  error(message: string, error?: Error, context?: Record<string, any>) {
    console.error(`[ERROR] ${message}`, error, context);
    Sentry.captureException(error || new Error(message));
    this.sendToLoki('error', message, { ...context, stack: error?.stack });
  }

  private async sendToLoki(level: string, message: string, context?: Record<string, any>) {
    // POST to /api/logs endpoint → forwarded to Grafana Loki
  }
}

export const logger = Logger.getInstance();
```

---

## 6. Testing Strategy

### 6.1 Unit Tests (Vitest + React Testing Library)

| What | Coverage Target | Example |
|------|----------------|---------|
| MobX stores | 90% | AuthStore.login(), UIStore.toggleSidebar() |
| Utility functions | 95% | formatMoney(), formatDate(), permissions |
| Form schemas (Zod) | 100% | All validation schemas |
| Components (pure) | 80% | Ava, StatusBadge, MoneyDisplay, ProgressBar |

```bash
npx vitest run --coverage
```

### 6.2 E2E Tests (Cypress)

| Suite | Scenarios |
|-------|-----------|
| `auth.cy.ts` | Login success, login failure, logout, token refresh, role redirect |
| `objects.cy.ts` | Create object (3-step wizard), view card, map, filter registry |
| `contracts.cy.ts` | Create contract (5-step wizard), inline creation of object + counterparty, view stages, payment schedule |
| `tasks.cy.ts` | Create task, Kanban drag, comments, filter, meeting task creation |
| `finance.cy.ts` | Create invoice, register payment, dashboard KPIs |

```typescript
// cypress/e2e/contracts.cy.ts
describe('Contract Creation Wizard', () => {
  beforeEach(() => cy.login('admin', 'admin123'));

  it('should create contract with inline object creation', () => {
    cy.visit('/contracts/new');
    // Step 1
    cy.get('[data-cy=contract-number]').should('have.value');
    cy.get('[data-cy=object-select]').click();
    cy.get('[data-cy=create-object-btn]').click();
    cy.get('[data-cy=inline-object-name]').type('ЖК «Тест»');
    cy.get('[data-cy=inline-object-save]').click();
    cy.get('[data-cy=object-select]').should('contain', 'ЖК «Тест»');
    // ... steps 2-5
  });
});
```

### 6.3 data-cy Attributes Convention

Every interactive element must have a `data-cy` attribute:

```
data-cy="[page]-[element]-[action?]"
Examples:
  data-cy="login-username-input"
  data-cy="object-list-create-btn"
  data-cy="contract-wizard-step2-customer-select"
  data-cy="task-kanban-card-{id}"
  data-cy="sidebar-toggle-btn"
```

---

## 7. Responsive Design

### 7.1 Breakpoints (MUI)

| Breakpoint | Width | Layout |
|-----------|-------|--------|
| `xs` | 0–599px | Single column, hamburger menu, stacked cards |
| `sm` | 600–899px | 2-column stats, hamburger menu |
| `md` | 900–1199px | Full sidebar (collapsible), 2-column grid |
| `lg` | 1200+ | Full layout, all columns visible |

### 7.2 Sidebar Behavior

| Screen | Default State | Toggle |
|--------|--------------|--------|
| Desktop (lg+) | Expanded (248px) | Collapse to icon-only (60px) via toggle button |
| Tablet (md) | Collapsed (60px) | Expand on hover or click |
| Mobile (xs, sm) | Hidden (off-screen) | Hamburger → slide-in overlay + backdrop |

### 7.3 Mobile-Specific Adaptations

- Tables: horizontal scroll with sticky first column
- Modals: full-screen on mobile (maxWidth: '100vw')
- Forms: single column grid (`.fr`, `.fr3` → 1 column)
- Kanban: horizontal scroll, narrower cards
- Dashboard stat cards: 2 columns (xs: 1 column)

---

## 8. Authentication Flow

```
1. User opens / → check localStorage for accessToken
2. If no token → redirect to /login
3. Login form → POST /api/auth/login { login, password }
4. Backend returns { accessToken, refreshToken, expiresIn }
5. Store tokens in localStorage + MobX AuthStore
6. axios interceptor attaches Authorization: Bearer {accessToken}
7. On 401 → try refresh (POST /api/auth/refresh { refreshToken })
8. If refresh fails → redirect to /login, clear tokens
```

---

## 9. Theming

### Dark / Light Mode

```typescript
// styles/theme.ts
export const getTheme = (mode: 'light' | 'dark') =>
  createTheme({
    palette: {
      mode,
      primary: { main: '#4f8cff' },
      secondary: { main: '#7c5cfc' },
      success: { main: '#22c55e' },
      warning: { main: '#f59e0b' },
      error: { main: '#ef4444' },
      background: {
        default: mode === 'dark' ? '#0f1117' : '#f8f9fc',
        paper: mode === 'dark' ? '#181a20' : '#ffffff',
      },
    },
    typography: {
      fontFamily: '"Inter", "Segoe UI", sans-serif',
      fontWeightMedium: 500,
    },
    shape: { borderRadius: 8 },
  });
```

---

## 10. Environment Variables

```env
VITE_API_URL=http://localhost:5000/api
VITE_SENTRY_DSN=https://xxx@sentry.io/xxx
VITE_ENV=development
VITE_GRAFANA_LOKI_URL=http://localhost:3100
VITE_MAP_CENTER_LAT=42.8746
VITE_MAP_CENTER_LNG=74.5698
VITE_MAP_DEFAULT_ZOOM=13
```

---

## Internationalization (i18n)

### Overview

ArchiCRM supports **Russian** (primary) and **English** languages. Russian is the fallback language. Language preference is persisted in `localStorage` under key `archcrm_lang`.

### Architecture

| File | Purpose |
|------|---------|
| `src/i18n/index.ts` | i18next initialization with LanguageDetector, dayjs locale sync |
| `src/locales/ru/translation.json` | Russian translations (~200 keys) |
| `src/locales/en/translation.json` | English translations (~200 keys) |
| `src/providers/i18nProvider.ts` | Refine i18nProvider adapter (`translate`, `changeLocale`, `getLocale`) |
| `src/components/common/LanguageSwitcher.tsx` | Flag toggle button (🇷🇺/🇬🇧) in Header |

### Key Design Decisions

- **Static JSON imports** — translations are bundled with the app, no async loading needed
- **`fallbackLng: "ru"`** — Russian is primary, English is secondary
- **Navigation labels as keys** — `navigation.ts` stores i18n keys (e.g., `"nav.items.dashboard"`), `Sidebar.tsx` calls `t()`
- **Emoji flags** (🇷🇺/🇬🇧) — no SVG assets needed, render natively
- **LanguageSwitcher placement** — between theme toggle and notification bell in Header
- **Reference seed data stays untranslated** — comes from backend DB, not translated
- **dayjs locale synced** — `i18n.on("languageChanged")` updates dayjs locale

### Translation Key Structure

```
common.*             — shared buttons/labels (save, cancel, create, edit, delete, search)
nav.groups.*         — sidebar group labels (main, core, organization, settings)
nav.items.*          — sidebar menu items (dashboard, objects, contracts...)
header.*             — header bar
login.*              — login page
dashboard.*          — dashboard placeholder
users.*              — M10.F01 + M10.F02
roles.*              — M10.F03
refs.*               — M11.F01
company.*            — M8.F03
employees.*          — M8.F01 + M8.F02
departments.*        — M8.F04
validation.*         — shared validation messages
passwordStrength.*   — password strength labels
currency.*           — locale-aware currency suffix
placeholder.*        — placeholder route messages
```

### Adding Translations for New Modules

When implementing new pages/modules:

1. Add translation keys to both `src/locales/ru/translation.json` and `src/locales/en/translation.json`
2. Use `useTranslation()` hook in components: `const { t } = useTranslation();`
3. Replace all hardcoded Russian strings with `t("key")` calls
4. For arrays used in column definitions or select options, wrap with `useMemo` keyed on `t`
5. Keep backend-sourced data (reference names, user-entered text) untranslated

### Locale-Aware Utilities

- `formatMoney()` — uses `t("currency.suffix")` for currency label (сом/KGS)
- `formatDate()` / `formatDateTime()` — uses locale-aware format (DD.MM.YYYY vs MM/DD/YYYY)
