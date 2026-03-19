# ArchiCRM Frontend — Phase 12: Audit Log + Profile + Cross-Cutting

> **Dependencies:** All phases  
> **Forms:** M11.F02 + Profile Page

---

## TASK-F120: Audit Log Page (M11.F02)

```
FILE: src/pages/settings/AuditLog.tsx

Read-only DataGrid: Дата (formatted with seconds), Пользователь (Ava + name),
  Действие (colored badge: Создание/green, Изменение/blue, Удаление/red),
  Таблица (monospace), ID, Старые значения (JSON truncated), Новые значения, IP
Filters: action type Select, table name Select, date range

API: GET /api/audit?action=&table=&from=&to=

Admin only — show 403 page for non-admin users.
```

---

## TASK-F121: User Profile Page — 5 Tabs

```
FILE: src/pages/profile/ProfilePage.tsx

Header card: large Ava (72px) with camera overlay button for photo upload,
  name (h1), position, role badges (colored), mini stats (active/done/overdue tasks)

Photo upload: click camera → file picker → FileReader base64 → POST /api/profile/avatar
Delete photo: X button → DELETE /api/profile/avatar

Tab 1 — Personal Data: FIO (editable), phone, email, position + hire date (read-only)
  [Редактировать] / [Сохранить] / [Отмена] toggle
  API: PUT /api/profile

Tab 2 — Specializations: dynamic card list
  Each: specialization Select, primary checkbox, cert series/number, dates
  [+ Добавить] / delete per card, [Сохранить] button
  API: PUT /api/profile/specializations

Tab 3 — Security: login + email (read-only), roles with descriptions (badges),
  password change form: old + new + confirm, validation (min 8 chars, match)
  API: PUT /api/profile/password

Tab 4 — Notifications:
  Section 1 — "Мои каналы связи": Email/Telegram/SMS rows
    Each: icon, channel name, address input, verified badge or [Подтвердить] button, toggle
  Section 2 — "Мои подписки": toggle matrix (events × channels)
  Section 3 — "Тихие часы": toggle + time range
  API: GET/PUT /api/profile/notifications, GET/PUT /api/profile/channels

Tab 5 — Statistics: KPI cards, tasks by status (bars), my objects (list with progress),
  recent tasks feed (sorted by creation date)
  API: GET /api/profile/stats

VERIFY:
- Upload photo → appears in header, sidebar, task kanban cards globally
- Change password → old login fails, new works
- Update specializations → persisted
- Notification preferences → matrix toggles persist
```

---

## TASK-FX01: Cypress E2E Test Suite

```
Create complete E2E suites:
- auth.cy.ts: login/logout/refresh/role redirect
- objects.cy.ts: create (3-step wizard), view card, map, filters
- contracts.cy.ts: create (5-step wizard with inline creation), view, stages, payments
- tasks.cy.ts: create, kanban drag, comments, meeting creation flow
- finance.cy.ts: create invoice, register payment, dashboard KPIs

All interactive elements MUST have data-cy attributes.

Convention: data-cy="[page]-[element]-[action?]"
```

---

## TASK-FX02: Vitest Unit Tests

```
MobX stores: AuthStore, UIStore — 90% coverage
Utilities: formatMoney, formatDate, permissions — 95% coverage
Zod schemas: all validation schemas — 100% coverage
Components: Ava, StatusBadge, MoneyDisplay, ProgressBar — 80% coverage
```

---

## TASK-FX03: Accessibility + i18n Prep

```
- aria-labels on all interactive elements
- Keyboard: Enter/Escape on modals, Tab through forms
- Color contrast WCAG 2.1 AA
- Text strings in constants (future i18n)
```

---

## Дополнения по PHASE_WORKFLOW.md

### E2E Test Scenarios (Cypress)

Эта фаза посвящена E2E-тестированию и финальной полировке. Вместо моков используются реальные интеграции.

**Сценарии E2E тестов:**

| Файл теста | Модуль | Ключевые сценарии |
|------------|--------|-------------------|
| `auth.cy.ts` | M10: Auth | Login, logout, token refresh, role-based redirect, 401 handling |
| `objects.cy.ts` | M1: Objects | 3-step wizard create, card view, map markers, filters, search |
| `contracts.cy.ts` | M3: Contracts | 5-step wizard with inline creation, view, stages, payments |
| `tasks.cy.ts` | M7: Tasks | Create task, kanban drag-drop, comments, meeting creation flow |
| `finance.cy.ts` | M6: Finance | Create invoice, register payment, dashboard KPIs |
| `notifications.cy.ts` | M9: Notifications | Bell panel, mark read, admin settings, channel toggles |
| `dashboard.cy.ts` | M12: Dashboard | All 6 sub-dashboards render, tab switching, KPI values |
| `profile.cy.ts` | Profile | Avatar upload/delete, edit personal data, change password, specializations |
| `audit.cy.ts` | M11: Settings | Audit log filters, date range, admin-only access (403 for non-admin) |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `AuditLog.tsx` | `"audit"` | `useList` |
| `ProfilePage.tsx` | `"profile"` | `useShow`, `useUpdate` |

### Data-CY Attributes (сводка по всем фазам)

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| Login | `login-email-input` | Поле email |
| Login | `login-password-input` | Поле пароля |
| Login | `login-submit-btn` | Кнопка входа |
| ObjectList | `object-list-search-input` | Поле поиска объектов |
| ObjectList | `object-list-create-btn` | Кнопка создания объекта |
| ContractList | `contract-list-search-input` | Поле поиска контрактов |
| ContractList | `contract-list-create-btn` | Кнопка создания контракта |
| TaskList | `task-list-search-input` | Поле поиска задач |
| TaskList | `task-list-create-btn` | Кнопка создания задачи |
| TaskList | `task-list-kanban-toggle` | Переключатель вида (таблица/канбан) |
| ScheduleList | `schedule-list-search-input` | Поле поиска графика |
| InvoiceList | `invoice-list-search-input` | Поле поиска счетов |
| PaymentList | `payment-list-search-input` | Поле поиска оплат |
| NotifPanel | `notif-panel-bell-btn` | Кнопка колокольчика |
| NotifPanel | `notif-panel-read-all-btn` | Кнопка "Прочитать все" |
| ChannelList | `notif-channels-search-input` | Поле поиска каналов |
| DashboardMain | `dash-main-tab-bar` | Панель вкладок дашборда |
| ProfilePage | `profile-avatar-upload` | Загрузка аватара |
| ProfilePage | `profile-save-btn` | Кнопка сохранения профиля |
| ProfilePage | `profile-password-change-btn` | Кнопка смены пароля |
| AuditLog | `audit-log-search-input` | Поле поиска в аудите |
| AuditLog | `audit-log-action-filter` | Фильтр по действию |
| AuditLog | `audit-log-date-range` | Фильтр по диапазону дат |
