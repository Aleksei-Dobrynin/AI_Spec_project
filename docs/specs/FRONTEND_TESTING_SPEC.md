# Frontend Testing Specification — ArchiCRM

> Версия: 1.0 | Дата: 2026-03-17 | Покрытие: Фазы 00–03

---

## 1. Стратегия тестирования

### 1.1 Пирамида тестов

| Уровень | Доля | Инструмент | Назначение |
|---------|------|------------|------------|
| Unit | 70% | Vitest | Stores, utils, hooks, providers, schemas |
| Component / Integration | 25% | Vitest + @testing-library/react | Страницы и компоненты с рендерингом |
| E2E | 5% | Cypress | Happy-path сценарии, критические пользовательские потоки |

### 1.2 Целевые метрики покрытия

| Категория | Целевое покрытие |
|-----------|-----------------|
| Stores (`src/stores/`) | ≥ 90% |
| Utils (`src/utils/`) | ≥ 90% |
| Hooks (`src/hooks/`) | ≥ 90% |
| Providers (`src/providers/`) | ≥ 85% |
| Pages (`src/pages/`) | ≥ 80% |
| Components (`src/components/`) | ≥ 80% |
| E2E | Все happy-path потоки |

### 1.3 Стек

- **Unit / Component:** Vitest 4.x, @testing-library/react 16.x, @testing-library/jest-dom 6.x, jsdom 29.x
- **E2E:** Cypress 15.x
- **Моки:** vi.mock (Vitest), NSubstitute-подобный подход через vi.fn()
- **Данные:** Фабрики (factories) для создания тестовых объектов

---

## 2. Инфраструктура тестирования

### 2.1 Файлы конфигурации

#### `vitest.config.ts` (корень ai_spec_frontend/)

```ts
import { defineConfig } from 'vitest/config';
import react from '@vitejs/plugin-react';
import path from 'path';

export default defineConfig({
  plugins: [react()],
  resolve: {
    alias: {
      '@': path.resolve(__dirname, 'src'),
    },
  },
  test: {
    globals: true,
    environment: 'jsdom',
    setupFiles: ['./src/__tests__/setup.ts'],
    include: ['src/__tests__/**/*.test.{ts,tsx}'],
    coverage: {
      provider: 'v8',
      reporter: ['text', 'html', 'lcov'],
      include: ['src/**/*.{ts,tsx}'],
      exclude: [
        'src/**/*.d.ts',
        'src/main.tsx',
        'src/vite-env.d.ts',
        'src/__tests__/**',
        'src/mocks/**',
        'src/types/**',
      ],
      thresholds: {
        statements: 80,
        branches: 75,
        functions: 80,
        lines: 80,
      },
    },
    testIdAttribute: 'data-cy',
  },
});
```

#### `cypress.config.ts` (корень ai_spec_frontend/)

```ts
import { defineConfig } from 'cypress';

export default defineConfig({
  e2e: {
    baseUrl: 'http://localhost:3000',
    viewportWidth: 1280,
    viewportHeight: 720,
    retries: { runMode: 2, openMode: 0 },
    specPattern: 'cypress/e2e/**/*.cy.ts',
    supportFile: 'cypress/support/e2e.ts',
    fixturesFolder: 'cypress/fixtures',
    video: false,
    screenshotOnRunFailure: true,
  },
});
```

### 2.2 Файлы утилит

#### `src/__tests__/setup.ts` — глобальный setup

```ts
import '@testing-library/jest-dom/vitest';
import { cleanup } from '@testing-library/react';
import { afterEach, vi } from 'vitest';

// Очистка DOM после каждого теста
afterEach(() => {
  cleanup();
  localStorage.clear();
  sessionStorage.clear();
});

// Мок localStorage
const localStorageMock = (() => {
  let store: Record<string, string> = {};
  return {
    getItem: vi.fn((key: string) => store[key] ?? null),
    setItem: vi.fn((key: string, value: string) => { store[key] = value; }),
    removeItem: vi.fn((key: string) => { delete store[key]; }),
    clear: vi.fn(() => { store = {}; }),
    get length() { return Object.keys(store).length; },
    key: vi.fn((index: number) => Object.keys(store)[index] ?? null),
  };
})();
Object.defineProperty(window, 'localStorage', { value: localStorageMock });

// Подавление console.error в тестах (опционально)
vi.spyOn(console, 'error').mockImplementation(() => {});

// Мок VITE env
vi.stubEnv('VITE_API_URL', 'http://localhost:5000/api');
vi.stubEnv('VITE_SENTRY_DSN', '');
```

#### `src/__tests__/utils/renderWithProviders.tsx` — render-обёртка

```tsx
import { render, RenderOptions } from '@testing-library/react';
import { ReactElement } from 'react';
import { MemoryRouter } from 'react-router-dom';
import { ThemeProvider } from '@mui/material/styles';
import CssBaseline from '@mui/material/CssBaseline';
import { StoreContext, RootStore } from '@/stores';
import { getTheme } from '@/styles/theme';
import { I18nextProvider } from 'react-i18next';
import i18n from '@/i18n';

interface ProviderOptions extends Omit<RenderOptions, 'wrapper'> {
  store?: RootStore;
  route?: string;
  theme?: 'light' | 'dark';
}

export function renderWithProviders(
  ui: ReactElement,
  {
    store = new RootStore(),
    route = '/',
    theme = 'dark',
    ...renderOptions
  }: ProviderOptions = {},
) {
  function Wrapper({ children }: { children: React.ReactNode }) {
    return (
      <I18nextProvider i18n={i18n}>
        <StoreContext.Provider value={store}>
          <ThemeProvider theme={getTheme(theme)}>
            <CssBaseline />
            <MemoryRouter initialEntries={[route]}>
              {children}
            </MemoryRouter>
          </ThemeProvider>
        </StoreContext.Provider>
      </I18nextProvider>
    );
  }

  return { store, ...render(ui, { wrapper: Wrapper, ...renderOptions }) };
}
```

