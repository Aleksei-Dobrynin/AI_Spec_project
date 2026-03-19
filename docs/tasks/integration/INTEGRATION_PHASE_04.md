# ArchiCRM Integration — Phase 04: Контрагенты (M2)

> **Сгенерировано:** 2026-03-19 на основе CONTRACTS + UX_M02 + FRONTEND_PHASE_04 + DB specs
> **Назначение:** План подключения Frontend → API (читается на Step 4 — реализация фронтенда)
> **Prerequisite:** Backend Phase 04 реализован и запущен на `localhost:5000`
> **Reference:** BACKEND_PHASE_04_CONTRACTS.md

---

## Маппинг компонентов → API

| Frontend Component | API Endpoint | Refine Hook | Resource | Key Fields |
|---|---|---|---|---|
| `CounterpartyList.tsx` | `GET /api/counterparties/orgs` | `useList<ICptyOrgListDto>` | `"counterparties/orgs"` | name, shortName, legalFormName, inn, objectCount |
| `CounterpartyList.tsx` | `GET /api/counterparties/persons` | `useList<ICptyPersonListDto>` | `"counterparties/persons"` | lastName, firstName, middleName, birthDate, objectCount |
| `CounterpartyList.tsx` | `DELETE /api/counterparties/orgs/{id}` | `useDelete` | `"counterparties/orgs"` | — |
| `CounterpartyList.tsx` | `DELETE /api/counterparties/persons/{id}` | `useDelete` | `"counterparties/persons"` | — |
| `OrgModal.tsx` | `GET /api/counterparties/orgs/{id}` | `useOne<ICptyOrgDetailDto>` | `"counterparties/orgs"` | все поля + bankAccounts[] |
| `OrgModal.tsx` | `POST /api/counterparties/orgs` | `useCreate` | `"counterparties/orgs"` | + bankAccounts[] |
| `OrgModal.tsx` | `PUT /api/counterparties/orgs/{id}` | `useUpdate` | `"counterparties/orgs"` | + bankAccounts[] |
| `OrgModal.tsx` | `GET /api/refs/org_ref_legal_form` | `axiosInstance` (useEffect) | — | id, name |
| `OrgModal.tsx` | `GET /api/refs/fin_ref_currency` | `axiosInstance` (useEffect) | — | id, name, code |
| `PersonModal.tsx` | `GET /api/counterparties/persons/{id}` | `useOne<ICptyPersonDetailDto>` | `"counterparties/persons"` | все поля |
| `PersonModal.tsx` | `POST /api/counterparties/persons` | `useCreate` | `"counterparties/persons"` | lastName, firstName, middleName, ... |
| `PersonModal.tsx` | `PUT /api/counterparties/persons/{id}` | `useUpdate` | `"counterparties/persons"` | все поля |

---

## TASK-I040: Integration — CounterpartyList.tsx (M2.F01)

