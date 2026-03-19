# ArchiCRM Frontend — Phase 00: Project Bootstrap + Auth + System Core

> **Версия:** Stable Beta (DB-first aligned)
> **Stack:** React 18 + Refine 5 + MUI 7 + MobX 6 + TypeScript
> **Reference:** FRONTEND_SPEC.md sections 1–3, 8–10; UX_FORMS_SPECIFICATION_v2.md M10
> **DB Reference:** docs/specs/DB_SCHEMA_REFERENCE.md — читать для понимания реальной структуры данных
> **Forms:** M10.F03 (Roles Matrix), M10.F01 (Users List), M10.F02 (User Modal)

---

## ⚠️ DB-First: что должен знать фронтенд о структуре данных

Фронтенд-типы (TypeScript интерфейсы) должны соответствовать **реальной БД**, а не выдуманным полям.

### Ключевые особенности реальной БД (Phase 00):

| Аспект | Реальная БД | Что это значит для фронтенда |
|--------|-------------|------------------------------|
| **Связь User↔Employee** | `org_employee.user_account_id → auth_user_account.id` | В API: `/api/users` JOIN с `org_employee`. Нет `user.employeeId` в БД! Получаем через JOIN |
| **tenant_id** | Есть на ВСЕХ таблицах | Не передаётся с фронта — извлекается из JWT на бэкенде |
| **auth_role** | `id, tenant_id, name, code, description, is_system, is_active` | **Нет `color`!** Цвет ролей — только на фронтенде (hardcoded маппинг по `code`) |
| **auth_permission** | `id, name, code, resource, action, description` | `code` формат: `objects.read`, `users.create` и т.д. |
| **auth_user_role** | `id, tenant_id, user_account_id, role_id, assigned_at, assigned_by` | Поле `user_account_id` (НЕ `user_id`!) |
| **org_employee** | `id, tenant_id, company_id, department_id, position_id, user_account_id, last_name, first_name, middle_name, phone, email, hire_date, dismiss_date, is_active, idphoto` | Нет `avatar_url`! Аватар через `idphoto → fs_file.id` |
| **org_ref_employee_position** | `id, tenant_id, name, code, is_active` | Таблица `org_ref_employee_position` (НЕ `org_ref_position`!) |
| **org_company** | `id, tenant_id, name, short_name, legal_form_id, address, inn, okpo, phone, email, logo_path, is_active` | `legal_form_id` — FK на `org_ref_legal_form` (НЕ строка!) |

### Маппинг цветов ролей (фронтенд-only, в БД нет поля color):

```typescript
// src/constants/roleColors.ts
export const ROLE_COLORS: Record<string, string> = {
  admin:     "#ef4444",
  manager:   "#f59e0b",
  architect: "#4f8cff",
  office:    "#22c55e",
  sales:     "#7c5cfc",
};
```

---

## TASK-F000: Project Scaffolding

```
CONTEXT: Инициализация проекта React + Refine + MUI + MobX + TypeScript.
  Базовый каркас без бизнес-логики.

READ FIRST: FRONTEND_SPEC.md sections 1, 2

DO:
1. Инициализировать Vite + React + TypeScript проект
2. Установить зависимости:
   - @refinedev/core, @refinedev/mui, @refinedev/react-router-v6
   - @mui/material, @mui/icons-material, @mui/x-data-grid, @mui/x-date-pickers
   - mobx, mobx-react-lite
   - react-hook-form, @hookform/resolvers, zod
   - axios, dayjs, react-router-dom, i18next, react-i18next
   - @sentry/react, cypress (devDep), vitest (devDep), @testing-library/react (devDep)
3. Создать структуру папок по FRONTEND_SPEC.md section 2
4. Настроить MUI тему (dark + light) по FRONTEND_SPEC.md section 9
5. Создать MobX stores: RootStore, AuthStore, UIStore по section 3.1
6. Создать StoreProvider React context
7. Настроить Sentry в main.tsx
8. Создать .env файл по section 10
9. Настроить Refine <Refine> root component в App.tsx со stub-провайдерами
10. Создать src/constants/roleColors.ts с маппингом код роли → цвет

VERIFY:
- [ ] npm run dev — запускается без ошибок
- [ ] Dark тема рендерится по умолчанию
- [ ] MobX stores доступны через useStore() hook
- [ ] Sentry инициализирован (проверить console)
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## TASK-F001: Login Page

```
CONTEXT: Страница входа с JWT-аутентификацией. Первый экран для неаутентифицированного пользователя.

FILES: src/pages/auth/LoginPage.tsx, src/providers/authProvider.ts, src/providers/axiosInstance.ts