#### `src/__tests__/utils/factories.ts` — фабрики тестовых данных

```ts
import { IUser, IEmployee } from '@/stores/AuthStore';
import { INotification } from '@/stores/NotificationStore';

let idCounter = 1;
const nextId = () => idCounter++;

export function resetIdCounter() { idCounter = 1; }

export function buildUser(overrides: Partial<IUser> = {}): IUser {
  return {
    id: nextId(),
    login: 'testuser',
    email: 'test@example.com',
    roles: ['admin'],
    permissions: ['objects.read', 'users.read'],
    employeeId: 1,
    ...overrides,
  };
}

export function buildEmployee(overrides: Partial<IEmployee> = {}): IEmployee {
  return {
    id: nextId(),
    firstName: 'Иван',
    lastName: 'Петров',
    middleName: 'Сергеевич',
    position: 'Архитектор',
    avatarUrl: null,
    ...overrides,
  };
}

export function buildNotification(overrides: Partial<INotification> = {}): INotification {
  return {
    id: String(nextId()),
    message: 'Тестовое уведомление',
    type: 'info',
    isRead: false,
    createdAt: new Date().toISOString(),
    ...overrides,
  };
}

export function buildAuthData() {
  return {
    accessToken: 'test-access-token',
    refreshToken: 'test-refresh-token',
    user: buildUser(),
    employee: buildEmployee(),
  };
}
```

#### `src/__tests__/utils/mockAxios.ts` — мок Axios

```ts
import { vi } from 'vitest';

export function createMockAxios() {
  return {
    get: vi.fn(),
    post: vi.fn(),
    put: vi.fn(),
    delete: vi.fn(),
    patch: vi.fn(),
    interceptors: {
      request: { use: vi.fn(), eject: vi.fn() },
      response: { use: vi.fn(), eject: vi.fn() },
    },
    defaults: { headers: { common: {} } },
  };
}
```

#### `cypress/support/e2e.ts` — кастомные команды

```ts
declare global {
  namespace Cypress {
    interface Chainable {
      login(username?: string, password?: string): Chainable<void>;
      getByCy(selector: string): Chainable<JQuery<HTMLElement>>;
    }
  }
}

Cypress.Commands.add('login', (username = 'admin', password = 'admin123') => {
  cy.visit('/login');
  cy.getByCy('login-username-input').clear().type(username);
  cy.getByCy('login-password-input').clear().type(password);
  cy.getByCy('login-submit-btn').click();
  cy.url().should('not.include', '/login');
});

Cypress.Commands.add('getByCy', (selector: string) => {
  return cy.get(`[data-cy="${selector}"]`);
});

export {};
```

#### `cypress/fixtures/` — фикстуры

| Файл | Содержимое |
|------|-----------|
| `users.json` | Массив пользователей (3 записи: admin, a.ivanov, p.petrov) |
| `employees.json` | Массив сотрудников (8 записей из seed) |
| `departments.json` | Дерево отделов (6 записей: arch, struct, eng, fin, sales, admin) |
| `company.json` | Данные компании с bankAccounts[] |
| `roles.json` | 5 ролей: admin, manager, architect, office, sales |
| `references.json` | Объект с ключами по группам справочников |
| `templates.json` | Список шаблонов + детальный шаблон для edit |

---

## 3. Конвенции

### 3.1 Структура каталогов

```
src/__tests__/
├── setup.ts
├── utils/
│   ├── renderWithProviders.tsx
│   ├── factories.ts
│   └── mockAxios.ts
├── unit/
│   ├── stores/
│   │   ├── AuthStore.test.ts
│   │   ├── UIStore.test.ts
│   │   ├── NotificationStore.test.ts
│   │   └── RootStore.test.ts
│   ├── providers/
│   │   ├── authProvider.test.ts
│   │   ├── axiosInstance.test.ts
│   │   ├── dataProvider.test.ts
│   │   ├── accessControlProvider.test.ts
│   │   └── notificationProvider.test.ts
│   ├── hooks/
│   │   ├── usePermissions.test.ts
│   │   ├── useDebounce.test.ts
│   │   ├── useCurrentEmployee.test.ts
│   │   └── useBreakpoint.test.ts
│   └── utils/
│       ├── formatMoney.test.ts
│       ├── formatDate.test.ts
│       ├── errorHandler.test.ts
│       ├── permissions.test.ts
│       └── logger.test.ts
├── components/
│   ├── auth/
│   │   └── LoginPage.test.tsx
│   ├── layout/
│   │   ├── AppLayout.test.tsx
│   │   ├── Header.test.tsx
│   │   ├── Sidebar.test.tsx
│   │   └── MobileDrawer.test.tsx
│   ├── common/
│   │   ├── ArchiLogo.test.tsx
│   │   ├── Ava.test.tsx
│   │   ├── ErrorBoundary.test.tsx
│   │   ├── LanguageSwitcher.test.tsx
│   │   └── ColorPicker.test.tsx
│   ├── settings/
│   │   ├── UserList.test.tsx
│   │   ├── UserModal.test.tsx
│   │   ├── RolesMatrix.test.tsx
│   │   └── ReferenceList.test.tsx
│   ├── organization/
│   │   ├── CompanyCard.test.tsx
│   │   ├── DepartmentTree.test.tsx
│   │   ├── EmployeeList.test.tsx
│   │   └── EmployeeModal.test.tsx
│   └── templates/
│       ├── TemplateList.test.tsx
│       └── TemplateEdit.test.tsx
cypress/
├── e2e/
│   ├── auth/
│   │   └── login.cy.ts
│   ├── layout/
│   │   └── navigation.cy.ts
│   ├── settings/
│   │   ├── users.cy.ts
│   │   ├── roles.cy.ts
│   │   └── references.cy.ts
│   ├── organization/
│   │   ├── company.cy.ts
│   │   ├── departments.cy.ts
│   │   └── employees.cy.ts
│   └── templates/
│       └── templates.cy.ts
├── support/
│   └── e2e.ts
└── fixtures/
    └── *.json
```