```
FILE: src/pages/counterparties/CounterpartyList.tsx
PREREQUISITE: Backend running at localhost:5000

STEP 1 — TypeScript интерфейсы (src/types/models/counterparty.ts):

  export interface ICptyOrgListDto {
    id: number;
    name: string;
    shortName: string;
    legalFormName: string;
    inn: string;
    directorName: string;
    phone: string;
    email: string;
    isActive: boolean;
    objectCount: number;
  }

  export interface ICptyPersonListDto {
    id: number;
    lastName: string;
    firstName: string;
    middleName: string;
    inn: string;
    phone: string;
    email: string;
    birthDate: string;   // "YYYY-MM-DD" из API
    objectCount: number;
  }

STEP 2 — Refine hooks для двух таблиц:

  // Организации
  const { data: orgsResult, isLoading: orgsLoading, isError: orgsError } =
    useList<ICptyOrgListDto>({
      resource: "counterparties/orgs",
      pagination: { current: orgsPage, pageSize: 20 },
      sorters: [{ field: "name", order: "asc" }],
      filters: debouncedSearch
        ? [{ field: "filter.search", operator: "eq", value: debouncedSearch }]
        : [],
    });
  const orgs = orgsResult?.data ?? [];
  const orgsTotal = orgsResult?.total ?? 0;

  // Физлица
  const { data: personsResult, isLoading: personsLoading, isError: personsError } =
    useList<ICptyPersonListDto>({
      resource: "counterparties/persons",
      pagination: { current: personsPage, pageSize: 20 },
      sorters: [{ field: "lastName", order: "asc" }],
      filters: debouncedSearch
        ? [{ field: "filter.search", operator: "eq", value: debouncedSearch }]
        : [],
    });
  const persons = personsResult?.data ?? [];
  const personsTotal = personsResult?.total ?? 0;

STEP 3 — Loading/Error/Empty states:

  Для каждой таблицы:
  - isLoading → <CircularProgress />
  - isError   → <Alert severity="error">Ошибка загрузки данных</Alert>
  - items.length === 0 && !isLoading → <Typography>Нет данных</Typography>

STEP 4 — Field mapping (DataGrid — организации):

  | API field     | UI label       | Transform                           |
  |---------------|----------------|-------------------------------------|
  | name          | Наименование   | Link → открывает OrgModal(orgId)    |
  | shortName     | Краткое        | —                                   |
  | legalFormName | ОПФ            | —                                   |
  | inn           | ИНН            | —                                   |
  | directorName  | Директор       | —                                   |
  | phone         | Телефон        | —                                   |
  | email         | Email          | —                                   |
  | objectCount   | Объектов       | <Chip size="small" label={v} />     |

STEP 5 — Field mapping (DataGrid — физлица):

  | API field               | UI label      | Transform                          |
  |-------------------------|---------------|------------------------------------|
  | lastName+firstName+middleName | ФИО    | Concat → Link → PersonModal        |
  | inn                     | ИНН           | —                                  |
  | phone                   | Телефон       | —                                  |
  | email                   | Email         | —                                  |
  | birthDate               | Дата рождения | dayjs(v).format("DD.MM.YYYY")      |
  | objectCount             | Объектов      | <Chip size="small" label={v} />    |

STEP 6 — Search (поиск с debounce):

  const [search, setSearch] = useState("");
  const debouncedSearch = useDebounce(search, 300);
  // Передавать debouncedSearch в filters обоих useList

STEP 7 — Stat cards:

  Всего:       orgsTotal + personsTotal
  Организации: orgsTotal
  Физлица:     personsTotal
  С объектами: нет отдельного endpoint — вычислить локально:
               orgs.filter(o => o.objectCount > 0).length +
               persons.filter(p => p.objectCount > 0).length

STEP 8 — Delete операции:

  const { mutate: deleteOrg }    = useDelete();
  const { mutate: deletePerson } = useDelete();

  deleteOrg(
    { resource: "counterparties/orgs", id: orgId },
    { onSuccess: () => { toast.success("Организация удалена"); invalidate({resource: "counterparties/orgs"}); } }
  );
  deletePerson(
    { resource: "counterparties/persons", id: personId },
    { onSuccess: () => { toast.success("Физлицо удалено"); invalidate({resource: "counterparties/persons"}); } }
  );

VERIFY:
- [ ] Таб "Организации" → данные из GET /api/counterparties/orgs
- [ ] Таб "Физлица" → данные из GET /api/counterparties/persons
- [ ] Поиск передаётся как filter.search (debounce 300ms)
- [ ] Дата рождения отображается как DD.MM.YYYY
- [ ] objectCount отображается как Chip badge
- [ ] Удаление → 204 → элемент исчезает из таблицы
- [ ] Spinner при isLoading, Alert при isError
- [ ] Stat cards корректны
```

---

## TASK-I041: Integration — OrgModal.tsx (M2.F02)

