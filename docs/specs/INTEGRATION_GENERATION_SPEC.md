# Спецификация генерации интеграции (Step 2)

> **Workflow v3:** генерируется на Step 2 (ДО написания кода), НЕ после.
> **Назначение:** Инструкция для агента по генерации `INTEGRATION_PHASE_XX.md`
> **Когда:** Step 2 — одновременно с CONTRACTS. До реализации backend и frontend.
> **Выход:** `docs/tasks/integration/INTEGRATION_PHASE_XX.md`

---

## Контекст: зачем нужен этот файл

В workflow v3 **моков нет**. Frontend сразу подключается к реальному API.
`INTEGRATION_PHASE_XX.md` — это **проектный документ**, который описывает:
- Какой компонент к какому endpoint подключается
- Какие Refine hooks использовать
- Как маппить поля API → UI
- Как загружать справочники
- Как обрабатывать loading/error/empty states

Агент на Step 4 (Frontend) читает этот файл как инструкцию по подключению.

---

## Входные данные для генерации

| Что читать | Зачем |
|-----------|-------|
| **BACKEND_PHASE_XX_CONTRACTS.md** | Endpoints, JSON shapes, SQL |
| **FRONTEND_PHASE_XX.md** | Какие компоненты нужны, какие поля отображают |
| **ux/UX_M{NN}_*.md** | Полные описания форм с полями и валидацией |
| **DB_SCHEMA_REFERENCE.md** | FK-связи, типы данных |
| **frontend/FRONTEND_CORE.md** | Refine hooks, data provider паттерны |

---

## Алгоритм генерации

### Шаг 1: Маппинг компонентов → endpoints

Для каждой страницы/компонента из FRONTEND_PHASE_XX.md:
1. Определить какие API endpoints использует (из CONTRACTS)
2. Определить какие Refine hooks нужны (useList, useOne, useCreate, useUpdate, useDelete)
3. Определить resource name для Refine

### Шаг 2: Маппинг полей API → UI

Для каждого компонента:
1. Сравнить JSON response shape (из CONTRACTS) с полями UI (из UX spec)
2. Определить трансформации (даты, вложенные объекты, computed fields)
3. Определить reference data (FK → какой справочник загружать)

### Шаг 3: Определение загрузки справочников

Для каждого Select/Autocomplete с FK:
1. Определить endpoint: `/api/refs/{tableName}`
2. Определить что сохраняем (id: number) и что отображаем (name: string)

### Шаг 4: Описание states

Для каждого компонента:
- Loading: `{isLoading && <CircularProgress />}`
- Error: `{isError && <Alert severity="error">Ошибка загрузки</Alert>}`
- Empty: `{items.length === 0 && !isLoading && <Typography>Нет данных</Typography>}`

---

## Шаблон файла INTEGRATION_PHASE_XX.md

```markdown
# ArchiCRM Integration — Phase XX: [Module Name]

> **Сгенерировано:** [дата] на основе CONTRACTS + UX + DB specs
> **Назначение:** План подключения Frontend → API (читается на Step 4)
> **Prerequisite:** Backend Phase XX реализован и запущен на localhost:5000
> **Reference:** BACKEND_PHASE_XX_CONTRACTS.md

---

## Маппинг компонентов → API

| Frontend Component | API Endpoint | Refine Hook | Resource | Key Fields |
|---|---|---|---|---|
| `{PageName}.tsx` | `GET /api/{resource}` | `useList<I{Entity}ListDto>` | `"{resource}"` | field1, field2 |
| `{PageName}.tsx` | `GET /api/{resource}/{id}` | `useOne<I{Entity}DetailDto>` | `"{resource}"` | field1, field2 |
| `{ModalName}.tsx` | `POST /api/{resource}` | `useCreate` | `"{resource}"` | field1, field2 |
| `{ModalName}.tsx` | `PUT /api/{resource}/{id}` | `useUpdate` | `"{resource}"` | field1, field2 |
| `{PageName}.tsx` | `DELETE /api/{resource}/{id}` | `useDelete` | `"{resource}"` | — |

---

## TASK-I{XX}0: Integration — {PageName}

PREREQUISITE: Backend running at localhost:5000

STEP 1 — Connect Refine hooks:
  const { data: result, isLoading, isError } = useList<I{Entity}ListDto>({
    resource: "{resource}",
    pagination: { current: page, pageSize },
    sorters: [...],
    filters: [...],
  });
  const items = result?.data ?? [];
  const total = result?.total ?? 0;

STEP 2 — Loading/Error/Empty states:
  - {isLoading && <CircularProgress />}
  - {isError && <Alert severity="error">Ошибка загрузки</Alert>}
  - {items.length === 0 && !isLoading && <Typography>Нет данных</Typography>}

STEP 3 — Field mapping:
  | API field | UI display | Transform |
  |-----------|-----------|-----------|
  | name | Наименование | — |
  | createdAt | Дата | dayjs(v).format("DD.MM.YYYY") |

STEP 4 — Reference data loading:
  [Для каждого Select с FK → axiosInstance.get("/refs/{table}")]

STEP 5 — CRUD operations:
  - Create: useCreate → POST → toast success → invalidate list
  - Update: useUpdate → PUT → toast success → invalidate list
  - Delete: useDelete → DELETE → toast success → invalidate list

VERIFY:
- [ ] Страница загружает данные из API
- [ ] Фильтрация/поиск через query params
- [ ] CRUD работает через UI с реальной БД
- [ ] Спиннер при загрузке
- [ ] Ошибка при недоступном API

---

## TASK-I{XX}9: Build Verification

VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] npm run lint — нет unused imports
- [ ] Все страницы Phase XX работают с реальным API
```

---

## Особые случаи

### 1. Справочники (Select с FK)

```typescript
const [legalForms, setLegalForms] = useState<RefItem[]>([]);
useEffect(() => {
  axiosInstance.get("/refs/org_ref_legal_form").then(res => setLegalForms(res.data));
}, []);
// В Select: value={legalFormId} — число, отображаем name
```

### 2. Вложенные объекты (банк. счета)

Описать: какие поля отправляются как массив в POST/PUT body.
- `id: null` → INSERT new
- `id: number` → UPDATE existing
- Отсутствующие → DELETE (или is_active=false)

### 3. Даты

PostgreSQL DATE → API string "YYYY-MM-DD":
```typescript
// Отображение: dayjs(value).format("DD.MM.YYYY")
// Отправка: dayjs(datePickerValue).format("YYYY-MM-DD")
```

---

## Чеклист качества

- [ ] Каждый компонент из FRONTEND_PHASE_XX.md имеет маппинг
- [ ] Все endpoints из CONTRACTS покрыты
- [ ] FK Select-ы имеют инструкцию загрузки из /api/refs/{table}
- [ ] Field mapping корректен (API field → UI field → transform)
- [ ] Loading/Error/Empty states описаны
- [ ] Даты: формат отображения и отправки указаны