### 3.2 Именование тестов

- Файлы: `<Subject>.test.ts(x)` для unit/component, `<flow>.cy.ts` для E2E
- describe-блоки: имя класса/компонента/хука
- it-блоки: описание поведения на русском (т.к. проект на русском) или на английском — единообразно внутри файла

```ts
// Пример для store:
describe('AuthStore', () => {
  describe('setAuth', () => {
    it('should set user and tokens', () => { ... });
    it('should persist to localStorage', () => { ... });
  });
});

// Пример для компонента:
describe('LoginPage', () => {
  it('renders login form with username and password fields', () => { ... });
  it('shows error on invalid credentials', () => { ... });
});
```

### 3.3 Query priority (testing-library)

1. `getByRole` — предпочтительный (доступность)
2. `getByLabelText` — для полей ввода с label
3. `getByText` — для текстовых элементов
4. `getByTestId` (→ `data-cy`) — последний вариант, для динамических элементов

Используем `testIdAttribute: 'data-cy'` в конфигурации Vitest.

### 3.4 Паттерны тестирования

**Stores** — каждый тест создаёт новый экземпляр store:
```ts
let store: AuthStore;
beforeEach(() => { store = new AuthStore(); });
```

**Hooks** — через `renderHook` + wrapper:
```ts
const { result } = renderHook(() => usePermissions(), {
  wrapper: ({ children }) => (
    <StoreContext.Provider value={store}>{children}</StoreContext.Provider>
  ),
});
```

**Utils** — прямой вызов чистых функций, без wrapper.

**Components** — через `renderWithProviders`, моки API через `vi.mock`:
```ts
vi.mock('@/providers/axiosInstance', () => ({
  axiosInstance: createMockAxios(),
}));
```

---

## 4. Тест-спеки для фаз 00–03

> Каждый блок содержит: путь к тестовому файлу → список тест-кейсов.
> Имя в скобках — source-файл, который тестируется.

---

### 4.1 Unit тесты — Stores

#### `src/__tests__/unit/stores/AuthStore.test.ts` → (`src/stores/AuthStore.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `setAuth` — устанавливает currentUser из переданных данных |
| 2 | `setAuth` — устанавливает currentEmployee из переданных данных |
| 3 | `setAuth` — устанавливает accessToken и refreshToken |
| 4 | `setAuth` — сохраняет данные в localStorage (ключ `auth`) |
| 5 | `logout` — очищает currentUser, currentEmployee, accessToken, refreshToken |
| 6 | `logout` — удаляет данные из localStorage |
| 7 | `isAuthenticated` — возвращает true, когда accessToken установлен |
| 8 | `isAuthenticated` — возвращает false, когда accessToken пуст |
| 9 | `permissions` — возвращает массив permissions из currentUser |
| 10 | `permissions` — возвращает пустой массив, когда currentUser не установлен |
| 11 | `isAdmin` — возвращает true, когда roles содержит 'admin' |
| 12 | `isAdmin` — возвращает false, когда roles не содержит 'admin' |
| 13 | `isManager` — возвращает true, когда roles содержит 'manager' |
| 14 | `displayName` — возвращает FullName из employee (Фамилия Имя Отчество) |
| 15 | `displayName` — возвращает login, когда employee отсутствует |
| 16 | `shortName` — возвращает сокращённое имя (Фамилия И.О.) |
| 17 | Конструктор — восстанавливает данные из localStorage при создании |

**Итого: 17 кейсов**

#### `src/__tests__/unit/stores/UIStore.test.ts` → (`src/stores/UIStore.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Начальное состояние: `sidebarCollapsed = false`, `darkMode = true`, `mobileMenuOpen = false` |
| 2 | `toggleSidebar` — переключает `sidebarCollapsed` |
| 3 | `setSidebarCollapsed(true)` — устанавливает значение напрямую |
| 4 | `toggleTheme` — переключает `darkMode` |
| 5 | `toggleTheme` — сохраняет состояние в localStorage (ключ `ui`) |
| 6 | `setMobileMenuOpen(true)` — устанавливает `mobileMenuOpen` |
| 7 | Конструктор — восстанавливает `darkMode` и `sidebarCollapsed` из localStorage |

**Итого: 7 кейсов**

#### `src/__tests__/unit/stores/NotificationStore.test.ts` → (`src/stores/NotificationStore.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Начальное состояние: `notifications = []`, `panelOpen = false` |
| 2 | `togglePanel` — переключает `panelOpen` |
| 3 | `setPanelOpen(true)` — устанавливает `panelOpen` напрямую |
| 4 | `setNotifications` — заменяет список уведомлений |
| 5 | `markAsRead(id)` — устанавливает `isRead = true` для конкретного уведомления |
| 6 | `markAsRead(id)` — не изменяет другие уведомления |
| 7 | `markAllRead` — устанавливает `isRead = true` для всех уведомлений |
| 8 | `unreadCount` — возвращает количество непрочитанных уведомлений |

**Итого: 8 кейсов**

#### `src/__tests__/unit/stores/RootStore.test.ts` → (`src/stores/RootStore.ts`, `src/stores/index.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | RootStore — содержит экземпляры AuthStore, UIStore, NotificationStore |
| 2 | Хуки `useAuthStore`, `useUIStore`, `useNotificationStore` — возвращают соответствующие stores из контекста |

**Итого: 2 кейса**

---

### 4.2 Unit тесты — Providers