```
FILE: src/pages/counterparties/OrgModal.tsx
PREREQUISITE: Backend running, GET /api/refs/* работает

STEP 1 — TypeScript интерфейсы (добавить в src/types/models/counterparty.ts):

  export interface RefItem {
    id: number;
    name: string;
    code: string;
    isActive: boolean;
  }

  export interface ICptyBankAccountDto {
    id: number;
    bankName: string;
    bankAccount: string;
    bik: string;
    currencyId: number;
    currencyName: string;
    currencyCode: string;
    isPrimary: boolean;
    isActive: boolean;
  }

  export interface ICptyBankAccountSaveDto {
    id?: number | null;    // null для новых счётов
    bankName: string;
    bankAccount: string;
    bik: string;
    currencyId: number;    // int FK, НЕ строка!
    isPrimary: boolean;
    isActive: boolean;
  }

  export interface ICptyOrgDetailDto {
    id: number;
    name: string;
    shortName: string;
    legalFormId: number;        // int FK, НЕ строка!
    legalFormName: string;
    address: string;
    inn: string;
    okpo: string;
    directorName: string;
    phone: string;
    email: string;
    isActive: boolean;
    bankAccounts: ICptyBankAccountDto[];
  }

  export interface ICptyOrgCreateDto {
    name: string;
    shortName: string;
    legalFormId: number;
    address: string;
    inn: string;
    okpo: string;
    directorName: string;
    phone: string;
    email: string;
    bankAccounts: ICptyBankAccountSaveDto[];
  }

  export interface ICptyOrgUpdateDto extends ICptyOrgCreateDto {
    isActive: boolean;
  }

STEP 2 — Загрузка справочников:

  const [legalForms, setLegalForms] = useState<RefItem[]>([]);
  const [currencies, setCurrencies] = useState<RefItem[]>([]);

  useEffect(() => {
    axiosInstance.get<RefItem[]>("/refs/org_ref_legal_form")
      .then(res => setLegalForms(res.data.filter(r => r.isActive)));
  }, []);

  useEffect(() => {
    axiosInstance.get<RefItem[]>("/refs/fin_ref_currency")
      .then(res => setCurrencies(res.data.filter(r => r.isActive)));
  }, []);

STEP 3 — Refine hooks:

  const { data: orgData } = useOne<ICptyOrgDetailDto>({
    resource: "counterparties/orgs",
    id: orgId!,
    queryOptions: { enabled: !!orgId },
  });

  const { mutate: createOrg, isLoading: creating } = useCreate<ICptyOrgDetailDto>();
  const { mutate: updateOrg, isLoading: updating } = useUpdate<ICptyOrgDetailDto>();

STEP 4 — Заполнение формы при загрузке (edit mode):

  useEffect(() => {
    if (org) {
      setValue("name",         org.name);
      setValue("shortName",    org.shortName);
      setValue("legalFormId",  org.legalFormId);   // число!
      setValue("address",      org.address);
      setValue("inn",          org.inn);
      setValue("okpo",         org.okpo);
      setValue("directorName", org.directorName);
      setValue("phone",        org.phone);
      setValue("email",        org.email);
      setBankAccounts(org.bankAccounts.map(ba => ({
        id: ba.id,
        bankName:    ba.bankName,
        bankAccount: ba.bankAccount,
        bik:         ba.bik,
        currencyId:  ba.currencyId,   // число!
        isPrimary:   ba.isPrimary,
        isActive:    ba.isActive,
      })));
    }
  }, [org]);

STEP 5 — Select ОПФ (значение — number):

  <Select
    value={watch("legalFormId") ?? ""}
    onChange={e => setValue("legalFormId", Number(e.target.value))}
  >
    {legalForms.map(lf => (
      <MenuItem key={lf.id} value={lf.id}>{lf.name}</MenuItem>
    ))}
  </Select>
  // ⚠️ value = число (lf.id), НЕ строка!

STEP 6 — Select валюты в банк. счёте (значение — number):

  <Select
    value={ba.currencyId ?? ""}
    onChange={e => updateBankAccount(idx, "currencyId", Number(e.target.value))}
  >
    {currencies.map(c => (
      <MenuItem key={c.id} value={c.id}>{c.name} ({c.code})</MenuItem>
    ))}
  </Select>

STEP 7 — Логика банковских счетов:

  Добавление:
    setBankAccounts(prev => [...prev, {
      id: null,
      bankName: "", bankAccount: "", bik: "",
      currencyId: currencies[0]?.id ?? 1,
      isPrimary: prev.length === 0,  // первый = основной
      isActive: true,
    }]);

  Основной (radio-поведение — только один):
    setBankAccounts(prev => prev.map((ba, i) => ({ ...ba, isPrimary: i === clickedIdx })));

  Удаление строки:
    const newList = bankAccounts.filter((_, i) => i !== idx);
    // Если удалён primary → сделать первый оставшийся primary
    if (bankAccounts[idx].isPrimary && newList.length > 0) newList[0].isPrimary = true;
    setBankAccounts(newList);

STEP 8 — Отправка формы:

  const payload = {
    ...formData,
    legalFormId: Number(formData.legalFormId),
    bankAccounts: bankAccounts.map(ba => ({
      id: ba.id ?? null,
      bankName:    ba.bankName,
      bankAccount: ba.bankAccount,
      bik:         ba.bik,
      currencyId:  Number(ba.currencyId),
      isPrimary:   ba.isPrimary,
      isActive:    ba.isActive,
    })),
  };

  if (orgId) {
    updateOrg(
      { resource: "counterparties/orgs", id: orgId, values: payload },
      { onSuccess: () => { toast.success("Организация сохранена"); onClose(); } }
    );
  } else {
    createOrg(
      { resource: "counterparties/orgs", values: payload },
      { onSuccess: (data) => { toast.success("Организация создана"); onCreated?.(data.data); onClose(); } }
    );
  }

STEP 9 — Validation errors от API:

  При 400 VALIDATION_ERROR:
  Object.entries(apiError.errors ?? {}).forEach(([field, msgs]) => {
    setError(field as keyof ICptyOrgCreateDto, { message: (msgs as string[])[0] });
  });

VERIFY:
- [ ] Select ОПФ загружает из /api/refs/org_ref_legal_form (4 варианта)
- [ ] Select валюты загружает из /api/refs/fin_ref_currency (3 варианта)
- [ ] legalFormId и currencyId отправляются как number (int)
- [ ] bankAccounts[] вложен в POST/PUT body
- [ ] id: null для новых счётов, id: number для существующих
- [ ] Radio "Основной" — только один isPrimary = true одновременно
- [ ] Создание → POST → 201 → toast → список обновляется
- [ ] Редактирование → GET → форма заполнена → PUT → 200 → toast
- [ ] Validation errors от API отображаются под полями
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## TASK-I042: Integration — PersonModal.tsx (M2.F03)

```
FILE: src/pages/counterparties/PersonModal.tsx
PREREQUISITE: Backend running at localhost:5000

