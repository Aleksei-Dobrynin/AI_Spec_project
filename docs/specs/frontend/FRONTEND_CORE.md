# ArchiCRM — Frontend: Core (стек, структура, паттерны)

> **Version:** 2.0 | **Stack:** Refine 4 + MUI 5 + MobX + TypeScript
> **Выделено из:** FRONTEND_SPEC.md (секции 1–3)

## 1. Technology Stack

### Core

| Layer | Technology | Version | Purpose |
|-------|-----------|---------|---------|
| Framework | **Refine** | ^4.x | CRUD framework, data providers, auth, routing |
| UI Library | **MUI (Material UI)** | ^5.x | Component library, theming, responsive design |
| State Management | **MobX** | ^6.x | Observable stores, domain state |
| Language | **TypeScript** | ^5.x | Strict mode enabled |
| Build | **Vite** | ^5.x | Dev server, HMR, production build |

### Refine Configuration

| Provider | Implementation | Notes |
|----------|---------------|-------|
| Data Provider | `@refinedev/graphql` or custom REST | Connects to C# .NET backend API |
| Auth Provider | Custom (JWT + Refresh Token) | Login, logout, check, getPermissions, getIdentity |
| Router Provider | `@refinedev/react-router-v6` | SPA routing |
| Notification Provider | `@refinedev/mui` | MUI Snackbar integration |
| Access Control | `@refinedev/casbin` or custom | Role-based (admin, manager, architect, office, sales) |

### Additional Libraries

| Library | Purpose |
|---------|---------|
| `@mui/x-data-grid` | Tables with sorting, filtering, pagination |
| `@mui/x-date-pickers` | Date/Time pickers |
| `react-hook-form` + `@hookform/resolvers` | Form management + Zod validation |
| `zod` | Schema validation |
| `react-leaflet` | Map components (Object map, Dashboard map) |
| `@dnd-kit/core` + `@dnd-kit/sortable` | Drag & drop (Kanban, stage ordering) |
| `tiptap` (MIT) | Rich text editor (contract templates, meeting notes) |
| `recharts` | Charts (Dashboard widgets) |
| `dayjs` | Date formatting and manipulation |
| `axios` | HTTP client with interceptors |
| `mobx-react-lite` | MobX React bindings |
| `i18next` + `react-i18next` | Internationalization (RU/EN) |
| `i18next-browser-languagedetector` | Auto-detect browser language |

---

## 2. Project Structure