#### `src/__tests__/unit/providers/authProvider.test.ts` → (`src/providers/authProvider.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `login` — успешный вход с правильными credentials (admin/admin123) |
| 2 | `login` — возвращает ошибку при неправильном пароле |
| 3 | `login` — возвращает ошибку при несуществующем логине |
| 4 | `login` — сохраняет auth-данные в AuthStore при успехе |
| 5 | `logout` — вызывает AuthStore.logout() |
| 6 | `logout` — перенаправляет на /login |
| 7 | `check` — возвращает authenticated: true при наличии токена |
| 8 | `check` — возвращает authenticated: false без токена |
| 9 | `check` — перенаправляет на /login при отсутствии токена |
| 10 | `getPermissions` — возвращает массив разрешений из store |
| 11 | `getIdentity` — возвращает данные пользователя из store |
| 12 | `onError` — возвращает logout для 401 |
| 13 | `onError` — не вызывает logout для 403 |

**Итого: 13 кейсов**

#### `src/__tests__/unit/providers/axiosInstance.test.ts` → (`src/providers/axiosInstance.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Request interceptor — добавляет Authorization header при наличии токена |
| 2 | Request interceptor — не добавляет header при отсутствии токена |
| 3 | Response interceptor — пропускает успешные ответы без изменений |
| 4 | Response interceptor — при 401 пытается обновить токен через /auth/refresh |
| 5 | Response interceptor — при успешном refresh повторяет оригинальный запрос |
| 6 | Response interceptor — при неуспешном refresh перенаправляет на /login |
| 7 | Response interceptor — ставит в очередь параллельные запросы при refresh |
| 8 | Response interceptor — обрабатывает не-401 ошибки как есть |

**Итого: 8 кейсов**

#### `src/__tests__/unit/providers/dataProvider.test.ts` → (`src/providers/dataProvider.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `getList` — отправляет GET с правильными query-параметрами (page, pageSize) |
| 2 | `getList` — маппит sorters в параметр sort |
| 3 | `getList` — маппит filters в query-параметры |
| 4 | `getList` — возвращает { data, total } из ответа API |
| 5 | `getOne` — отправляет GET на /{resource}/{id} |
| 6 | `create` — отправляет POST и возвращает данные |
| 7 | `update` — отправляет PUT на /{resource}/{id} |
| 8 | `deleteOne` — отправляет DELETE на /{resource}/{id} |
| 9 | `getApiUrl` — возвращает base URL |

**Итого: 9 кейсов**

#### `src/__tests__/unit/providers/accessControlProvider.test.ts` → (`src/providers/accessControlProvider.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Admin — имеет доступ ко всем ресурсам |
| 2 | Не-admin — нет доступа к `users` |
| 3 | Не-admin — нет доступа к `roles` |
| 4 | Не-admin — нет доступа к `audit` |
| 5 | Manager — имеет доступ к `templates` (read) |
| 6 | Manager — имеет доступ к `references` (create) |
| 7 | Architect — нет доступа к `references` (create) |

**Итого: 7 кейсов**

#### `src/__tests__/unit/providers/notificationProvider.test.ts` → (`src/providers/notificationProvider.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `open` — диспатчит CustomEvent "refine-notification" с message и type |
| 2 | `open` — передаёт description в событие |
| 3 | `close` — не вызывает ошибку |

**Итого: 3 кейса**

---

### 4.3 Unit тесты — Hooks

#### `src/__tests__/unit/hooks/usePermissions.test.ts` → (`src/hooks/usePermissions.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `permissions` — возвращает массив разрешений из AuthStore |
| 2 | `isAdmin` — true, когда пользователь имеет роль admin |
| 3 | `isAdmin` — false, когда пользователь не имеет роль admin |
| 4 | `isManager` — true, когда пользователь имеет роль manager |
| 5 | `hasRole('architect')` — true, когда роль присутствует |
| 6 | `hasRole('architect')` — false, когда роль отсутствует |
| 7 | `hasAnyRole('admin', 'manager')` — true, если хотя бы одна роль есть |

**Итого: 7 кейсов**

#### `src/__tests__/unit/hooks/useDebounce.test.ts` → (`src/hooks/useDebounce.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Возвращает начальное значение сразу |
| 2 | Не обновляет значение до истечения задержки |
| 3 | Обновляет значение после задержки (по умолчанию 300ms) |
| 4 | Сбрасывает таймер при быстрых последовательных изменениях |
| 5 | Работает с кастомной задержкой |

**Итого: 5 кейсов**

#### `src/__tests__/unit/hooks/useCurrentEmployee.test.ts` → (`src/hooks/useCurrentEmployee.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Возвращает currentEmployee из AuthStore |
| 2 | Возвращает null, когда employee не установлен |
| 3 | Обновляется при изменении данных в store |

**Итого: 3 кейса**

#### `src/__tests__/unit/hooks/useBreakpoint.test.ts` → (`src/hooks/useBreakpoint.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `isMobile` — true при ширине < 900px |
| 2 | `isTablet` — true при ширине 900–1199px |
| 3 | `isDesktop` — true при ширине ≥ 1200px |

**Итого: 3 кейса**

---

### 4.4 Unit тесты — Utils

#### `src/__tests__/unit/utils/formatMoney.test.ts` → (`src/utils/formatMoney.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | Форматирует целое число с разделителями тысяч (`1500000` → `"1 500 000 сом"`) |
| 2 | Форматирует 0 → `"0 сом"` |
| 3 | Возвращает `"—"` или `"0 сом"` для null |
| 4 | Возвращает `"—"` или `"0 сом"` для undefined |
| 5 | Форматирует дробное число (если поддерживается) |
| 6 | Использует суффикс `"сом"` в RU-локали |
| 7 | Использует суффикс `"KGS"` в EN-локали |

**Итого: 7 кейсов**

#### `src/__tests__/unit/utils/formatDate.test.ts` → (`src/utils/formatDate.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `formatDate` — форматирует дату в DD.MM.YYYY (RU) |
| 2 | `formatDate` — форматирует дату в MM/DD/YYYY (EN) |
| 3 | `formatDate` — возвращает `"—"` для null/undefined |
| 4 | `formatDateTime` — форматирует в DD.MM.YYYY HH:mm (RU) |
| 5 | `formatDateTime` — форматирует в MM/DD/YYYY HH:mm (EN) |
| 6 | `formatDateTime` — возвращает `"—"` для null/undefined |

