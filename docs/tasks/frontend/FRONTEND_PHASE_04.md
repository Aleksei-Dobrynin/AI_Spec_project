# ArchiCRM Frontend — Phase 04: Counterparties (Контрагенты)

> **Workflow:** v3 (DB → Contracts → Backend → **Frontend** → Verify)
> **Step:** 4 — Frontend подключён к реальному API (моков НЕТ)
> **Stack:** React 18 + Refine 5 + MUI 7 + MobX 6 + TypeScript
> **Prerequisites:** Step 1 (DB seed), Step 2 (Contracts), Step 3 (Backend) завершены
> **Backend:** запущен на localhost:5000
> **Forms:** M2.F01, M2.F02, M2.F03

---

## ⚠️ Обязательное чтение перед началом

- [ ] `docs/tasks/integration/INTEGRATION_PHASE_04.md` — план подключения к API
- [ ] `docs/tasks/backend/BACKEND_PHASE_04_CONTRACTS.md` — JSON shapes, endpoints
- [ ] `docs/specs/ux/UX_M02_COUNTERPARTIES.md` — формы M2.F01–F03
- [ ] `docs/specs/frontend/FRONTEND_CORE.md` — Refine hooks, data provider

**⚠️ Ключевые особенности данных:**
1. `legal_form_id` — FK → `org_ref_legal_form`, **НЕ строка** → загружать через `axiosInstance.get("/refs/org_ref_legal_form")`
2. `currency_id` — FK → `fin_ref_currency`, **НЕ строка** → загружать через `axiosInstance.get("/refs/fin_ref_currency")`
3. `cpty_person` **НЕТ `is_active`** — только soft delete (`is_deleted`)
4. `cpty_person.middle_name` — NOT NULL, отправлять `""` если пусто

**⚠️ БЕЗ МОКОВ.** Все данные загружаются через Refine hooks из реального API.

---

## TASK-F040: Counterparty Registry (M2.F01)

```
CONTEXT: Реестр контрагентов — организации и физлица. Центральная страница модуля M2.

FILE: src/pages/counterparties/CounterpartyList.tsx

API ENDPOINTS (из BACKEND_PHASE_04_CONTRACTS.md):
  - GET /api/counterparties/orgs → PagedResponse<ICptyOrgListDto>
  - GET /api/counterparties/persons → PagedResponse<ICptyPersonListDto>
  - DELETE /api/counterparties/orgs/{id} → 204 (soft delete)
  - DELETE /api/counterparties/persons/{id} → 204 (soft delete)

REFINE HOOKS:
  - useList<ICptyOrgListDto>({ resource: "counterparties/orgs", pagination, sorters, filters })
  - useList<ICptyPersonListDto>({ resource: "counterparties/persons", pagination, sorters, filters })
  - useDelete({ resource: "counterparties/orgs" })
  - useDelete({ resource: "counterparties/persons" })

TYPES (создать в src/types/models/counterparty.ts):
  ICptyOrgListDto:
    { id, name, shortName, legalFormName, inn, directorName, phone, email, isActive, objectCount }
  ICptyPersonListDto:
    { id, lastName, firstName, middleName, inn, phone, email, birthDate, objectCount }

DO:
1. Tabs над таблицей: Все | Организации | Физлица
2. Stat cards: Всего, Организации, Физлица, С объектами (из API total)
3. Search: debounce 300ms, передаётся как filter.search в query params
4. Таблица организаций (DataGrid):
   - Наименование (link → OrgModal), Краткое, ОПФ (legalFormName), ИНН, Директор, Телефон, Email, Объектов (badge)
5. Таблица физлиц (DataGrid):
   - ФИО (link → PersonModal), ИНН, Телефон, Email, Дата рождения (dayjs format DD.MM.YYYY), Объектов (badge)
6. Tab "Все" — обе таблицы с section headers
7. Кнопки [+ Организация] и [+ Физлицо]
8. Loading state: CircularProgress при isLoading
9. Error state: Alert severity="error" при isError
10. Empty state: Typography "Нет данных" при items.length === 0

DATA-CY:
  - data-cy="cpty-list-tab-all"
  - data-cy="cpty-list-tab-orgs"
  - data-cy="cpty-list-tab-persons"
  - data-cy="cpty-list-search-input"
  - data-cy="cpty-list-create-org-btn"
  - data-cy="cpty-list-create-person-btn"
  - data-cy="cpty-list-org-table"
  - data-cy="cpty-list-person-table"
  - data-cy="cpty-list-stat-total"
  - data-cy="cpty-list-stat-orgs"
  - data-cy="cpty-list-stat-persons"
  - data-cy="cpty-list-stat-with-objects"

VERIFY:
- [ ] Данные загружаются из API (не из моков)
- [ ] Поиск фильтрует через API (query param filter.search)
- [ ] Пагинация работает через API
- [ ] Удаление → DELETE → toast success → элемент исчез
- [ ] Loading spinner при загрузке
- [ ] Error alert при недоступном API
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## TASK-F041: Organization Modal (M2.F02)

```
CONTEXT: Модальное окно создания/редактирования организации-контрагента.
  Переиспользуемый компонент — из реестра И из визарда контракта (inline creation).

