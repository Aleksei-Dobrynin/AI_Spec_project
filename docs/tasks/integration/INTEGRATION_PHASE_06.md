# ArchiCRM Integration — Phase 06: Контракты (M3)

> **Prerequisite:** Backend Phase 06 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 06 реализован (mock data)
> **Forms:** M3.F01-F05 (Реестр, Wizard, Карточка, Доп.соглашение, Акт)

---

## TASK-I060: Integration — ContractList.tsx

```
STEP 1 — Remove mock imports
STEP 2 — Connect: useList<IContractListDto>({ resource: "contracts" })
STEP 3 — Фильтры: status, objectId, counterpartyId, dateRange
STEP 4 — Field mapping: contractNumber, status, amount → formatMoney

VERIFY:
- [ ] Список контрактов загружается
- [ ] Фильтры передаются в API
- [ ] Суммы отформатированы (formatMoney)
```

---

## TASK-I061: Integration — ContractWizard.tsx (5 steps)

```
STEP 1 — Remove mock data для каждого шага wizard

STEP 2 — Connect hooks:
  - Step 1 (Основное): загрузить справочники (типы контрактов, контрагенты, объекты)
  - Step 2 (Шаблон): GET /api/templates для выбора шаблона
  - Step 3 (Этапы): предзаполнение из выбранного шаблона
  - Step 4 (График): предзаполнение из шаблона
  - Step 5 (Подтверждение): POST /api/contracts

STEP 3 — Reference data:
  - Типы: GET /api/refs/cont_ref_contract_type
  - Контрагенты: GET /api/counterparties/orgs?filter.search=
  - Объекты: GET /api/objects?filter.search=
  - Шаблоны: GET /api/templates

VERIFY:
- [ ] Каждый шаг wizard загружает данные из API
- [ ] Шаблон предзаполняет этапы и график
- [ ] POST создаёт контракт
- [ ] Redirect на карточку контракта
```

---

## TASK-I062: Integration — ContractCard.tsx

```
STEP 1 — Remove mock detail
STEP 2 — useOne<IContractDetailDto>({ resource: "contracts", id })
STEP 3 — Вкладки: этапы, документы, график платежей, доп.соглашения, акты

VERIFY:
- [ ] Карточка загружается
- [ ] Вкладки показывают связанные данные
- [ ] Редактирование → PUT → toast
```

---

## TASK-I063: Integration — AmendmentModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "amendments" })
STEP 3 — Привязка к contractId

VERIFY:
- [ ] Создание доп.соглашения → POST → toast → в списке
```

---

## TASK-I064: Integration — AcceptanceActModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "acceptance-acts" })

VERIFY:
- [ ] Создание акта → POST → toast → в списке
```

---

## TASK-I069: Mock Cleanup + Build Verification

```
VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все 5 форм Phase 06 работают с реальным API
```