STEP 1 — TypeScript интерфейсы (добавить в src/types/models/counterparty.ts):

  export interface ICptyPersonDetailDto {
    id: number;
    lastName: string;
    firstName: string;
    middleName: string;          // "" если нет отчества, НЕ null
    patronymicVariant?: string | null;
    birthDate: string;           // "YYYY-MM-DD"
    passportId: string;
    passportIssuedBy: string;
    passportIssuedDate: string;  // "YYYY-MM-DD"
    inn: string;
    phone: string;
    email: string;
    address: string;
    // ⚠️ НЕТ isActive — у cpty_person только is_deleted (через DELETE)
  }

  export interface ICptyPersonCreateDto {
    lastName: string;
    firstName: string;
    middleName: string;          // отправлять "" если пусто (NOT NULL в БД!)
    patronymicVariant?: string | null;
    birthDate: string;           // "YYYY-MM-DD"
    passportId: string;
    passportIssuedBy: string;
    passportIssuedDate: string;  // "YYYY-MM-DD"
    inn: string;
    phone: string;
    email: string;
    address: string;
  }

STEP 2 — Refine hooks:

  const { data: personData } = useOne<ICptyPersonDetailDto>({
    resource: "counterparties/persons",
    id: personId!,
    queryOptions: { enabled: !!personId },
  });
  const person = personData?.data;

  const { mutate: createPerson, isLoading: creating } = useCreate<ICptyPersonDetailDto>();
  const { mutate: updatePerson, isLoading: updating } = useUpdate<ICptyPersonDetailDto>();