FILE: src/pages/counterparties/OrgModal.tsx

API ENDPOINTS:
  - GET /api/counterparties/orgs/{id} → ICptyOrgDetailDto (с bankAccounts[])
  - POST /api/counterparties/orgs → 201 ICptyOrgDetailDto
  - PUT /api/counterparties/orgs/{id} → ICptyOrgDetailDto
  - GET /api/refs/org_ref_legal_form → RefItem[] (для Select ОПФ)
  - GET /api/refs/fin_ref_currency → RefItem[] (для Select валюты)

REFINE HOOKS:
  - useOne<ICptyOrgDetailDto>({ resource: "counterparties/orgs", id })
  - useCreate({ resource: "counterparties/orgs" })
  - useUpdate({ resource: "counterparties/orgs" })

REFERENCE DATA (загружать через axiosInstance в useEffect):
  - const [legalForms, setLegalForms] = useState<RefItem[]>([]);
    useEffect(() => { axiosInstance.get("/refs/org_ref_legal_form").then(...) }, []);
  - const [currencies, setCurrencies] = useState<RefItem[]>([]);
    useEffect(() => { axiosInstance.get("/refs/fin_ref_currency").then(...) }, []);

TYPES (в src/types/models/counterparty.ts):
  ICptyOrgDetailDto:
    { id, name, shortName, legalFormId, legalFormName, address, inn, okpo,
      directorName, phone, email, isActive, bankAccounts: ICptyBankAccountDto[] }
  ICptyOrgCreateDto:
    { name, shortName, legalFormId, address, inn, okpo, directorName, phone, email,
      bankAccounts: ICptyBankAccountSaveDto[] }
  ICptyBankAccountDto:
    { id, bankName, bankAccount, bik, currencyId, currencyName, currencyCode, isPrimary, isActive }
  ICptyBankAccountSaveDto:
    { id?, bankName, bankAccount, bik, currencyId, isPrimary, isActive }

DO:
1. MUI Dialog, maxWidth="md"
2. Три таба: Данные | Банк. счета ({count}) | Связи

3. Tab "Данные":
   - Наименование* (TextField, required)
   - Краткое наименование* (TextField, required)
   - ОПФ* (Select из legalForms — id:number, отображаем name)
   - ИНН* (TextField)
   - ОКПО (TextField)
   - ФИО директора* (TextField)
   - Адрес* (TextField, multiline)
   - Телефон* (TextField)
   - Email* (TextField, email validation)

4. Tab "Банк. счета":
   - Карточки банковских счетов
   - Каждая: Банк, БИК, Расчётный счёт, Валюта (Select из currencies — id:number), Основной (Switch), Удалить
   - [+ Добавить счёт]
   - Radio-поведение для "Основной"
   - При сохранении → вложенный массив bankAccounts[] в POST/PUT body

5. Tab "Связи": placeholder "Доступно после Фазы 05-06"
6. Footer: Отмена / Создать|Сохранить
7. REUSABLE props: mode ("standalone"|"inline"), open, orgId?, onClose, onCreated?

DATA-CY:
  - data-cy="cpty-org-modal"
  - data-cy="cpty-org-tab-data"
  - data-cy="cpty-org-tab-bank"
  - data-cy="cpty-org-tab-relations"
  - data-cy="cpty-org-name-input"
  - data-cy="cpty-org-short-name-input"
  - data-cy="cpty-org-legal-form-select"
  - data-cy="cpty-org-inn-input"
  - data-cy="cpty-org-okpo-input"
  - data-cy="cpty-org-director-input"
  - data-cy="cpty-org-address-input"
  - data-cy="cpty-org-phone-input"
  - data-cy="cpty-org-email-input"
  - data-cy="cpty-org-bank-add-btn"
  - data-cy="cpty-org-bank-card-{index}"
  - data-cy="cpty-org-bank-primary-switch-{index}"
  - data-cy="cpty-org-bank-delete-btn-{index}"
  - data-cy="cpty-org-save-btn"
  - data-cy="cpty-org-cancel-btn"

