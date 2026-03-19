# ArchiCRM Frontend — Phase 6: Contracts (MOST COMPLEX)

> **Dependencies:** Phases 0-5 complete  
> **Forms:** M3.F01, M3.F02, M3.F03, M3.F04, M3.F05  
> **This phase has the most complex wizard in the entire system.**

---

## TASK-F060: Contract Registry (M3.F01)

```
FILE: src/pages/contracts/ContractList.tsx

DO:
1. Stat cards: Всего, Действующие, Общая сумма (formatted money), Оплачено
2. Filters: search by contract number, status multi-select, type multi-select
3. DataGrid: № договора (monospace link), Дата, Тип (badge), Объект (link),
   Заказчик, Ответственный, Сумма + валюта, Статус (badge)
4. [+ Создать контракт] → opens wizard

API: GET /api/contracts?search=&statusId[]=&typeId[]=

VERIFY:
- Money formatted with thousands separator: "1 500 000 KGS"
- Click contract number → card page
```

---

## TASK-F061: Contract Creation Wizard (M3.F02) — 5 Steps — CRITICAL

```
CONTEXT: The core business process. Creates contract + clones template into stages + payments.

FILE: src/pages/contracts/ContractCreate.tsx

Step progress indicator: 5 segments with labels, clickable to jump.

STEP 1 — Basic Info:
  № договора* (auto-generated "ТМА-{YEAR}/{SEQ}", editable)
  Дата* (DatePicker, default today)
  Тип контракта* (Select)
  Шаблон услуги (Select, filtered by contract type) — optional
  Объект* (Select + [+ Новый] button → opens compact InlineObjectForm)

STEP 2 — Customer:
  Тип заказчика (RadioGroup: Физлицо/Юрлицо)
  Заказчик* (Select + [+ Новый] → opens OrgModal or PersonModal based on type)
  Ответственный* (Select from active employees)

STEP 3 — Financial Terms:
  Общая сумма* (number, thousands separator display)
  Валюта (Select: KGS/USD/EUR)
  Процент предоплаты (number 0-100)
  Подсудность (Select from courts)
  Лимит форс-мажора дней (number)

STEP 4 — Stages (auto-cloned from template on entering this step):
  If template selected on Step 1 → system loads and displays cloned structure.
  If no template → empty state "Выберите шаблон на Шаге 1"
  
  For each stage group (accordion with accent border):
    Group name (editable)
    For each item:
      - Checkbox (enabled/disabled), name (editable), days (number), 
        specialization badge (read-only), executor (Select from employees)
  User can: enable/disable items, change names/days, assign executors

STEP 5 — Payment Schedule (auto-cloned from template):
  Table: #, Тип (Select), Режим (Select: %/Фикс.), Значение (number),
    Computed Amount (read-only, auto-calculated from Step 3 amount), Description, Delete
  [+ Строка] button
  Total validation: Итого percentage = 100% → green, ≠100% → red
  Computed total: shown next to percentage

INLINE CREATION (critical feature):
  InlineObjectForm: compact dialog — name, address, city, type, date → creates object →
    auto-selects in Step 1 object dropdown → contract wizard stays open
  OrgModal / PersonModal: full modals → creates → auto-selects in Step 2 →
    wizard stays open at same step

Navigation: [Назад] / [Далее] / [Создать контракт] (on Step 5)

API: POST /api/contracts (sends entire contract with stages[] and payments[])

SIDE EFFECTS (backend handles, but frontend should understand):
- Creates cont_contract
- Clones exec_stage_group + exec_stage_item from template (with user edits)
- Clones exec_document from tmpl_required_doc
- Clones fin_schedule_item from tmpl_payment_schedule
- Creates status history entry (Черновик)

VERIFY:
- Full flow: 5 steps → create → redirect to contract card
- Step 1: [+ Новый] object → creates inline → auto-selected
- Step 2: [+ Новый] org → OrgModal → creates → auto-selected
- Step 4: template stages loaded, items togglable, executors assignable
- Step 5: payments computed from amount, total validated
- Empty template → Step 4 shows hint
```

---

## TASK-F062: Contract Card (M3.F03)