```
src/
├── App.tsx                      # Refine <Refine> root configuration
├── main.tsx                     # Vite entry point
├── vite-env.d.ts
│
├── config/
│   ├── refine.ts                # Refine providers configuration
│   ├── theme.ts                 # MUI theme (light/dark)
│   ├── routes.ts                # Route definitions
│   └── constants.ts             # App-wide constants
│
├── providers/
│   ├── authProvider.ts          # Refine auth provider (JWT)
│   ├── dataProvider.ts          # Refine data provider (REST/GraphQL)
│   ├── accessControlProvider.ts # Role-based access
│   └── notificationProvider.ts  # MUI Snackbar notifications
│
├── stores/                      # MobX stores
│   ├── RootStore.ts             # Root store (composes all stores)
│   ├── AuthStore.ts             # Current user, token, permissions
│   ├── UIStore.ts               # Sidebar collapsed, theme, mobile state
│   ├── NotificationStore.ts     # Bell panel, notification prefs
│   └── index.ts                 # StoreProvider context
│
├── types/                       # TypeScript interfaces
│   ├── models/                  # Domain models (1:1 with DB tables)
│   │   ├── object.ts            # IObject, IObjectType, IObjectStatus
│   │   ├── contract.ts          # IContract, IContractType, etc.
│   │   ├── counterparty.ts      # IOrganization, IPerson
│   │   ├── employee.ts          # IEmployee, ISpecialization
│   │   ├── execution.ts         # IStageGroup, IStageItem, IDocument
│   │   ├── finance.ts           # IScheduleItem, IInvoice, IPayment
│   │   ├── task.ts              # ITask, ITaskAssignee, IComment
│   │   ├── meeting.ts           # IMeeting
│   │   ├── notification.ts      # INotification, INotifChannel
│   │   ├── template.ts          # IServiceTemplate, IStageTemplate
│   │   └── auth.ts              # IUser, IRole, IPermission
│   ├── api/                     # API request/response types
│   │   ├── requests.ts
│   │   └── responses.ts
│   └── enums.ts                 # Shared enums
│
├── hooks/                       # Custom React hooks
│   ├── useCurrentEmployee.ts    # Current user's employee record
│   ├── usePermissions.ts        # Role-based UI guards
│   ├── useDebounce.ts           # Search debounce
│   └── useBreakpoint.ts         # Mobile/tablet/desktop detection
│
├── components/                  # Shared UI components
│   ├── layout/
│   │   ├── AppLayout.tsx        # Main layout (sidebar + header + content)
│   │   ├── Sidebar.tsx          # Collapsible sidebar with nav
│   │   ├── Header.tsx           # Top bar (search, bell, avatar)
│   │   ├── Breadcrumb.tsx       # Dynamic breadcrumb
│   │   └── MobileDrawer.tsx     # Mobile sidebar overlay
│   ├── common/
│   │   ├── Ava.tsx              # Universal avatar (photo or initials)
│   │   ├── StatusBadge.tsx      # Colored badge component
│   │   ├── MoneyDisplay.tsx     # Formatted money with currency
│   │   ├── ProgressBar.tsx      # Horizontal progress bar
│   │   ├── ProgressRing.tsx     # SVG donut chart
│   │   ├── EmptyState.tsx       # "No data" placeholder
│   │   ├── StatCard.tsx         # KPI stat card
│   │   ├── ConfirmDialog.tsx    # Delete/action confirmation
│   │   └── InlineEdit.tsx       # Inline editable text field
│   ├── forms/
│   │   ├── FormField.tsx        # Wrapper: label + input + error
│   │   ├── FormRow.tsx          # Responsive grid row (fr, fr3)
│   │   ├── SelectRef.tsx        # Reference table dropdown
│   │   ├── AutocompleteEntity.tsx # Autocomplete + [+ Create] button
│   │   ├── ChipSelect.tsx       # Multi-select chips (employees)
│   │   ├── ColorPicker.tsx      # Color picker popup
│   │   └── PhotoUpload.tsx      # Avatar photo upload with preview
│   └── widgets/
│       ├── NotifPanel.tsx       # Bell notification dropdown
│       ├── MapEmbed.tsx         # OSM iframe map component
│       └── Toast.tsx            # Toast notification
│
├── pages/                       # Refine resources (1 folder per module)
│   ├── auth/
│   │   └── LoginPage.tsx        # Login form
│   ├── dashboard/
│   │   ├── DashboardPage.tsx    # Main dashboard with tab sub-dashboards
│   │   ├── OverviewTab.tsx
│   │   ├── TasksTab.tsx
│   │   ├── ObjectsMapTab.tsx
│   │   ├── FinanceTab.tsx
│   │   ├── EmployeesTab.tsx
│   │   └── ContractsTab.tsx
│   ├── objects/
│   │   ├── ObjectList.tsx       # M1.F01 Registry
│   │   ├── ObjectShow.tsx       # M1.F02 Card with tabs
│   │   ├── ObjectCreate.tsx     # M1.F03 Wizard (3 steps)
│   │   └── ObjectMap.tsx        # M1.F04 Map view
│   ├── counterparties/
│   │   ├── CounterpartyList.tsx # M2.F01 Registry (tabs: all/org/person)
│   │   ├── OrgModal.tsx         # M2.F02 Org card modal
│   │   └── PersonModal.tsx      # M2.F03 Person card modal
│   ├── contracts/
│   │   ├── ContractList.tsx     # M3.F01 Registry
│   │   ├── ContractShow.tsx     # M3.F03 Card with tabs
│   │   ├── ContractCreate.tsx   # M3.F02 Wizard (5 steps)
│   │   ├── AmendmentModal.tsx   # M3.F04 Amendment modal
│   │   └── AcceptanceActModal.tsx # M3.F05 Acceptance act
│   ├── templates/
│   │   ├── TemplateList.tsx     # M4.F01 Registry
│   │   └── TemplateEdit.tsx     # M4.F02 Visual editor
│   ├── execution/
│   │   ├── StageList.tsx        # M5.F01 Global stages registry
│   │   ├── StageDrawer.tsx      # M5.F02 Stage item drawer
│   │   ├── StageTree.tsx        # M5.F03 Inline tree component
│   │   ├── DocumentModal.tsx    # M5.F04 Document card
│   │   └── DocumentList.tsx     # M5.F05 Global documents registry
│   ├── finance/
│   │   ├── FinanceList.tsx      # M6.F04 Global registry (3 tabs)
│   │   ├── PaymentSchedule.tsx  # M6.F01 Inline schedule component
│   │   ├── InvoiceModal.tsx     # M6.F02 Create invoice
│   │   └── PaymentModal.tsx     # M6.F03 Register payment
│   ├── tasks/
│   │   ├── TaskList.tsx         # M7.F01 Registry + Kanban toggle
│   │   ├── TaskDrawer.tsx       # M7.F02 Task card drawer
│   │   ├── TaskCreateModal.tsx  # M7.F03 Create task modal
│   │   ├── MeetingList.tsx      # M7.F04 Meetings registry
│   │   └── MeetingShow.tsx      # M7.F05 Meeting card
│   ├── organization/
│   │   ├── CompanyCard.tsx      # M8.F03
│   │   ├── DepartmentTree.tsx   # M8.F04
│   │   ├── EmployeeList.tsx     # M8.F01
│   │   └── EmployeeModal.tsx    # M8.F02
│   ├── notifications/
│   │   └── NotifSettings.tsx    # M9.F02 + M11.F03 (admin channels)
│   ├── settings/
│   │   ├── RolesMatrix.tsx      # M10.F03
│   │   ├── UserList.tsx         # M10.F01
│   │   ├── UserModal.tsx        # M10.F02
│   │   ├── ReferenceList.tsx    # M11.F01
│   │   ├── AuditLog.tsx         # M11.F02
│   │   └── ContractTemplates.tsx # M11.F04
│   └── profile/
│       └── ProfilePage.tsx      # User profile (5 tabs)
│
├── utils/
│   ├── formatMoney.ts           # "1 500 000 сом"
│   ├── formatDate.ts            # "DD.MM.YYYY"
│   ├── errorHandler.ts          # Global error handler
│   ├── logger.ts                # Sentry + console logger
│   └── permissions.ts           # Permission check helpers
│
├── styles/
│   └── theme.ts                 # MUI createTheme (light + dark)
│
└── tests/
    ├── e2e/                     # Cypress E2E tests
    │   ├── auth.cy.ts
    │   ├── objects.cy.ts
    │   ├── contracts.cy.ts
    │   ├── tasks.cy.ts
    │   └── finance.cy.ts
    ├── components/              # Component unit tests (Vitest)
    │   ├── Ava.test.tsx
    │   ├── StatusBadge.test.tsx
    │   └── MoneyDisplay.test.tsx
    └── stores/                  # MobX store tests
        ├── AuthStore.test.ts
        └── UIStore.test.ts
```