**Итого: 6 кейсов**

#### `src/__tests__/unit/utils/errorHandler.test.ts` → (`src/utils/errorHandler.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `mapServerErrors` — маппит field-ошибки 422 в setError вызовы |
| 2 | `mapServerErrors` — возвращает null, когда ошибки замаплены на поля |
| 3 | `mapServerErrors` — возвращает message, когда нет field-ошибок |
| 4 | `mapServerErrors` — обрабатывает ответ без response (сетевая ошибка) |
| 5 | `mapServerErrors` — обрабатывает ответ без data |

**Итого: 5 кейсов**

#### `src/__tests__/unit/utils/permissions.test.ts` → (`src/utils/permissions.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `hasPermission` — true, когда разрешение есть в localStorage |
| 2 | `hasPermission` — false, когда разрешение отсутствует |
| 3 | `hasAnyRole` — true, если хотя бы одна роль есть |
| 4 | `hasAnyRole` — false, если ни одной роли нет |
| 5 | `isAdmin` — true для роли admin |
| 6 | `isAdmin` — false для не-admin |

**Итого: 6 кейсов**

#### `src/__tests__/unit/utils/logger.test.ts` → (`src/utils/logger.ts`)

| # | Тест-кейс |
|---|-----------|
| 1 | `Logger.getInstance()` — возвращает singleton |
| 2 | `logger.info` — вызывает console.log (или не бросает ошибку) |
| 3 | `logger.warn` — вызывает console.warn |
| 4 | `logger.error` — вызывает console.error и отправляет в Sentry (если настроен) |

**Итого: 4 кейса**

---

### 4.5 Component тесты — Auth

#### `src/__tests__/components/auth/LoginPage.test.tsx` → (`src/pages/auth/LoginPage.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит форму с полями login и password |
| 2 | Рендерит кнопку входа |
| 3 | Кнопка входа заблокирована при пустых полях (если реализовано) |
| 4 | При успешном входе — перенаправляет на / |
| 5 | При неудачном входе — показывает alert с ошибкой (`data-cy="login-error"`) |
| 6 | Поле пароля имеет type="password" |
| 7 | Показывает индикатор загрузки при отправке формы |
| 8 | Логотип ArchiCRM отображается |
| 9 | Поле login доступно по `data-cy="login-username-input"` |
| 10 | Поле password доступно по `data-cy="login-password-input"` |

**Итого: 10 кейсов**

---

### 4.6 Component тесты — Layout

#### `src/__tests__/components/layout/AppLayout.test.tsx` → (`src/components/layout/AppLayout.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит Sidebar на десктопе |
| 2 | Рендерит MobileDrawer вместо Sidebar на мобильном |
| 3 | Рендерит Header |
| 4 | Рендерит Outlet (дочерний контент) |
| 5 | Автоматически сворачивает sidebar на планшете |

**Итого: 5 кейсов**

#### `src/__tests__/components/layout/Header.test.tsx` → (`src/components/layout/Header.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит поле поиска (`data-cy="header-search-input"`) |
| 2 | Рендерит кнопку переключения темы (`data-cy="header-theme-toggle"`) |
| 3 | Рендерит LanguageSwitcher |
| 4 | Рендерит кнопку уведомлений (`data-cy="header-bell-btn"`) |
| 5 | Рендерит аватар пользователя (`data-cy="header-avatar-btn"`) |
| 6 | Показывает hamburger на мобильном (`data-cy="header-hamburger-btn"`) |
| 7 | Клик по theme toggle — вызывает `uiStore.toggleTheme()` |
| 8 | Клик по hamburger — вызывает `uiStore.setMobileMenuOpen(true)` |
| 9 | Клик по avatar — навигирует на /profile |
| 10 | Поле поиска принимает текст |

**Итого: 10 кейсов**

#### `src/__tests__/components/layout/Sidebar.test.tsx` → (`src/components/layout/Sidebar.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит все навигационные группы |
| 2 | Рендерит все навигационные элементы |
| 3 | Подсвечивает активный маршрут |
| 4 | Развёрнутый sidebar имеет ширину 248px |
| 5 | Свёрнутый sidebar имеет ширину 60px |
| 6 | Кнопка toggle (`data-cy="sidebar-toggle-btn"`) вызывает `toggleSidebar()` |
| 7 | В развёрнутом виде — показывает текст пунктов |
| 8 | В свёрнутом виде — показывает только иконки |
| 9 | Рендерит информацию о пользователе в footer |
| 10 | Навигационные ссылки ведут на правильные маршруты |
| 11 | Группа "Настройки" содержит: Роли, Пользователи, Справочники, Шаблоны |
| 12 | Группа "Организация" содержит: Компания, Отделы, Сотрудники |

**Итого: 12 кейсов**

#### `src/__tests__/components/layout/MobileDrawer.test.tsx` → (`src/components/layout/MobileDrawer.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Открывается, когда `uiStore.mobileMenuOpen = true` |
| 2 | Закрывается, когда `uiStore.mobileMenuOpen = false` |
| 3 | Содержит Sidebar внутри |
| 4 | Закрытие drawer вызывает `uiStore.setMobileMenuOpen(false)` |

**Итого: 4 кейса**

---

### 4.7 Component тесты — Common

#### `src/__tests__/components/common/ArchiLogo.test.tsx` → (`src/components/common/ArchiLogo.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит SVG-логотип |
| 2 | Показывает текст "ArchiCRM" при `showText=true` |
| 3 | Скрывает текст при `showText=false` |
| 4 | Применяет кастомный size |

**Итого: 4 кейса**

#### `src/__tests__/components/common/Ava.test.tsx` → (`src/components/common/Ava.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Отображает изображение при наличии avatarUrl |
| 2 | Генерирует инициалы при отсутствии avatarUrl |
| 3 | Инициалы из employee (первые буквы firstName и lastName) |
| 4 | Инициалы из name (строка) |
| 5 | Применяет детерминированный цвет фона |
| 6 | Применяет кастомный size |
| 7 | Рендерит пустой аватар при отсутствии данных |

