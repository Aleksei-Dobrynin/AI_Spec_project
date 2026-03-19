# Универсальный шаблон промптов — Phase XX

> Замени `XX` на номер фазы, `{Module}` на имя модуля, `{prefix}` на префикс таблиц.
> Маппинг фаз → модули → таблицы:
>
> | Phase | Модуль | Таблицы (prefix) | Pages папка |
> |-------|--------|-----------------|-------------|
> | 04 | Контрагенты (M2) | cpty_* | counterparties/ |
> | 05 | Объекты (M1) | obj_* | objects/ |
> | 06 | Контракты (M3) | cont_* | contracts/ |
> | 07 | Исполнение (M5) | exec_* | execution/ |
> | 08 | Финансы (M6) | fin_* | finance/ |
> | 09 | Задачи (M7) | task_* | tasks/ |
> | 10 | Уведомления (M9) | ntf_* | notifications/ |
> | 11 | Настройки (M11) | sys_*, *_ref_* | settings/ |
> | 12 | Дашборд (M12) | — (агрегация) | dashboard/ |

---

## Step 1: Frontend

```
Реализуй фронтенд Phase XX — {Module}.

Прочитай:
1. docs/specs/PHASE_WORKFLOW.md
2. docs/specs/UX_FORMS_SPECIFICATION_v2.md — формы M{N}
3. docs/specs/FRONTEND_SPEC.md
4. docs/tasks/frontend/FRONTEND_PHASE_XX.md

Правила:
- Данные из mock-файла src/mocks/{module}Data.ts
- data-cy атрибуты на каждый интерактивный элемент
- npm run build + npm run typecheck — без ошибок
```

---

## Step 2: Ревью (сам)

Открой `npm run dev`, проверь страницы, скажи агенту что поправить.

---

## Step 3: Contracts

```
Сгенерируй API-контракты Phase XX — {Module}.

Прочитай:
1. docs/specs/PHASE_WORKFLOW.md — шаблон CONTRACTS
2. docs/specs/DB_SCHEMA_REFERENCE.md — таблицы {prefix}_*
3. docs/specs/BACKEND_SPEC.md
4. Фронтенд: src/pages/{module}/ и src/mocks/{module}Data.ts

Создай: docs/tasks/backend/BACKEND_PHASE_XX_CONTRACTS.md

Содержит: расхождения БД↔mock, endpoints, JSON shapes, SQL, Frontend Mapping Table.
Если нет таблицы/колонки — НЕ создавай миграцию, напиши в расхождениях.
```

---

## Step 4: Backend

```
Реализуй бэкенд Phase XX — {Module}.

Прочитай:
1. docs/tasks/backend/BACKEND_PHASE_XX_CONTRACTS.md
2. docs/tasks/backend/BACKEND_PHASE_XX.md
3. docs/specs/DB_SCHEMA_REFERENCE.md — таблицы {prefix}_*
4. docs/specs/BACKEND_TESTING_SPEC.md

Слои: Domain → Application → Infrastructure → API → DI → Tests.
Паттерны: смотри Employee* в существующем коде.
НЕ менять БД без моего разрешения. tenant_id = 1.
dotnet build + dotnet test — без ошибок.
```

---

## Step 5: Integration

```
Подключи фронтенд Phase XX к бэкенду.

Прочитай:
1. docs/tasks/integration/INTEGRATION_PHASE_XX.md
2. docs/tasks/backend/BACKEND_PHASE_XX_CONTRACTS.md — Mapping Table

Убери моки → Refine hooks → loading/error states → проверь CRUD.
Бэкенд: cd ai_speck_backend && dotnet run --project src/ArchiCRM.API
npm run build + npm run typecheck — без ошибок.
```