---

## 3. Architecture Patterns

### 3.1 MobX Store Architecture

```typescript
// stores/RootStore.ts
class RootStore {
  authStore: AuthStore;
  uiStore: UIStore;
  notificationStore: NotificationStore;

  constructor() {
    this.authStore = new AuthStore(this);
    this.uiStore = new UIStore(this);
    this.notificationStore = new NotificationStore(this);
  }
}

// stores/AuthStore.ts
class AuthStore {
  @observable currentUser: IUser | null = null;
  @observable currentEmployee: IEmployee | null = null;
  @observable permissions: string[] = [];

  @computed get isAdmin() { return this.permissions.includes('admin'); }
  @computed get isManager() { return this.permissions.includes('manager'); }

  @action async login(login: string, password: string): Promise<void> { ... }
  @action logout(): void { ... }
}

// stores/UIStore.ts
class UIStore {
  @observable sidebarCollapsed = false;
  @observable darkMode = true;
  @observable mobileMenuOpen = false;

  @action toggleSidebar() { this.sidebarCollapsed = !this.sidebarCollapsed; }
  @action toggleTheme() { this.darkMode = !this.darkMode; }
}
```

### 3.2 Refine Resource Pattern

Each CRUD entity follows Refine's resource pattern:

```typescript
// App.tsx
<Refine
  resources={[
    {
      name: "objects",
      list: "/objects",
      show: "/objects/:id",
      create: "/objects/new",
      meta: { label: "Объекты", icon: <Building2 /> },
    },
    {
      name: "contracts",
      list: "/contracts",
      show: "/contracts/:id",
      create: "/contracts/new",
      meta: { label: "Контракты", icon: <FileText /> },
    },
    // ... all 12 modules
  ]}
/>
```