VERIFY:
- [ ] Создание → POST → toast success → появляется в реестре (реальная БД)
- [ ] Редактирование → GET → заполнение полей → PUT → toast success
- [ ] Банк. счета: создание + удаление + "Основной" radio
- [ ] Select ОПФ загружает данные из /api/refs/org_ref_legal_form
- [ ] Select валют загружает из /api/refs/fin_ref_currency
- [ ] Validation errors от API → field-level ошибки
- [ ] npm run build — без ошибок
```

---

## TASK-F042: Person Modal (M2.F03)

```
CONTEXT: Модальное окно создания/редактирования физлица-контрагента.
  Переиспользуемый — из реестра и из визарда контракта.

FILE: src/pages/counterparties/PersonModal.tsx

API ENDPOINTS:
  - GET /api/counterparties/persons/{id} → ICptyPersonDetailDto
  - POST /api/counterparties/persons → 201 ICptyPersonDetailDto
  - PUT /api/counterparties/persons/{id} → ICptyPersonDetailDto

REFINE HOOKS:
  - useOne<ICptyPersonDetailDto>({ resource: "counterparties/persons", id })
  - useCreate({ resource: "counterparties/persons" })
  - useUpdate({ resource: "counterparties/persons" })

TYPES (в src/types/models/counterparty.ts):
  ICptyPersonDetailDto:
    { id, lastName, firstName, middleName, patronymicVariant?, birthDate,
      passportId, passportIssuedBy, passportIssuedDate, inn, phone, email, address }
  ICptyPersonCreateDto:
    { lastName, firstName, middleName, patronymicVariant?, birthDate,
      passportId, passportIssuedBy, passportIssuedDate, inn, phone, email, address }
  ⚠️ middleName: отправлять "" если пусто (NOT NULL в БД)
  ⚠️ Нет isActive! Только is_deleted через DELETE endpoint

DO:
1. MUI Dialog, maxWidth="sm"
2. Три таба: Личные данные | Паспорт | Связи

3. Tab "Личные данные":
   - Фамилия* (TextField, required)
   - Имя* (TextField, required)
   - Отчество (TextField) — отправлять "" если пусто
   - Вариант отчества (TextField) — nullable
   - Дата рождения* (DatePicker)
   - ИНН* (TextField)
   - Телефон* (TextField)
   - Email (TextField, email validation)
   - Адрес (TextField, multiline)

4. Tab "Паспорт":
   - Номер паспорта* (TextField)
   - Дата выдачи* (DatePicker) — формат отправки YYYY-MM-DD
   - Кем выдан* (TextField, multiline)

5. Tab "Связи": placeholder
6. Footer: Отмена / Создать|Сохранить
7. REUSABLE props: mode, open, personId?, onClose, onCreated?

DATA-CY:
  - data-cy="cpty-person-modal"
  - data-cy="cpty-person-tab-personal"
  - data-cy="cpty-person-tab-passport"
  - data-cy="cpty-person-tab-relations"
  - data-cy="cpty-person-last-name-input"
  - data-cy="cpty-person-first-name-input"
  - data-cy="cpty-person-middle-name-input"
  - data-cy="cpty-person-patronymic-input"
  - data-cy="cpty-person-birth-date-picker"
  - data-cy="cpty-person-inn-input"
  - data-cy="cpty-person-phone-input"
  - data-cy="cpty-person-email-input"
  - data-cy="cpty-person-address-input"
  - data-cy="cpty-person-passport-id-input"
  - data-cy="cpty-person-passport-date-picker"
  - data-cy="cpty-person-passport-issued-input"
  - data-cy="cpty-person-save-btn"
  - data-cy="cpty-person-cancel-btn"

VERIFY:
- [ ] Создание → POST → toast success → появляется в реестре
- [ ] Редактирование → GET → заполнение → PUT → toast success
- [ ] Даты: отображение DD.MM.YYYY, отправка YYYY-MM-DD
- [ ] middleName = "" при пустом поле (не null)
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## Сводная таблица файлов Phase 04 (Frontend)

| Файл | Задача | Описание |
|------|--------|----------|
| `src/pages/counterparties/CounterpartyList.tsx` | F040 | Реестр с табами → реальный API |
| `src/pages/counterparties/OrgModal.tsx` | F041 | Модалка организации (reusable) → реальный API |
| `src/pages/counterparties/PersonModal.tsx` | F042 | Модалка физлица (reusable) → реальный API |
| `src/types/models/counterparty.ts` | F040-F042 | TypeScript интерфейсы |
| `src/schemas/counterpartySchema.ts` | F041-F042 | Zod-схемы валидации форм |

**⚠️ Нет mock-файлов.** Все данные из API. Тестовые данные — в БД через seed (Step 1).