REFINE RESOURCE:
  Resource: нет (auth — не CRUD ресурс)
  Hooks (при интеграции):
    - authProvider.login() → POST /api/auth/login → TokenResponse
    - authProvider.logout() → POST /api/auth/logout → 204
    - authProvider.check() → проверка JWT expiry + GET /api/auth/me
    - authProvider.getIdentity() → данные из AuthStore (полученные при login)

MOCK DATA:
  Мок не требуется — LoginPage сразу работает через authProvider.
  Для тестирования без бэкенда: в authProvider.login() можно временно
  возвращать hardcoded TokenResponse с задержкой.

DO:
1. LoginPage.tsx:
   - Центрированный layout (100vh flex center), max-width 400px
   - SVG логотип ArchiCRM + "ArchiCRM" текст + подзаголовок "Система управления строительными проектами"
   - MUI Card: TextField login (autoFocus), TextField password (type=password)
   - Button "Войти" — full width, loading state (disabled + "Вход..." текст)
   - MUI Alert (severity=error) для ошибок
   - Submit на Enter в обоих полях
   - Блок подсказки с тестовыми аккаунтами: admin/admin123, a.ivanov/pass123, p.petrov/pass123

2. authProvider.ts (Refine AuthProvider):
   - login(): POST /api/auth/login → сохранить tokens в localStorage + AuthStore
     Response содержит: { accessToken, refreshToken, expiresIn, user, employee }
     user: { id, login, email, roles[], employeeId }
     employee: { id, firstName, lastName, middleName, position, avatarUrl }
   - logout(): POST /api/auth/logout, очистить tokens, redirect /login
   - check(): Проверить accessToken exists и не expired (decode JWT exp)
   - getPermissions(): Вернуть roles[] из AuthStore.currentUser
   - getIdentity(): Вернуть { id, name, avatar } из AuthStore.currentEmployee

3. axiosInstance.ts — Axios interceptor:
   - Request: attach Authorization: Bearer {token}
   - Response 401: попытка refresh (POST /api/auth/refresh), retry оригинального запроса
   - Response 401 на refresh: logout, redirect /login

ERROR HANDLING:
- Пустые поля → "Заполните все поля" (client-side)
- Неверные credentials (API 401 INVALID_CREDENTIALS) → "Неверный логин или пароль"
- Network error → "Сервер недоступен. Проверьте подключение."
- Пользователь деактивирован (API 403 USER_DISABLED) → "Учётная запись заблокирована"

DATA-CY:
  - data-cy="login-input"
  - data-cy="password-input"
  - data-cy="login-btn"
  - data-cy="login-error-alert"
  - data-cy="login-loading-spinner"
  - data-cy="login-test-accounts"

CYPRESS: tests/e2e/auth.cy.ts
- it('logs in with valid credentials') → redirect to /
- it('shows error for wrong password')
- it('shows error for empty fields')
- it('persists auth after page refresh')

VERIFY:
- [ ] Login admin/admin123 → redirect на / (dashboard)
- [ ] Неверный пароль → красный Alert
- [ ] Обновление страницы → остаётся аутентифицированным
- [ ] AuthStore.currentUser заполнен после login
- [ ] npm run build — без ошибок
```

---

## TASK-F002: App Layout (Sidebar + Header + Mobile)

```
CONTEXT: Основной shell приложения — collapsible sidebar, header bar, responsive.

FILES:
  src/components/layout/AppLayout.tsx
  src/components/layout/Sidebar.tsx
  src/components/layout/Header.tsx
  src/components/layout/MobileDrawer.tsx
  src/components/common/Ava.tsx

DO:
1. AppLayout.tsx — Обёртка всех аутентифицированных страниц
   - MUI Box display:flex, height:100vh
   - Слева: Sidebar (или MobileDrawer на маленьких экранах)
   - Справа: flex:1 column (Header + scrollable content через <Outlet/>)

2. Sidebar.tsx — props: { collapsed, onToggle, currentPage, onNavigate, currentEmployee }
   - Секция логотипа: SVG "A" icon + "ArchiCRM" текст (скрыт когда collapsed)
   - Квадратная кнопка toggle (30x30, border, SVG 3-line icon):
     - Развёрнут: 3 линии (средняя короче) → клик сворачивает
     - Свёрнут: 3 равные линии → клик разворачивает
   - Навигация группами с заголовками (скрыты когда collapsed):
     - Главное: Дашборд
     - Основные: Объекты, Контракты, Контрагенты, Этапы, Документы, Задачи, Совещания, Финансы
     - Организация: Компания, Оргструктура, Сотрудники
     - Настройки: Роли и права, Пользователи, Справочники, Шаблоны услуг, Уведомления, Журнал аудита
   - Каждый пункт: lucide icon + label, active = left accent border + background
   - Свёрнут: только icons, MUI Tooltip при наведении
   - Footer: Ava component + короткое имя → клик → /profile
   - Ширина: развёрнут 248px, свёрнут 60px, transition 0.2s

