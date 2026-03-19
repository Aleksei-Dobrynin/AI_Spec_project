# ArchiCRM — Phase Workflow (v3)

> **Дата:** 2026-03-19
> **Назначение:** 5-шаговый процесс: DB → Contracts → Backend → Frontend → Verify

---

## 0. Карта документации

### 0.1 Спецификации (`docs/specs/`)

| Файл | Назначение | Когда читать |
|------|-----------|--------------|
| **`PHASE_WORKFLOW.md`** | Этот файл | Перед началом любой фазы |
| **`ux/UX_M{NN}_*.md`** | Формы модуля с полями, валидацией | Step 1, 2, 4 |
| **`ux/UX_COMMON.md`** | Общие UI-паттерны | Step 4 |
| **`frontend/FRONTEND_CORE.md`** | Refine hooks, MUI, data provider | Step 4 |
| **`frontend/FRONTEND_PATTERNS.md`** | Ошибки, тесты, responsive, i18n | Step 4 |
| **`backend/BACKEND_CORE.md`** | Clean Architecture, API конвенции | Step 2, 3 |
| **`backend/BACKEND_MODULES.md`** | Monitoring, Audit, Finance Ledger | Только для соотв. модулей |
| **`DB_SCHEMA_REFERENCE.md`** | Компактная справка по 89 таблицам | **ОБЯЗАТЕЛЬНО** Step 1, 2, 3 |
| **`CONTRACTS_GENERATION_SPEC.md`** | Инструкция генерации контрактов | Step 2 |
| **`INTEGRATION_GENERATION_SPEC.md`** | Инструкция генерации интеграции | Step 2 |

### 0.2 База данных — DB-First

1. **Перед началом фазы** — ВСЕГДА читать `DB_SCHEMA_REFERENCE.md`
2. **Step 1 генерирует миграцию** — агент создаёт SQL seed + структуру (если нужна)
3. **Существующие миграции НЕ РЕДАКТИРОВАТЬ** — только добавлять новые
4. **Формат:** `archCRM_migration_NNNN.sql` (структура), `archCRM_migration_NNNN_seed.sql` (данные)
5. **Обёртка:** `BEGIN; ... COMMIT;`

### 0.3 Задачи по фазам (`docs/tasks/`)

| Папка | Step | Файлы | Кто создаёт |
|-------|------|-------|-------------|
| `tasks/backend/` | Step 2 | `BACKEND_PHASE_XX_CONTRACTS.md` | 🤖 Агент |
| `tasks/integration/` | Step 2 | `INTEGRATION_PHASE_XX.md` | 🤖 Агент |
| `tasks/backend/` | Step 3 | `BACKEND_PHASE_XX.md` | ✏️ Готовый |
| `tasks/frontend/` | Step 4 | `FRONTEND_PHASE_XX.md` | ✏️ Готовый |

---

## 1. Workflow — 5 шагов

```
┌──────────────────────────────────────────────────────────────────┐
│  Phase XX                                                        │
│                                                                  │
│  Step 1  🗄️ DB MIGRATION + SEED DATA                             │
│          → Читает DB_SCHEMA_REFERENCE + UX спеку                 │
│          → Генерирует SQL миграцию (если нужны новые таблицы)     │
│          → Генерирует SQL seed с тестовыми данными                │
│          → Обновляет DB_SCHEMA_REFERENCE.md (если были изменения) │
│                    ↓                                             │
│  Step 2  📋 CONTRACTS + INTEGRATION (проектирование)              │
│          → Анализирует UX + DB + specs                           │
│          → Генерирует BACKEND_PHASE_XX_CONTRACTS.md              │
│          → Генерирует INTEGRATION_PHASE_XX.md                    │
│                    ↓                                             │
│  Step 3  ⚙️ BACKEND                                               │
│          → Реализует по контрактам + BACKEND_PHASE_XX.md          │
│          → entities, repo, service, controller + тесты           │
│          → dotnet build + dotnet test                            │
│                    ↓                                             │
│  Step 4  🖥️ FRONTEND (сразу к реальному API, БЕЗ моков)           │
│          → Реализует по FRONTEND_PHASE_XX.md + Integration spec   │
│          → Refine hooks → реальный API                           │
│          → npm run build + npm run typecheck                     │
│                    ↓                                             │
│  Step 5  ✅ VERIFICATION + USER REVIEW                            │
│          → Проверяет CRUD через UI + API                         │
│          → Пользователь проверяет, даёт обратную связь           │
│                                                                  │
│  ✅ Phase XX DONE                                                │
└──────────────────────────────────────────────────────────────────┘
```