STEP 3 — Заполнение формы (edit mode):

  useEffect(() => {
    if (person) {
      setValue("lastName",          person.lastName);
      setValue("firstName",         person.firstName);
      setValue("middleName",        person.middleName);       // "" если нет
      setValue("patronymicVariant", person.patronymicVariant ?? "");
      setValue("birthDate",         person.birthDate);        // "YYYY-MM-DD" → DatePicker
      setValue("passportId",        person.passportId);
      setValue("passportIssuedBy",  person.passportIssuedBy);
      setValue("passportIssuedDate",person.passportIssuedDate);
      setValue("inn",               person.inn);
      setValue("phone",             person.phone);
      setValue("email",             person.email);
      setValue("address",           person.address);
    }
  }, [person]);

STEP 4 — Обработка дат (DatePicker ↔ API):

  Загрузка в DatePicker:
    value={person.birthDate ? dayjs(person.birthDate) : null}

  Отправка в API:
    birthDate:         dayjs(pickerValue).format("YYYY-MM-DD")
    passportIssuedDate: dayjs(pickerValue).format("YYYY-MM-DD")

  Отображение в списке:
    dayjs(row.birthDate).format("DD.MM.YYYY")  // "12.04.1985"

STEP 5 — Field mapping:

  Tab "Личные данные":
  | API field         | UI элемент           | Примечание                     |
  |-------------------|----------------------|--------------------------------|
  | lastName          | TextField "Фамилия"  | required                       |
  | firstName         | TextField "Имя"      | required                       |
  | middleName        | TextField "Отчество" | не required; отправлять ""     |
  | patronymicVariant | TextField            | nullable → null если пусто     |
  | birthDate         | DatePicker           | YYYY-MM-DD ↔ dayjs             |
  | inn               | TextField "ИНН"      | required                       |
  | phone             | TextField "Телефон"  | required                       |
  | email             | TextField "Email"    | optional, email validation     |
  | address           | TextField multiline  | optional                       |

  Tab "Паспорт":
  | API field         | UI элемент               | Примечание            |
  |-------------------|--------------------------|-----------------------|
  | passportId        | TextField "Номер"        | required              |
  | passportIssuedDate| DatePicker "Дата выдачи" | YYYY-MM-DD ↔ dayjs    |
  | passportIssuedBy  | TextField multiline      | required              |

STEP 6 — Отправка формы:

  const payload: ICptyPersonCreateDto = {
    ...formData,
    middleName:         formData.middleName ?? "",       // "" вместо null!
    patronymicVariant:  formData.patronymicVariant || null,
    birthDate:          dayjs(formData.birthDate).format("YYYY-MM-DD"),
    passportIssuedDate: dayjs(formData.passportIssuedDate).format("YYYY-MM-DD"),
  };

  if (personId) {
    updatePerson(
      { resource: "counterparties/persons", id: personId, values: payload },
      { onSuccess: () => { toast.success("Физлицо сохранено"); onClose(); } }
    );
  } else {
    createPerson(
      { resource: "counterparties/persons", values: payload },
      { onSuccess: (data) => { toast.success("Физлицо создано"); onCreated?.(data.data); onClose(); } }
    );
  }

STEP 7 — ВАЖНО: нет isActive у физлиц!

  ⚠️ PersonModal НЕ показывает Switch "Активен/Неактивен"
  ⚠️ "Деактивация" = мягкое удаление через DELETE endpoint
  ⚠️ ICptyPersonDetailDto и ICptyPersonCreateDto не содержат поле isActive

