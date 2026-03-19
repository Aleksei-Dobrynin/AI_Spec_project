# ArchiCRM Frontend — Phase 5: Objects

> **Dependencies:** Phases 0-4 complete  
> **Forms:** M1.F01, M1.F02, M1.F03, M1.F04

---

## TASK-F050: Object Registry (M1.F01)

```
FILE: src/pages/objects/ObjectList.tsx

DO:
1. Stat cards: Всего, В работе, Завершено, На паузе
2. Filters: search, status multi-select, type multi-select
3. MUI DataGrid columns: Название (link), Адрес, Город, Тип (colored badge),
   Заказчик, Ответственный (Ava + name), Статус (colored badge),
   Прогресс (ProgressBar + percentage), Дата начала
4. [+ Создать объект] button → opens ObjectCreate wizard

API: GET /api/objects?search=&statusId[]=&typeId[]=

VERIFY:
- Filters narrow results correctly
- Progress bars render with correct colors
- Click name → navigates to object card
```

---

## TASK-F051: Object Creation Wizard (M1.F03) — 3 Steps

```
FILE: src/pages/objects/ObjectCreate.tsx

USE: Refine useStepsForm with 3 steps.

Step 1 — Basic Info:
  Название* (placeholder 'напр. ЖК «Ала-Тоо»'), Адрес*, Город* (default "Бишкек"),
  Тип объекта* (Select), Описание (textarea), Широта/Долгота (number inputs)

Step 2 — Customer & Responsible:
  Тип заказчика* (RadioGroup: Физлицо/Юрлицо)
  Заказчик* (Select + [+ Новый] button → opens OrgModal or PersonModal inline)
  Ответственный* (Select from active employees)
  Дата начала* (DatePicker), Плановая дата (DatePicker)
  Статус (Select, default "Новый")

Step 3 — Service Template (optional):
  Card selector grid (2 columns) from active templates
  Each card: name (bold), description, "{N} групп" badge + "{N} подэт." badge
  Plus "Без шаблона (настрою позже)" option
  Selecting template will pre-fill stages when contract is created later

Navigation: step progress bar at top, [Назад]/[Далее]/[Создать объект] buttons

API: POST /api/objects

VERIFY:
- Complete all 3 steps → object created → redirect to object card
- Step 2: click [+ Новый] → opens modal → creates → auto-selects in dropdown
- Step 3 is optional, can skip
```

---

## TASK-F052: Object Card (M1.F02) — Tabs + Map

```
FILE: src/pages/objects/ObjectShow.tsx

DO:
1. [← Назад к списку] button
2. Header card:
   - Name (h1), address, type badge, status badge
   - Info grid: заказчик (link), ответственный, дата начала, плановая дата, coordinates
   - Progress ring: SVG donut chart (percentage inside)
   - Mini-map (180x120): OSM embed iframe with marker at object coordinates
3. Full map section: OSM embed 100% width, 220px height, "Открыть в OSM ↗" link
4. Six tabs: Этапы | Документы | Контракты | Задачи | Финансы | История
   - Initially: tabs show data from related modules (populated after those phases built)
   - Pre-Phase 7: show EmptyState "Будет доступно после подключения модуля"

API: GET /api/objects/{id}

VERIFY:
- Card renders all fields
- SVG progress ring shows correct percentage
- Maps show correct location with marker
- Tabs switch correctly
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/objectData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_OBJECT_LIST` | `IObjectListDto[]` | Данные для таблицы (5-10 записей) |
| `MOCK_OBJECT_DETAIL` | `IObjectDetailDto` | Данные для карточки (1 запись с вложенностями) |
| `MOCK_OBJECT_TYPE_LIST` | `IObjectTypeListDto[]` | Справочник типов объектов |
| `MOCK_OBJECT_STATUS_LIST` | `IObjectStatusListDto[]` | Справочник статусов объектов |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `ObjectList.tsx` | `"objects"` | `useList`, `useDelete` |
| `ObjectCreate.tsx` | `"objects"` | `useCreate` |
| `ObjectShow.tsx` | `"objects"` | `useOne` |

### Data-CY Attributes

Каждый интерактивный элемент должен иметь атрибут `data-cy`:

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| ObjectList | `obj-list-search-input` | Поле поиска |
| ObjectList | `obj-list-create-btn` | Кнопка создания |
| ObjectList | `obj-list-table` | Таблица данных |
| ObjectList | `obj-list-row-{id}` | Строка таблицы |
| ObjectCreate | `obj-create-step-{n}` | Шаг визарда |
| ObjectCreate | `obj-create-next-btn` | Кнопка "Далее" |
| ObjectCreate | `obj-create-back-btn` | Кнопка "Назад" |
| ObjectCreate | `obj-create-submit-btn` | Кнопка "Создать объект" |
| ObjectShow | `obj-card-header` | Заголовок карточки |
| ObjectShow | `obj-card-tab-{name}` | Вкладка карточки |
| ObjectShow | `obj-card-map` | Карта объекта |