**Итого: 7 кейсов**

#### `src/__tests__/components/common/ErrorBoundary.test.tsx` → (`src/components/common/ErrorBoundary.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит children при отсутствии ошибки |
| 2 | Отображает сообщение об ошибке при падении дочернего компонента |
| 3 | Показывает кнопку "Обновить страницу" |
| 4 | Клик по кнопке обновления перезагружает страницу |
| 5 | Логирует ошибку в console |

**Итого: 5 кейсов**

#### `src/__tests__/components/common/LanguageSwitcher.test.tsx` → (`src/components/common/LanguageSwitcher.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит кнопку переключения (`data-cy="header-lang-toggle"`) |
| 2 | Показывает текущий язык (RU или EN) |
| 3 | Клик переключает язык с RU на EN |
| 4 | Клик переключает язык с EN на RU |

**Итого: 4 кейса**

#### `src/__tests__/components/common/ColorPicker.test.tsx` → (`src/components/forms/ColorPicker.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит кнопку-swatch (`data-cy="ref-color-picker-btn"`) |
| 2 | Открывает popover с сеткой цветов при клике |
| 3 | Выбор цвета вызывает onChange |
| 4 | Отображает текущий выбранный цвет |
| 5 | Неактивен при `disabled=true` |

**Итого: 5 кейсов**

---

### 4.8 Component тесты — Settings

#### `src/__tests__/components/settings/UserList.test.tsx` → (`src/pages/settings/UserList.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит таблицу пользователей |
| 2 | Показывает статистические карточки (всего, активных, заблокированных) |
| 3 | Поле поиска (`data-cy="users-search-input"`) фильтрует список |
| 4 | Фильтр по роли (`data-cy="users-role-filter"`) фильтрует список |
| 5 | Кнопка "Создать" (`data-cy="users-create-btn"`) открывает UserModal |
| 6 | Кнопка "Редактировать" (`data-cy="users-edit-btn-{id}"`) открывает UserModal с данными |
| 7 | Переключатель активности (`data-cy="users-active-switch-{id}"`) меняет статус |
| 8 | Показывает загрузочный индикатор при загрузке |
| 9 | Обрабатывает ошибку API |

**Итого: 9 кейсов**

#### `src/__tests__/components/settings/UserModal.test.tsx` → (`src/pages/settings/UserModal.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит форму создания пользователя (пустые поля) |
| 2 | Рендерит форму редактирования с предзаполненными данными |
| 3 | Поле login (`data-cy="users-modal-login"`) — обязательное |
| 4 | Поле email (`data-cy="users-modal-email"`) — валидация email-формата |
| 5 | Поле password (`data-cy="users-modal-password"`) — обязательное при создании |
| 6 | Поле password — не обязательное при редактировании |
| 7 | Поле confirm password — совпадает с password |
| 8 | Login валидация: regex `^[a-zA-Z0-9._-]{3,30}$` |
| 9 | Роли: отображаются как chip toggles (`data-cy="users-modal-role-{code}"`) |
| 10 | Роли: минимум одна роль обязательна |
| 11 | Employee Autocomplete — загружает и выбирает сотрудника |
| 12 | Employee Autocomplete — имеет опцию "создать нового" |
| 13 | Кнопка "Сохранить" (`data-cy="users-modal-save-btn"`) отправляет данные |
| 14 | Кнопка "Отмена" (`data-cy="users-modal-cancel-btn"`) закрывает модал |
| 15 | Переключатель активности (`data-cy="users-modal-active"`) |
| 16 | При ошибке сервера — маппит ошибки на поля |
| 17 | Показывает индикатор загрузки при сохранении |
| 18 | Закрытие модала сбрасывает форму |
| 19 | Открытие вложенного EmployeeModal при создании нового сотрудника |

**Итого: 19 кейсов**

#### `src/__tests__/components/settings/RolesMatrix.test.tsx` → (`src/pages/settings/RolesMatrix.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит таблицу с 5 ролями в заголовке |
| 2 | Рендерит группы разрешений (objects, contracts, counterparties, tasks, finance, employees, system) |
| 3 | Чекбоксы отображают текущие разрешения |
| 4 | Клик по чекбоксу (`data-cy="roles-checkbox-{roleId}-{permId}"`) переключает разрешение |
| 5 | Кнопка "Сохранить" (`data-cy="roles-save-btn"`) отправляет изменения |
| 6 | Системные роли: admin всегда отмечен (если применимо) |
| 7 | Показывает success-уведомление при успешном сохранении |
| 8 | Показывает индикатор загрузки |
| 9 | Обрабатывает ошибку API |
| 10 | Fallback на PERMISSION_GROUPS_DEF при ошибке API |
| 11 | Строки разрешений локализованы |
| 12 | Имена ролей локализованы |

**Итого: 12 кейсов**

#### `src/__tests__/components/settings/ReferenceList.test.tsx` → (`src/pages/settings/ReferenceList.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит левую панель с группами справочников |
| 2 | Рендерит правую панель с таблицей выбранного справочника |
| 3 | Поиск (`data-cy="refs-search-input"`) фильтрует список таблиц |
| 4 | Клик по таблице — загружает её записи |
| 5 | Кнопка "Добавить" (`data-cy="refs-add-btn"`) добавляет пустую строку |
| 6 | Inline-редактирование имени (`data-cy="refs-name-{id}"`) |
| 7 | Inline-редактирование кода (`data-cy="refs-code-{id}"`) |
| 8 | Переключатель активности (`data-cy="refs-active-{id}"`) |
| 9 | Кнопки сортировки вверх/вниз (`data-cy="refs-up-{id}"`, `data-cy="refs-down-{id}"`) |
| 10 | Кнопка удаления (`data-cy="refs-delete-{id}"`) |
| 11 | ColorPicker отображается для таблиц с color (cont_ref_contract_type, cont_ref_contract_status, etc.) |
| 12 | Badge с количеством записей отображается на каждой таблице |
| 13 | Группы сворачиваются/разворачиваются |
| 14 | Данные сохраняются в localStorage в DEV_MODE |