```
FILE: src/pages/contracts/ContractShow.tsx

DO:
1. Header: contract number + status badge + type badge, date, object (link),
   customer, responsible, financial KPIs (plan/paid/debt)
2. Four tabs: Этапы | Финансы | Допсоглашения | История
3. Tab Stages: tree with group progress bars, items with status dots + colors,
   spec badges, executor names, days
4. Tab Finance: payment schedule table with invoiced/paid columns, mini progress bars,
   payment status badges, totals row
5. Tab Amendments: table of cont_amendment records, [+ Создать допник] button
6. Tab History: status changes timeline (placeholder until Phase 12)

API: GET /api/contracts/{id} (deep nested)

VERIFY:
- All tabs render correct data
- Stage tree shows color-coded statuses
- Finance table shows correct computed balances
```

---

## TASK-F063: Amendment Modal (M3.F04)

```
FILE: src/pages/contracts/AmendmentModal.tsx

Fields: Номер допника*, Дата*, Предмет изменений* (textarea),
  Новая сумма (optional), Новая плановая дата, Описание изменений, Файл

API: POST /api/contracts/{id}/amendments
```

---

## TASK-F064: Acceptance Act Modal (M3.F05)

```
FILE: src/pages/contracts/AcceptanceActModal.tsx

Fields: Номер акта*, Дата*, Группа этапов* (Select from contract stages),
  Подписант исполнителя*, Подписант заказчика, Статус
Inline table: Позиции акта — №, Наименование, Количество, Примечания
[+ Добавить позицию] button

API: POST /api/contracts/{id}/acceptance-acts
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/contractData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_CONTRACT_LIST` | `IContractListDto[]` | Данные для таблицы (5-10 записей) |
| `MOCK_CONTRACT_DETAIL` | `IContractDetailDto` | Данные для карточки (1 запись с вложенностями) |
| `MOCK_AMENDMENT_LIST` | `IAmendmentListDto[]` | Данные для списка допсоглашений (3-5 записей) |
| `MOCK_AMENDMENT_DETAIL` | `IAmendmentDetailDto` | Данные для карточки допсоглашения (1 запись) |
| `MOCK_ACCEPTANCE_ACT_LIST` | `IAcceptanceActListDto[]` | Данные для списка актов (3-5 записей) |
| `MOCK_ACCEPTANCE_ACT_DETAIL` | `IAcceptanceActDetailDto` | Данные для карточки акта (1 запись с позициями) |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `ContractList.tsx` | `"contracts"` | `useList`, `useDelete` |
| `ContractCreate.tsx` | `"contracts"` | `useCreate` |
| `ContractShow.tsx` | `"contracts"` | `useOne` |
| `AmendmentModal.tsx` | `"amendments"` | `useOne`, `useCreate`, `useUpdate` |
| `AcceptanceActModal.tsx` | `"acceptance-acts"` | `useOne`, `useCreate`, `useUpdate` |

### Data-CY Attributes

Каждый интерактивный элемент должен иметь атрибут `data-cy`:

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| ContractList | `contract-list-search-input` | Поле поиска |
| ContractList | `contract-list-create-btn` | Кнопка создания |
| ContractList | `contract-list-table` | Таблица данных |
| ContractList | `contract-list-row-{id}` | Строка таблицы |
| ContractWizard | `contract-wizard-step-{n}` | Шаг визарда |
| ContractWizard | `contract-wizard-next-btn` | Кнопка "Далее" |
| ContractWizard | `contract-wizard-back-btn` | Кнопка "Назад" |
| ContractWizard | `contract-wizard-submit-btn` | Кнопка "Создать контракт" |
| ContractShow | `contract-card-header` | Заголовок карточки |
| ContractShow | `contract-card-tab-{name}` | Вкладка карточки |
| AmendmentModal | `amendment-modal` | Модальное окно |
| AmendmentModal | `amendment-modal-save-btn` | Кнопка сохранения |
| AmendmentModal | `amendment-modal-cancel-btn` | Кнопка отмены |
| AcceptanceActModal | `act-modal` | Модальное окно |
| AcceptanceActModal | `act-modal-save-btn` | Кнопка сохранения |
| AcceptanceActModal | `act-modal-cancel-btn` | Кнопка отмены |
