# ArchiCRM Frontend — Phase 8: Finance

> **Dependencies:** Phase 6 complete  
> **Forms:** M6.F01, M6.F02, M6.F03, M6.F04

---

## TASK-F080: Global Finance Registry (M6.F04)

```
FILE: src/pages/finance/FinanceList.tsx

KPI cards: План, Выставлено, Оплачено, Дебиторская задолженность
Three tabs: Графики платежей | Инвойсы ({count}) | Оплаты ({count})
[+ Выставить счёт] and [+ Оплата] buttons in header

Tab Schedules: expandable rows — click shows nested invoices → payments
  Columns: Контракт, Объект, #, Тип (badge), План, Выставлено, Оплачено, Долг, Статус
  Expanded: invoice cards with payment sub-cards

Tab Invoices: DataGrid — Номер, Дата, Контракт, Сумма, Срок (red if overdue), Оплачено, Статус, Выставил
Tab Payments: DataGrid — Дата, Инвойс, Сумма, Способ (badge), № п/п, Примечание

API: GET /api/finance/overview (aggregated), GET /api/invoices, GET /api/payments
```

---

## TASK-F081: Invoice Creation Modal (M6.F02)

```
FILE: src/pages/finance/InvoiceModal.tsx

Fields: Номер (auto), Дата (today), Контракт (Select → filters schedule items),
  Строка графика (Select), Сумма (pre-filled from schedule), Срок оплаты, Примечания

API: POST /api/invoices
Error: 422 if over-invoicing (amount > remaining schedule amount)
```

---

## TASK-F082: Payment Registration Modal (M6.F03)

```
FILE: src/pages/finance/PaymentModal.tsx

Fields: Инвойс (Select, only unpaid), Дата, Сумма, Способ (Select), Валюта, № п/п, Примечания

API: POST /api/payments
Error: 422 if over-payment
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/executionData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_STAGE_GROUP_LIST` | `IStageGroupListDto[]` | Данные для таблицы групп этапов (5-10 записей) |
| `MOCK_STAGE_GROUP_DETAIL` | `IStageGroupDetailDto` | Данные для карточки группы (1 запись с вложенностями) |
| `MOCK_STAGE_ITEM_LIST` | `IStageItemListDto[]` | Данные для таблицы подэтапов (5-10 записей) |
| `MOCK_STAGE_ITEM_DETAIL` | `IStageItemDetailDto` | Данные для карточки подэтапа (1 запись с вложенностями) |
| `MOCK_DOCUMENT_LIST` | `IDocumentListDto[]` | Данные для таблицы документов (5-10 записей) |
| `MOCK_DOCUMENT_DETAIL` | `IDocumentDetailDto` | Данные для карточки документа (1 запись с версиями) |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `StageGroupList.tsx` | `"stage-groups"` | `useList`, `useDelete` |
| `StageItemList.tsx` | `"stage-items"` | `useList`, `useDelete` |
| `DocumentList.tsx` | `"documents"` | `useList`, `useDelete` |

### Data-CY Attributes

Каждый интерактивный элемент должен иметь атрибут `data-cy`:

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| StageGroupList | `exec-groups-search-input` | Поле поиска |
| StageGroupList | `exec-groups-create-btn` | Кнопка создания |
| StageGroupList | `exec-groups-table` | Таблица данных |
| StageGroupList | `exec-groups-row-{id}` | Строка таблицы |
| StageItemList | `exec-items-search-input` | Поле поиска |
| StageItemList | `exec-items-create-btn` | Кнопка создания |
| StageItemList | `exec-items-table` | Таблица данных |
| StageItemList | `exec-items-row-{id}` | Строка таблицы |
| DocumentList | `exec-docs-search-input` | Поле поиска |
| DocumentList | `exec-docs-create-btn` | Кнопка создания |
| DocumentList | `exec-docs-table` | Таблица данных |
| DocumentList | `exec-docs-row-{id}` | Строка таблицы |