3. Header.tsx — props: { onBellClick, unreadCount, currentEmployee, onProfileClick }
   - Слева: hamburger button (только mobile, display:none на desktop), search input
   - Справа: theme toggle (Sun/Moon), bell button с red badge, Ava → profile

4. MobileDrawer.tsx
   - MUI Drawer anchor="left", variant="temporary"
   - При <900px: sidebar скрыт, hamburger виден в header
   - Клик hamburger → drawer открывается с полным sidebar
   - Клик nav item → drawer закрывается + навигация

5. Ava.tsx (shared component):
   - Props: { employee, size, style? }
   - Если есть аватар → <img> circular, object-fit cover
   - Иначе → MUI Avatar с инициалами, gradient background

CSS/RESPONSIVE:
- lg (1200+): sidebar развёрнут
- md (900-1199): sidebar свёрнут по умолчанию
- sm/xs (<900): sidebar скрыт, hamburger виден
- Состояние sidebar сохраняется в UIStore (MobX) → переживает навигацию

DATA-CY:
  - data-cy="sidebar"
  - data-cy="sidebar-toggle-btn"
  - data-cy="sidebar-nav-{route}" (для каждого пункта меню)
  - data-cy="sidebar-profile-link"
  - data-cy="header-search-input"
  - data-cy="header-theme-toggle"
  - data-cy="header-bell-btn"
  - data-cy="header-avatar"
  - data-cy="mobile-hamburger-btn"

VERIFY:
- [ ] Desktop: sidebar виден, toggle сворачивает до 60px icons-only
- [ ] Resize до <900px: sidebar исчезает, hamburger появляется
- [ ] Клик hamburger → drawer открывается, клик пункт → закрывается + навигация
- [ ] Avatar показывает инициалы ИЛИ фото
- [ ] Theme toggle переключает light/dark глобально
- [ ] npm run build — без ошибок
```

---

## TASK-F003: Roles & Permissions Matrix (M10.F03)

```
CONTEXT: Админ-страница — редактируемая матрица ролей × разрешений.

FILE: src/pages/settings/RolesMatrix.tsx

MOCK DATA:
  File: src/mocks/authData.ts
  Exports:
    - MOCK_ROLES: IRole[]
      Shape: { id: number, name: string, code: string, description: string,
               isSystem: boolean, isActive: boolean, permissions: string[] }
      ВАЖНО: Нет поля `color`! Цвет берётся из ROLE_COLORS[code] (src/constants/roleColors.ts)
    - MOCK_PERMISSIONS: IPermission[]
      Shape: { id: number, name: string, code: string, resource: string, action: string, description: string }
    - MOCK_ROLE_ASSIGNMENTS: Record<number, number[]>
      Shape: { [roleId]: permissionId[] }

  Данные (из реальной БД — migration_0002_seed.sql):
    5 ролей (по code): admin, manager, architect, office, sales
    22+ разрешения (resource.action):
      objects: read/create/update/delete
      contracts: read/create/update/delete
      counterparties: read/create/update/delete
      finance: read/create/update/delete/approve
      tasks: read/create/update/delete/assign
      employees: read/create/update/delete
      users: read/create/update/delete

REFINE RESOURCE:
  Resource: "roles"
  Hooks (при интеграции):
    - GET /api/roles → useList — получить все роли с permissions
    - GET /api/roles/permissions → axios.get — все разрешения системы
    - PUT /api/roles/{id}/permissions → axios.put — обновить permissions роли

DO:
1. Breadcrumb: Настройки → Роли и права
2. Заголовок: "Роли и права"
3. MUI Table:
   - Sticky первая колонка (название разрешения)
   - Sticky header row (названия ролей)
   - Строки разрешений сгруппированы по resource с секционными заголовками (bold, background)
   - Каждая ячейка: MUI Checkbox
   - Цвет заголовка роли из ROLE_COLORS[role.code]
4. Кнопка "Сохранить" в header actions area
5. Toast при успешном сохранении

DATA-CY:
  - data-cy="roles-matrix-table"
  - data-cy="roles-matrix-checkbox-{roleId}-{permissionId}"
  - data-cy="roles-matrix-save-btn"
  - data-cy="roles-matrix-role-header-{code}"

VERIFY:
- [ ] Матрица рендерит все 5×22+ ячейки
- [ ] Check/uncheck сохраняется после save
- [ ] Системная роль admin — нельзя снять системные разрешения (disabled checkboxes)
- [ ] npm run build — без ошибок
```

---

## TASK-F004: Users Registry (M10.F01) + User Card Modal (M10.F02)

```
CONTEXT: Управление пользователями для администраторов.

