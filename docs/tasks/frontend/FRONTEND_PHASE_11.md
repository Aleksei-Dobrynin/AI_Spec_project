# ArchiCRM Frontend — Phase 11: Dashboard

> **Dependencies:** All previous phases ideally complete  
> **Forms:** M12.F01

---

## TASK-F110: Multi-Dashboard Page — 6 Sub-Dashboards

```
FILE: src/pages/dashboard/DashboardPage.tsx + 6 tab components

Tab bar with button-style tabs: Обзор | Задачи | Объекты и карта | Финансы | Сотрудники | Контракты

1. OverviewTab: KPI row (7 cards), upcoming tasks list, overdue stages list
2. TasksTab: KPIs per status, by priority (horizontal bars), by executor (list with counts), overdue tasks list
3. ObjectsMapTab: status KPIs, OSM map with colored markers (marker = status color),
   object cards grid (name, type badge, address, progress bar, customer, responsible)
4. FinanceTab: plan/invoiced/paid/debt KPIs, stacked progress bars per contract,
   recent payments feed
5. EmployeesTab: active/loaded/overloaded KPIs, stacked horizontal bar chart per employee
   (blue=tasks, purple=objects, orange=stages), legend
6. ContractsTab: status KPIs, contract cards with number/status/type/amount,
   dual progress bars (stages completion + payment %)

Each tab fetches its own data: GET /api/dashboard/{tab}

RESPONSIVE: stat cards 2-col on mobile, map full-width, cards stack vertically

VERIFY:
- All 6 tabs render with correct data
- Map shows markers at correct positions
- Financial numbers match actual invoice/payment data
- Employee workload bars proportional
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/dashboardData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_DASHBOARD_WIDGET_LIST` | `IDashboardWidgetListDto[]` | Данные для виджетов дашборда |
| `MOCK_DASHBOARD_WIDGET_DETAIL` | `IDashboardWidgetDetailDto` | Данные для детали виджета |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `DashboardMain.tsx` | `"dashboard/summary"` | `useList` |
| `SubDashboard1.tsx` | `"dashboard/objects"` | `useList` |
| `SubDashboard2.tsx` | `"dashboard/finance"` | `useList` |
| `SubDashboard3.tsx` | `"dashboard/tasks"` | `useList` |
| `SubDashboard4.tsx` | `"dashboard/contracts"` | `useList` |
| `SubDashboard5.tsx` | `"dashboard/employees"` | `useList` |
| `ProfilePage.tsx` | `"profile"` | `useShow`, `useUpdate` |

### Data-CY Attributes

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| DashboardMain | `dash-main-search-input` | Поле поиска |
| DashboardMain | `dash-main-tab-bar` | Панель вкладок |
| SubDashboard1 | `dash-objects-map` | Карта объектов |
| SubDashboard1 | `dash-objects-filter` | Фильтр объектов |
| SubDashboard2 | `dash-finance-kpi-row` | KPI-карточки финансов |
| SubDashboard2 | `dash-finance-payments-feed` | Лента последних оплат |
| SubDashboard3 | `dash-tasks-status-chart` | График задач по статусам |
| SubDashboard3 | `dash-tasks-overdue-list` | Список просроченных задач |
| SubDashboard4 | `dash-contracts-cards` | Карточки контрактов |
| SubDashboard4 | `dash-contracts-progress` | Прогресс-бары контрактов |
| SubDashboard5 | `dash-employees-workload` | Нагрузка сотрудников |
| SubDashboard5 | `dash-employees-chart` | График по сотрудникам |
| ProfilePage | `profile-avatar-upload` | Загрузка аватара |
| ProfilePage | `profile-save-btn` | Кнопка сохранения профиля |