### 3.3 Form Pattern (react-hook-form + Zod)

```typescript
// schemas/objectSchema.ts
const objectCreateSchema = z.object({
  name: z.string().min(1, "Обязательное поле").max(255),
  address: z.string().min(1, "Обязательное поле").max(500),
  city: z.string().min(1),
  objectTypeId: z.number().positive(),
  description: z.string().max(2000).optional(),
  latitude: z.number().min(-90).max(90).optional(),
  longitude: z.number().min(-180).max(180).optional(),
});

// pages/objects/ObjectCreate.tsx
const { useForm } = useStepsForm<IObject>({
  refineCoreProps: { resource: "objects", action: "create" },
  stepsProps: { count: 3 },
});
```

### 3.4 Delta Update Pattern (Матрицы и массовые обновления)

При работе с матрицами (роли-права, расписания, bulk-операции) **ОБЯЗАТЕЛЬНО** передавать на сервер только изменённые значения, а не полный массив данных.

**Принцип:** Track changes → Send delta → Apply on server

```typescript
// ❌ НЕПРАВИЛЬНО: отправка всех данных
const handleSave = async () => {
  await axiosInstance.put("/roles/matrix", { assignments: matrix }); // Весь объект
};

// ✅ ПРАВИЛЬНО: отправка только изменений (delta)
const [initialMatrix, setInitialMatrix] = useState<Record<string, boolean>>({});
const [currentMatrix, setCurrentMatrix] = useState<Record<string, boolean>>({});

const handleSave = async () => {
  // Вычисляем diff: только изменённые ключи
  const changes: Array<{ roleId: number; permissionId: number; granted: boolean }> = [];

  for (const key of Object.keys(currentMatrix)) {
    if (currentMatrix[key] !== initialMatrix[key]) {
      const [roleCode, permCode] = key.split(":");
      changes.push({
        roleCode,
        permissionCode: permCode,
        granted: currentMatrix[key],
      });
    }
  }

  if (changes.length === 0) return; // Нет изменений

  await axiosInstance.patch("/roles/permissions", { changes });
  setInitialMatrix({ ...currentMatrix }); // Обновляем baseline
};
```

**Применяется к:**
- M10.F03 RolesMatrix (роли-права)
- M6.F01 PaymentSchedule (bulk редактирование графика)
- M5.F03 StageTree (массовое обновление этапов)
- Любые таблицы с inline-редактированием множества строк

**Backend endpoint pattern:** `PATCH /api/{resource}/bulk` с массивом изменений.

### 3.5 Inline Creation Pattern

For "create-on-the-fly" (e.g., creating a counterparty from contract wizard):

```typescript
// components/forms/AutocompleteEntity.tsx
interface Props<T> {
  resource: string;
  label: string;
  value: number | null;
  onChange: (id: number) => void;
  renderCreateModal: (props: { open: boolean; onClose: () => void; onCreated: (item: T) => void }) => ReactNode;
}
```

---