### Правила

1. **Шаги строго последовательны.** Нельзя Step 3 без Step 2.
2. **Моков НЕТ.** Фронтенд подключается к реальному API. Тестовые данные — в БД через seed.
3. **Seed обязателен на Step 1.** БД должна содержать реалистичные тестовые данные.
4. **Contracts + Integration — ДО кода.** Step 2 = проектирование, Step 3-4 = реализация.
5. **Тесты обязательны на Step 3.** Минимум 2 теста на endpoint.
6. **User Review только на Step 5.** Пользователь видит полностью работающую фичу.

### Что читает агент на каждом шаге

```
Step 1 (DB Migration + Seed):
  → DB_SCHEMA_REFERENCE.md           — какие таблицы уже есть
  → ux/UX_M{NN}_*.md                — какие поля нужны
  → BACKEND_PHASE_XX.md             — какие сущности ожидаются

Step 2 (Contracts + Integration):
  → CONTRACTS_GENERATION_SPEC.md    — как генерировать контракты
  → INTEGRATION_GENERATION_SPEC.md  — как генерировать интеграцию
  → DB_SCHEMA_REFERENCE.md          — реальная БД (после Step 1)
  → backend/BACKEND_CORE.md         — API конвенции
  → ux/UX_M{NN}_*.md               — формы → API shapes
  → FRONTEND_PHASE_XX.md            — какие компоненты ожидаются

Step 3 (Backend):
  → BACKEND_PHASE_XX_CONTRACTS.md   — 🤖 контракты (из Step 2)
  → BACKEND_PHASE_XX.md             — ✏️ структура кода
  → DB_SCHEMA_REFERENCE.md          — проверить таблицы

Step 4 (Frontend → реальный API):
  → FRONTEND_PHASE_XX.md            — ✏️ задачи
  → INTEGRATION_PHASE_XX.md         — 🤖 как подключаться к API
  → BACKEND_PHASE_XX_CONTRACTS.md   — JSON shapes для типов
  → ux/UX_M{NN}_*.md               — поля, валидации
  → frontend/FRONTEND_CORE.md       — Refine hooks

Step 5 (Verification):
  → Проверить: dotnet test, npm run build, npm run typecheck
  → Проверить: CRUD через UI с реальной БД
  → Пользователь проверяет UI
```

---

## 2. Checklist завершения фазы

- [ ] **DB:** миграция + seed применены
- [ ] **Contracts:** BACKEND_PHASE_XX_CONTRACTS.md создан
- [ ] **Integration:** INTEGRATION_PHASE_XX.md создан
- [ ] **Backend:** `dotnet build` + `dotnet test` OK (0 failures)
- [ ] **Frontend:** `npm run build` + `npm run typecheck` OK
- [ ] **E2E:** CRUD через UI работает с реальной БД
- [ ] **User review:** пользователь подтвердил

---

## 3. Маппинг фаз → модули

| Phase | Модуль | UX-файл | Refine resource(s) |
|-------|--------|---------|---------------------|
| 00 | M10: Auth | UX_M10_AUTH.md | `auth/login`, `auth/refresh` |
| 01 | M8: Organization | UX_M08_ORGANIZATION.md | `companies`, `departments`, `employees` |
| 02 | M10: Roles | UX_M10_AUTH.md | `roles`, `permissions` |
| 03 | M4: Templates | UX_M04_TEMPLATES.md | `templates` |
| 04 | M2: Counterparties | UX_M02_COUNTERPARTIES.md | `counterparties/orgs`, `counterparties/persons` |
| 05 | M1: Objects | UX_M01_OBJECTS.md | `objects` |
| 06 | M3: Contracts | UX_M03_CONTRACTS.md | `contracts`, `amendments`, `acceptance-acts` |
| 07 | M5: Execution | UX_M05_EXECUTION.md | `stage-groups`, `stage-items`, `documents` |
| 08 | M6: Finance | UX_M06_FINANCE.md | `payment-schedule`, `invoices`, `payments` |
| 09 | M7: Tasks | UX_M07_TASKS.md | `tasks`, `meetings` |
| 10 | M9: Notifications | UX_M09_NOTIFICATIONS.md | `notification-channels` |
| 11 | M11: Settings | UX_M11_SETTINGS.md | `refs/{table}`, `audit` |
| 12 | M12: Dashboard | UX_M12_DASHBOARD.md | `dashboard/*`, `profile` |