**Итого: 14 кейсов**

---

### 4.9 Component тесты — Organization

#### `src/__tests__/components/organization/CompanyCard.test.tsx` → (`src/pages/organization/CompanyCard.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит данные компании в режиме просмотра |
| 2 | Кнопка "Редактировать" (`data-cy="company-edit-btn"`) переключает в режим редактирования |
| 3 | В режиме редактирования — поля становятся редактируемыми |
| 4 | Поле "Наименование" (`data-cy="company-name-input"`) — обязательное |
| 5 | Поле "ИНН" (`data-cy="company-inn-input"`) |
| 6 | Autocomplete руководителя (`data-cy="company-head-input"`) |
| 7 | Таблица банковских счетов — отображает список |
| 8 | Кнопка "Добавить счёт" (`data-cy="company-add-account-btn"`) |
| 9 | Кнопка "Сохранить" (`data-cy="company-save-btn"`) отправляет данные |
| 10 | Кнопка "Отмена" (`data-cy="company-cancel-btn"`) отменяет редактирование |
| 11 | Показывает success alert (`data-cy="company-success-alert"`) |
| 12 | Обрабатывает ошибку API |

**Итого: 12 кейсов**

#### `src/__tests__/components/organization/DepartmentTree.test.tsx` → (`src/pages/organization/DepartmentTree.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит дерево отделов |
| 2 | Каждый узел содержит имя отдела (`data-cy="dept-node-{id}"`) |
| 3 | Кнопка expand/collapse узла (`data-cy="dept-toggle-{id}"`) |
| 4 | Кнопка "Развернуть все" (`data-cy="dept-expand-all"`) |
| 5 | Кнопка "Свернуть все" (`data-cy="dept-collapse-all"`) |
| 6 | Кнопка "Добавить подотдел" (`data-cy="dept-add-child-{id}"`) — открывает диалог |
| 7 | Кнопка "Редактировать" (`data-cy="dept-edit-{id}"`) — открывает диалог с данными |
| 8 | Кнопка "Удалить" (`data-cy="dept-delete-{id}"`) — открывает подтверждение |
| 9 | Диалог (`data-cy="dept-dialog"`) содержит поле имени |
| 10 | Поле имени (`data-cy="dept-dialog-name-input"`) — обязательное |
| 11 | Кнопка "Сохранить" диалога (`data-cy="dept-dialog-save"`) |
| 12 | Кнопка "Отмена" диалога (`data-cy="dept-dialog-cancel"`) |
| 13 | Рекурсивный рендеринг вложенных отделов |
| 14 | Показывает руководителя отдела (если указан) |

**Итого: 14 кейсов**

#### `src/__tests__/components/organization/EmployeeList.test.tsx` → (`src/pages/organization/EmployeeList.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит таблицу сотрудников |
| 2 | Поле поиска — debounced (300ms) |
| 3 | Фильтр по отделу |
| 4 | Переключатель "Только активные" |
| 5 | Показывает статистические карточки |
| 6 | Клик "Создать" — открывает EmployeeModal |
| 7 | Клик "Редактировать" — открывает EmployeeModal с данными |
| 8 | Форматирование даты найма через `formatDate` |
| 9 | Показывает загрузочный индикатор |
| 10 | Обрабатывает пустой результат |

**Итого: 10 кейсов**

#### `src/__tests__/components/organization/EmployeeModal.test.tsx` → (`src/pages/organization/EmployeeModal.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит форму создания (пустые поля) |
| 2 | Рендерит форму редактирования с данными |
| 3 | Две вкладки: "Данные" и "Специализации" |
| 4 | Фамилия — обязательное поле |
| 5 | Имя — обязательное поле |
| 6 | Email — валидация email-формата |
| 7 | Должность (Autocomplete) — обязательное поле |
| 8 | Должность — поддерживает "создать новую" |
| 9 | Отдел (Autocomplete) — опциональное |
| 10 | Отдел — поддерживает "создать новый" |
| 11 | Вкладка "Специализации" — добавление/удаление |
| 12 | Кнопка "Сохранить" — отправляет данные |
| 13 | Кнопка "Отмена" — закрывает модал |

**Итого: 13 кейсов**

---

### 4.10 Component тесты — Templates

#### `src/__tests__/components/templates/TemplateList.test.tsx` → (`src/pages/templates/TemplateList.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит таблицу шаблонов |
| 2 | Кнопка "Создать" (`data-cy="template-list-create-btn"`) — навигирует на /settings/templates/new |
| 3 | Ссылка на имя шаблона — навигирует на /settings/templates/:id |
| 4 | Переключатель активности (`data-cy="template-list-active-switch"`) |
| 5 | Кнопка удаления (`data-cy="template-list-delete-btn"`) |
| 6 | Показывает загрузочный индикатор |
| 7 | Fallback на MOCK_TEMPLATES_LIST при ошибке API |
| 8 | Отображает тип договора |
| 9 | Отображает количество групп, этапов, документов |

**Итого: 9 кейсов**

#### `src/__tests__/components/templates/TemplateEdit.test.tsx` → (`src/pages/templates/TemplateEdit.tsx`)

