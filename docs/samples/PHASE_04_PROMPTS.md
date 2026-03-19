# Промпты для запуска Phase 04: Контрагенты (M2)

> **Workflow v3:** DB Seed → Contracts → Backend → Frontend → Verify
> **Как использовать:** копируй нужный промпт и вставляй в Claude Code.
> **Моков НЕТ** — фронтенд сразу подключается к реальному API.

---

## Общая схема

```
Step 1 → Step 2 → Step 3 → Step 4 → Step 5
DB Seed   Contracts  Backend   Frontend   Verify
(агент)   (агент)    (агент)   (агент)    (агент + ты)
```

---

## Step 1: DB Migration + Seed Data

```
Подготовь базу данных для Phase 04 — Контрагенты (M2).

Перед началом прочитай:
1. docs/specs/DB_SCHEMA_REFERENCE.md — какие таблицы уже существуют (cpty_*, org_ref_legal_form, fin_ref_currency)
2. docs/specs/ux/UX_M02_COUNTERPARTIES.md — какие поля нужны для форм M2
3. docs/tasks/backend/BACKEND_PHASE_04.md — какие сущности ожидаются

Проверь:
- Таблицы cpty_organization, cpty_person, cpty_org_bank_account — существуют ли?
- Справочники org_ref_legal_form, fin_ref_currency — есть ли seed-данные?

Если таблицы уже существуют (migration_0000) и seed справочников уже есть:
- Создай ТОЛЬКО файл seed тестовых данных: docs/specs/DB_Migration/archCRM_migration_NNNN_seed.sql

Seed должен содержать реалистичные тестовые данные:
- 5-7 организаций-контрагентов (разные ОПФ: ОсОО, ОАО, ИП)
- 5-7 физлиц-контрагентов (с паспортными данными)
- 2-3 банковских счёта для каждой организации (KGS, USD)
- Все данные с tenant_id = 1

Если таблиц или колонок НЕ хватает:
- Создай файл миграции: archCRM_migration_NNNN.sql (ALTER TABLE / CREATE TABLE)
- СТОП — покажи мне миграцию перед применением

Формат: BEGIN; ... COMMIT; с комментарием в начале.

После создания:
- Применить: psql -f archCRM_migration_NNNN_seed.sql
- Обновить DB_SCHEMA_REFERENCE.md если были структурные изменения
```

---

## Step 2: Contracts + Integration (проектирование)

```
Сгенерируй API-контракты и план интеграции для Phase 04 — Контрагенты.

Перед началом прочитай:
1. docs/specs/CONTRACTS_GENERATION_SPEC.md — как генерировать контракты
2. docs/specs/INTEGRATION_GENERATION_SPEC.md — как генерировать интеграцию
3. docs/specs/DB_SCHEMA_REFERENCE.md — реальная структура БД (после Step 1)
4. docs/specs/backend/BACKEND_CORE.md — API конвенции (REST, error format)
5. docs/specs/ux/UX_M02_COUNTERPARTIES.md — формы M2 (поля → API shapes)
6. docs/tasks/frontend/FRONTEND_PHASE_04.md — какие компоненты ожидаются

Создай два файла:

1. docs/tasks/backend/BACKEND_PHASE_04_CONTRACTS.md:
   - Секция 0: расхождения данных ↔ реальная БД
   - Endpoints для: organizations, persons, bank-accounts
   - JSON shapes запросов и ответов
   - SQL-запросы (Dapper)
   - Frontend Mapping Table

2. docs/tasks/integration/INTEGRATION_PHASE_04.md:
   - Для каждого компонента: endpoint, Refine hook, field mapping
   - Loading/Error states
   - Reference data loading (справочники)
   - Даты: отображение DD.MM.YYYY, отправка YYYY-MM-DD

ВАЖНО: это проектирование, код НЕ пишется на этом шаге.
```

---

## Step 3: Backend реализация

```
Реализуй бэкенд Phase 04 — Контрагенты.

Перед началом прочитай:
1. docs/tasks/backend/BACKEND_PHASE_04_CONTRACTS.md — контракты API (из Step 2)
2. docs/tasks/backend/BACKEND_PHASE_04.md — пошаговые задачи
3. docs/specs/DB_SCHEMA_REFERENCE.md — структура таблиц cpty_*

Реализуй по слоям (Clean Architecture):
1. Domain — entities в src/ArchiCRM.Domain/Entities/Counterparty/
2. Application — DTOs, interfaces, services, validators
3. Infrastructure — Dapper-репозитории (raw SQL)
4. API — контроллеры с [Authorize] и [RequirePermission]
5. DI — зарегистрировать в DependencyInjection.cs
6. Тесты — минимум 9 unit + 3 integration на каждый CRUD-ресурс

Паттерны бери из существующего кода:
- Entity: src/ArchiCRM.Domain/Entities/Organization/Employee.cs
- Repository: src/ArchiCRM.Infrastructure/Persistence/Repositories/EmployeeRepository.cs
- Service: src/ArchiCRM.Application/Services/EmployeeService.cs
- Controller: src/ArchiCRM.API/Controllers/EmployeesController.cs

ВАЖНО:
- НЕ менять структуру БД без моего разрешения
- tenant_id = 1 (захардкожен в сервисе, как в EmployeeService)

После реализации:
- dotnet build — без ошибок
- dotnet test — все тесты проходят (0 failures)
- Проверь endpoints через Swagger: GET /api/counterparties/orgs должен вернуть seed-данные
```