FILES: src/pages/settings/UserList.tsx, src/pages/settings/UserModal.tsx

MOCK DATA:
  File: src/mocks/authData.ts (дополнение к F003)
  Exports:
    - MOCK_USERS: IUserListItem[]
      Shape: { id: number, login: string, email: string, roles: string[],
               employeeId: number | null, employeeName: string | null,
               isActive: boolean, createdAt: string, updatedAt: string }
      ВАЖНО: Нет `roles[].color`! Цвет по code из ROLE_COLORS[roleCode]
    - MOCK_EMPLOYEES_LOOKUP: { id: number, label: string }[]
      Shape: label = "Фамилия Имя Отчество"
      Берётся из: org_employee (только те, у кого user_account_id IS NULL — не привязаны к юзеру)

  Данные (из реальной БД):
    3 пользователя: admin (roles: [admin]), a.ivanov (roles: [manager]), p.petrov (roles: [architect])
    8 сотрудников в org_employee (5 без user_account — доступны для привязки)

REFINE RESOURCE:
  Resource: "users"
  Hooks (при интеграции):
    - useList<IUserListItem> → GET /api/users?page=&pageSize=&filter.search=&filter.role=
    - useCreate → POST /api/users (UserCreateDto: { login, email, password, roles[], employeeId?, isActive })
    - useUpdate → PUT /api/users/{id} (UserUpdateDto: { login, email, roles[], employeeId?, isActive })
    - useDelete → DELETE /api/users/{id} (soft delete: is_active=false)
    - axios.get → GET /api/users/check-login?login=&excludeUserId= (проверка уникальности)

DO:
M10.F01 Registry (UserList.tsx):
1. MUI DataGrid: login, email, привязанный сотрудник, роли (Chip badges с цветом из ROLE_COLORS), active toggle
2. Поиск по login/email, фильтр по роли
3. Stat cards: всего пользователей, активных, по ролям
4. Кнопка [+ Создать]

M10.F02 Modal (UserModal.tsx):
1. Поля: login (с проверкой уникальности), email, привязка к сотруднику (Autocomplete из employees lookup), active toggle
2. Назначение ролей: chips multi-select из ролей с цветными badges
3. Новый пользователь: поле пароль + подтверждение пароля
4. Редактирование: без полей пароля (отдельный flow смены пароля)
5. При привязке к сотруднику — загрузить список незанятых сотрудников (employeeLookup)

DATA-CY:
  - data-cy="user-list-table"
  - data-cy="user-list-search-input"
  - data-cy="user-list-role-filter"
  - data-cy="user-list-create-btn"
  - data-cy="user-list-stat-total"
  - data-cy="user-list-stat-active"
  - data-cy="user-modal"
  - data-cy="user-modal-login-input"
  - data-cy="user-modal-email-input"
  - data-cy="user-modal-password-input"
  - data-cy="user-modal-confirm-password-input"
  - data-cy="user-modal-employee-select"
  - data-cy="user-modal-role-checkbox-{code}"
  - data-cy="user-modal-active-toggle"
  - data-cy="user-modal-save-btn"
  - data-cy="user-modal-cancel-btn"

VERIFY:
- [ ] Создание пользователя → появляется в списке
- [ ] Назначение ролей → сохраняется корректно
- [ ] Деактивация пользователя → login от имени этого user fails
- [ ] Chip-ы ролей показывают правильные цвета из ROLE_COLORS
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## Сводная таблица файлов Phase 00 (Frontend)

| Файл | Задача | Описание |
|------|--------|----------|
| `src/pages/auth/LoginPage.tsx` | F001 | Страница входа |
| `src/providers/authProvider.ts` | F001 | Refine AuthProvider |
| `src/providers/axiosInstance.ts` | F001 | Axios с JWT interceptor |
| `src/components/layout/AppLayout.tsx` | F002 | Обёртка authenticated pages |
| `src/components/layout/Sidebar.tsx` | F002 | Боковая навигация |
| `src/components/layout/Header.tsx` | F002 | Верхняя панель |
| `src/components/layout/MobileDrawer.tsx` | F002 | Мобильный drawer |
| `src/components/common/Ava.tsx` | F002 | Avatar component |
| `src/pages/settings/RolesMatrix.tsx` | F003 | Матрица ролей/прав |
| `src/pages/settings/UserList.tsx` | F004 | Реестр пользователей |
| `src/pages/settings/UserModal.tsx` | F004 | Модальное окно пользователя |
| `src/mocks/authData.ts` | F003, F004 | Mock данные для Phase 00 |
| `src/constants/roleColors.ts` | F000 | Маппинг code роли → цвет |
| `src/types/models/auth.ts` | F001-F004 | TypeScript интерфейсы (IUser, IRole, IPermission) |
