# ArchiCRM Frontend — Phase 9: Tasks & Meetings

> **Dependencies:** Phase 5 complete  
> **Forms:** M7.F01, M7.F02, M7.F03, M7.F04, M7.F05

---

## TASK-F090: Task Registry (M7.F01) — Table + Kanban

```
FILE: src/pages/tasks/TaskList.tsx

Two views toggled by button group in header: Таблица | Kanban

TABLE VIEW: DataGrid — Задача (link), Объект, Приоритет (badge), Исполнители (Ava stack),
  Дедлайн (red if overdue), Статус (badge), Автор (Ava)
  
KANBAN VIEW: 4 columns (Новая/В работе/На проверке/Выполнена)
  @dnd-kit for drag & drop between columns
  Cards: title, priority left border, object name, deadline, Ava stack, comment count icon
  Drop card to new column → updates task status via API

Stat cards: Всего, Активные, Выполнены, Просрочены
Filters: search, status, priority
[+ Задача] button

API: GET /api/tasks, PUT /api/tasks/{id} (status update on drag)
```

---

## TASK-F091: Task Drawer (M7.F02)

```
FILE: src/pages/tasks/TaskDrawer.tsx

MUI Drawer, two tabs: Данные | Комментарии ({count})

Tab Data: title, description (textarea), priority (Select), status (Select),
  deadline (DateTimePicker), object (Select), contract (Select, filtered by object),
  meeting (Select), assignees (ChipSelect multi-select from employees)

Tab Comments: chronological feed
  Each: Ava + name + relative time + text
  Input field + "Отправить" button (also Enter key)
  New comments added to local state + POST API

API: GET /api/tasks/{id}, PUT /api/tasks/{id}, POST /api/tasks/{id}/comments
```

---

## TASK-F092: Task Create Modal (M7.F03)

```
FILE: src/pages/tasks/TaskCreateModal.tsx

Props: { prefill?: { mtgId?, objId? } } — for inline creation from meetings/objects

Fields: Заголовок*, Описание, Приоритет*, Дедлайн*, Объект, Контракт,
  Совещание, Исполнители (ChipSelect)

Prefill: if opened from meeting → mtgId pre-selected
         if opened from object → objId pre-selected

API: POST /api/tasks
```

---

## TASK-F093: Meetings Registry (M7.F04) + Meeting Card (M7.F05)

```
FILES: src/pages/tasks/MeetingList.tsx, MeetingShow.tsx

Registry: DataGrid — Заголовок, Тип (badge), Дата, Время, Длительность, Zoom link, Задач (count)

Card (Dialog):
  Fields: Заголовок*, Тип*, Дата*, Время*, Длительность, Zoom URL, Примечания
  Section "Задачи из совещания": inline task list + [+ Задача] button
    → opens TaskCreateModal with mtgId prefilled
    → new task immediately appears in the list

API: GET /api/meetings, POST /api/meetings, PUT /api/meetings/{id}
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/financeData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_PAYMENT_SCHEDULE_LIST` | `IPaymentScheduleListDto[]` | Данные для таблицы графика платежей |
| `MOCK_PAYMENT_SCHEDULE_DETAIL` | `IPaymentScheduleDetailDto` | Данные для карточки графика платежей |
| `MOCK_INVOICE_LIST` | `IInvoiceListDto[]` | Данные для таблицы счетов |
| `MOCK_INVOICE_DETAIL` | `IInvoiceDetailDto` | Данные для карточки счёта |
| `MOCK_PAYMENT_LIST` | `IPaymentListDto[]` | Данные для таблицы оплат |
| `MOCK_PAYMENT_DETAIL` | `IPaymentDetailDto` | Данные для карточки оплаты |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `ScheduleList.tsx` | `"payment-schedule"` | `useList`, `useDelete` |
| `InvoiceList.tsx` | `"invoices"` | `useList`, `useDelete` |
| `InvoiceModal.tsx` | `"invoices"` | `useCreate`, `useUpdate` |
| `PaymentList.tsx` | `"payments"` | `useList`, `useDelete` |
| `PaymentModal.tsx` | `"payments"` | `useCreate`, `useUpdate` |

### Data-CY Attributes

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| ScheduleList | `schedule-list-search-input` | Поле поиска |
| ScheduleList | `schedule-list-create-btn` | Кнопка создания |
| InvoiceList | `invoice-list-search-input` | Поле поиска |
| InvoiceList | `invoice-list-create-btn` | Кнопка создания |
| InvoiceModal | `invoice-modal-save-btn` | Кнопка сохранения |
| InvoiceModal | `invoice-modal-cancel-btn` | Кнопка отмены |
| PaymentList | `payment-list-search-input` | Поле поиска |
| PaymentList | `payment-list-create-btn` | Кнопка создания |
| PaymentModal | `payment-modal-save-btn` | Кнопка сохранения |
| PaymentModal | `payment-modal-cancel-btn` | Кнопка отмены |