| # | Тест-кейс |
|---|-----------|
| 1 | Рендерит форму для нового шаблона |
| 2 | Рендерит форму для редактирования с предзаполненными данными |
| 3 | Поле имени (`data-cy="template-edit-name"`) — обязательное |
| 4 | Поле кода (`data-cy="template-edit-code"`) — обязательное |
| 5 | Две вкладки: "Этапы" (`data-cy="template-tab-stages"`) и "График платежей" (`data-cy="template-tab-payments"`) |
| 6 | Кнопка "Назад" (`data-cy="template-edit-back-btn"`) — навигирует на список |
| 7 | Кнопка "Сохранить" (`data-cy="template-edit-save-btn"`) — отправляет данные |
| 8 | Кнопка "Сохранить" заблокирована при отсутствии имени/кода |
| 9 | Кнопка "Добавить группу" (`data-cy="template-add-group"`) |
| 10 | Группа этапов — аккордеон с именем группы |
| 11 | Кнопка "Добавить этап" (`data-cy="template-add-item"`) в группе |
| 12 | Кнопка "Удалить этап" (`data-cy="template-remove-item"`) |
| 13 | Этап — поля: имя, код, длительность, смещение, ссылка смещения, специализация |
| 14 | Обязательные документы — вложенная таблица в этапе |
| 15 | Вкладка "График платежей" — добавление строки (`data-cy="template-add-payment"`) |
| 16 | Загрузка 6 справочных dropdown'ов |
| 17 | Обрабатывает ошибку сохранения |

**Итого: 17 кейсов**

---

### 4.11 E2E тесты — Cypress

#### `cypress/e2e/auth/login.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Успешный вход admin/admin123 |
| 2 | Неуспешный вход — неправильный пароль |
| 3 | Неуспешный вход — несуществующий логин |
| 4 | Редирект на /login для неавторизованных |
| 5 | Logout — перенаправляет на /login |
| 6 | Сессия сохраняется при перезагрузке страницы |
| 7 | Поле пароля маскирует ввод |
| 8 | Форма отправляется по Enter |

**Итого: 8 кейсов**

#### `cypress/e2e/layout/navigation.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Sidebar — все пункты меню кликабельны |
| 2 | Sidebar — toggle collapse/expand |
| 3 | Тема — переключение dark/light сохраняется |
| 4 | Язык — переключение RU/EN меняет интерфейс |
| 5 | Мобильная навигация — hamburger открывает drawer |
| 6 | Breadcrumbs / заголовки страниц соответствуют маршруту |

**Итого: 6 кейсов**

#### `cypress/e2e/settings/users.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Список пользователей загружается |
| 2 | Поиск по логину |
| 3 | Фильтр по роли |
| 4 | Создание нового пользователя |
| 5 | Редактирование существующего пользователя |
| 6 | Деактивация пользователя |

**Итого: 6 кейсов**

#### `cypress/e2e/settings/roles.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Матрица ролей загружается |
| 2 | Чекбоксы отображают текущие разрешения |
| 3 | Изменение разрешения и сохранение |
| 4 | Отмена изменений |

**Итого: 4 кейса**

#### `cypress/e2e/settings/references.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Список справочников загружается |
| 2 | Выбор таблицы — показывает записи |
| 3 | Добавление новой записи |
| 4 | Inline-редактирование записи |
| 5 | Удаление записи |
| 6 | Перемещение записи вверх/вниз |
| 7 | Поиск справочной таблицы |

**Итого: 7 кейсов**

#### `cypress/e2e/organization/company.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Карточка компании загружается в режиме просмотра |
| 2 | Переход в режим редактирования |
| 3 | Редактирование и сохранение данных |
| 4 | Добавление/удаление банковского счёта |

**Итого: 4 кейса**

#### `cypress/e2e/organization/departments.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Дерево отделов загружается |
| 2 | Развернуть / свернуть все |
| 3 | Добавление подотдела |
| 4 | Редактирование отдела |
| 5 | Удаление отдела (без дочерних) |

**Итого: 5 кейсов**

#### `cypress/e2e/organization/employees.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Список сотрудников загружается |
| 2 | Поиск по имени |
| 3 | Фильтр по отделу |
| 4 | Создание нового сотрудника |
| 5 | Редактирование сотрудника |
| 6 | Удаление (деактивация) сотрудника |

**Итого: 6 кейсов**

#### `cypress/e2e/templates/templates.cy.ts`

| # | Тест-кейс |
|---|-----------|
| 1 | Список шаблонов загружается |
| 2 | Переход к созданию нового шаблона |
| 3 | Заполнение основных полей и сохранение |
| 4 | Добавление группы этапов |
| 5 | Добавление этапа в группу |
| 6 | Добавление строки графика платежей |
| 7 | Удаление шаблона |

**Итого: 7 кейсов**

---

## 5. Сводная таблица

| Категория | Файлов | Кейсов |
|-----------|--------|--------|
| Unit — Stores | 4 | 34 |
| Unit — Providers | 5 | 40 |
| Unit — Hooks | 4 | 18 |
| Unit — Utils | 5 | 28 |
| Component — Auth | 1 | 10 |
| Component — Layout | 4 | 31 |
| Component — Common | 5 | 25 |
| Component — Settings | 4 | 54 |
| Component — Organization | 4 | 49 |
| Component — Templates | 2 | 26 |
| E2E | 9 | 53 |
| **ИТОГО** | **47** | **368** |

---

## 6. Шаблон-чеклист для будущих фаз

При реализации каждой новой фазы (Phase 04+), создать следующие тесты:

### Unit тесты
- [ ] Новые stores / расширения существующих stores
- [ ] Новые hooks
- [ ] Новые utility-функции
- [ ] Новые/изменённые провайдеры

### Component тесты
- [ ] Каждая новая страница (List, Show, Create, Edit)
- [ ] Каждый новый shared-компонент
- [ ] Каждый новый модальный диалог
- [ ] Проверка всех `data-cy` атрибутов

### E2E тесты
- [ ] Happy-path для основного CRUD-потока модуля
- [ ] Навигация к/от нового модуля
- [ ] Проверка доступа (роли)

### Чеклист перед мержем
- [ ] Все новые тесты зелёные: `npm run test`
- [ ] Покрытие не упало ниже порогов: `npm run test:cov`
- [ ] E2E тесты проходят: `npm run e2e`
- [ ] Нет TODO/FIXME в тестовых файлах
- [ ] Все интерактивные элементы имеют `data-cy` атрибуты