VERIFY:
- [ ] middleName отправляется как "" если поле пусто (не null)
- [ ] Даты отправляются в формате YYYY-MM-DD
- [ ] Даты отображаются в формате DD.MM.YYYY в списке
- [ ] Нет поля isActive в форме и интерфейсе
- [ ] patronymicVariant → null если пусто (не "")
- [ ] Создание → POST 201 → toast → список обновляется
- [ ] Редактирование → GET → форма заполнена → PUT 200 → toast
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
```

---

## TASK-I049: Build Verification

```
VERIFY:
- [ ] npm run build — без ошибок TypeScript компиляции
- [ ] npm run typecheck — без ошибок
- [ ] npm run lint — нет unused imports
- [ ] GET /api/counterparties/orgs → 7 организаций из seed 0005
- [ ] GET /api/counterparties/persons → 7 физлиц из seed 0005
- [ ] Поиск "Алтын" → фильтрует организации через API
- [ ] Поиск "Асанов" → фильтрует физлиц через API
- [ ] POST /api/counterparties/orgs → новая орг в списке
- [ ] PUT /api/counterparties/orgs/{id} → изменения сохранены
- [ ] DELETE /api/counterparties/orgs/{id} → орг исчезает
- [ ] POST /api/counterparties/persons → новое физлицо в списке
- [ ] DELETE /api/counterparties/persons/{id} → физлицо исчезает
- [ ] Select ОПФ: 4 варианта (ОсОО, ИП, ОАО, ЗАО)
- [ ] Select валюта: 3 варианта (KGS, USD, EUR)
- [ ] Банк. счета: добавление + удаление + radio "Основной"
- [ ] Validation errors от API → field-level ошибки под полями
```

---

## Особые случаи

### 1. FK-поля: типы данных — критично!

```typescript
// ❌ НЕПРАВИЛЬНО:
legalFormId: "1"    // строка — бэкенд вернёт 400
currencyId: "KGS"   // строка — бэкенд вернёт 400

// ✅ ПРАВИЛЬНО:
legalFormId: 1      // number (int FK)
currencyId: 1       // number (int FK)

// При получении из Select onChange:
setValue("legalFormId", Number(e.target.value));
```

### 2. Банковские счета (вложенный массив в POST/PUT)

```typescript
// Создание (все счета id: null):
bankAccounts: [
  { id: null, bankName: "Оптима Банк", ..., currencyId: 1, isPrimary: true, isActive: true }
]

// Обновление (mix новых и существующих):
bankAccounts: [
  { id: 1,    bankName: "Оптима Банк", ..., currencyId: 1, isPrimary: true,  isActive: true },
  { id: null, bankName: "РСК Банк",    ..., currencyId: 2, isPrimary: false, isActive: true },
  // Счёта с id: 2 нет в запросе → бэкенд установит ему is_active = false
]
```

### 3. middleName — NOT NULL в БД

```typescript
// ❌ НЕПРАВИЛЬНО:
middleName: null        // INSERT → ошибка NOT NULL constraint
middleName: undefined   // тоже ошибка

// ✅ ПРАВИЛЬНО:
middleName: formData.middleName ?? ""
```

### 4. Даты: формат отображения vs отправки

```typescript
// API возвращает: "1985-04-12" (ISO 8601, PostgreSQL DATE → JSON string)

// Отображение в DataGrid:
dayjs("1985-04-12").format("DD.MM.YYYY")  // → "12.04.1985"

// Загрузка в DatePicker:
dayjs("1985-04-12")                        // → объект dayjs

// Отправка обратно в API:
dayjs(pickerValue).format("YYYY-MM-DD")   // → "1985-04-12"
```

### 5. objectCount — вычисляемое поле (subquery)

```typescript
// В Phase 04 таблица obj_object пуста → objectCount = 0 для всех
// После Phase 05 (Объекты) начнёт показывать реальные данные

// Отображение:
<Chip
  label={row.objectCount}
  size="small"
  color={row.objectCount > 0 ? "primary" : "default"}
/>
```

### 6. cpty_person — НЕТ isActive

```typescript
// ❌ НЕ добавлять в форму физлица:
interface ICptyPersonDetailDto {
  isActive: boolean;  // ← НЕ СУЩЕСТВУЕТ в БД и API
}

// ✅ Деактивация только через DELETE:
deletePersonMutate({ resource: "counterparties/persons", id });
// → DELETE /api/counterparties/persons/{id} → 204 → is_deleted = true в БД
```