---

## Step 4: Frontend (подключён к реальному API)

```
Реализуй фронтенд Phase 04 — Контрагенты (M2).
Бэкенд уже запущен на localhost:5000, БД содержит seed-данные.

Перед началом прочитай:
1. docs/tasks/frontend/FRONTEND_PHASE_04.md — пошаговые задачи
2. docs/tasks/integration/INTEGRATION_PHASE_04.md — план подключения к API
3. docs/tasks/backend/BACKEND_PHASE_04_CONTRACTS.md — JSON shapes для типов
4. docs/specs/ux/UX_M02_COUNTERPARTIES.md — формы M2 (поля, валидации)
5. docs/specs/frontend/FRONTEND_CORE.md — Refine hooks, MUI паттерны

⚠️ БЕЗ МОКОВ! Все данные через Refine hooks → реальный API:
- useList → GET /api/counterparties/orgs
- useOne → GET /api/counterparties/orgs/{id}
- useCreate → POST /api/counterparties/orgs
- useUpdate → PUT /api/counterparties/orgs/{id}
- useDelete → DELETE /api/counterparties/orgs/{id}

Справочники загружать через axiosInstance:
- GET /api/refs/org_ref_legal_form → Select ОПФ
- GET /api/refs/fin_ref_currency → Select валют

Правила:
- Каждый интерактивный элемент → data-cy атрибут
- Типы (interfaces) → src/types/models/counterparty.ts
- Zod-схемы → src/schemas/counterpartySchema.ts
- Loading state (CircularProgress), Error state (Alert), Empty state

Prerequisite: запусти бэкенд:
cd ai_speck_backend && dotnet run --project src/ArchiCRM.API

После реализации:
- npm run build — без ошибок
- npm run typecheck — без ошибок
```

---

## Step 5: Verification + User Review

```
Проверь полную интеграцию Phase 04 — Контрагенты.

Backend: cd ai_speck_backend && dotnet run --project src/ArchiCRM.API
Frontend: cd ai_spec_frontend && npm run dev

Проверь:
1. Реестр контрагентов загружает seed-данные из БД
2. Переключение табов (Все / Организации / Физлица) работает
3. Поиск фильтрует через API
4. Создание организации → POST → toast → появляется в списке
5. Редактирование → GET → форма заполнена → PUT → toast → обновлено
6. Удаление → DELETE → toast → исчезло из списка
7. Банковские счета: добавление, удаление, "Основной" переключатель
8. Select ОПФ и Select валют загружают справочники
9. Validation errors от API отображаются на полях
10. Физлица: создание, редактирование, удаление

Build verification:
- dotnet build — без ошибок
- dotnet test — 0 failures
- npm run build — без ошибок
- npm run typecheck — без ошибок

Если всё работает — Phase 04 завершена. Жди ревью от пользователя.
```

---

## Бонус: Полный цикл одним промптом

> ⚠️ Для опытных. Лучше по шагам.

```
Выполни полный цикл Phase 04 — Контрагенты (M2).

Step 1: Подготовь БД. Читай docs/specs/DB_SCHEMA_REFERENCE.md.
        Создай seed: docs/specs/DB_Migration/archCRM_migration_NNNN_seed.sql
        (5-7 организаций, 5-7 физлиц, банк. счета, tenant_id=1).

Step 2: Сгенерируй контракты + интеграцию.
        Читай: CONTRACTS_GENERATION_SPEC.md, INTEGRATION_GENERATION_SPEC.md,
        backend/BACKEND_CORE.md, ux/UX_M02_COUNTERPARTIES.md.
        Создай: BACKEND_PHASE_04_CONTRACTS.md + INTEGRATION_PHASE_04.md.

Step 3: Реализуй бэкенд по docs/tasks/backend/BACKEND_PHASE_04.md + контрактам.
        Проверь: dotnet build + dotnet test.

Step 4: Реализуй фронтенд по docs/tasks/frontend/FRONTEND_PHASE_04.md.
        БЕЗ МОКОВ — Refine hooks → реальный API.
        Читай INTEGRATION_PHASE_04.md для маппинга.
        Проверь: npm run build + npm run typecheck.

Step 5: Проверь CRUD через UI с реальной БД.

СТОП-правила:
- Нет таблицы/колонки в БД → спроси меня
- dotnet build fails → почини до Step 4
- npm run build fails → почини до Step 5
```

---

## Чеклист завершения Phase 04

- [ ] DB: seed-данные в БД (организации + физлица + банк. счета)
- [ ] Contracts: BACKEND_PHASE_04_CONTRACTS.md создан
- [ ] Integration: INTEGRATION_PHASE_04.md создан
- [ ] Backend: `dotnet build` + `dotnet test` — 0 failures
- [ ] Frontend: `npm run build` + `npm run typecheck` — без ошибок
- [ ] E2E: CRUD через UI работает с реальной БД
- [ ] User review: пользователь подтвердил
