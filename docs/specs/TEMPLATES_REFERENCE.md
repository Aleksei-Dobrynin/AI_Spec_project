# ArchiCRM — Шаблоны файлов для фаз (v3)

> **Назначение:** Справочник шаблонов для ЧЕЛОВЕКА при написании новых phase-файлов.
> **Агенту:** этот файл НЕ нужен при выполнении задач.

---

## 1. Шаблон: FRONTEND_PHASE_XX.md (v3 — без моков)

```markdown
# ArchiCRM Frontend — Phase XX: [Module Name]

> **Workflow:** v3 (DB → Contracts → Backend → **Frontend** → Verify)
> **Step:** 4 — Frontend подключён к реальному API (моков НЕТ)
> **Prerequisites:** Step 1 (DB seed), Step 2 (Contracts), Step 3 (Backend) завершены
> **Backend:** запущен на localhost:5000
> **Forms:** M{N}.F{NN}

---

## ⚠️ Обязательное чтение перед началом
- [ ] docs/tasks/integration/INTEGRATION_PHASE_XX.md — план подключения к API
- [ ] docs/tasks/backend/BACKEND_PHASE_XX_CONTRACTS.md — JSON shapes
- [ ] docs/specs/ux/UX_M{NN}_*.md — формы

## TASK-F{XX}0: [Page/Component Name] (M{N}.F{NN})

CONTEXT: [описание]
FILE: src/pages/{module}/{PageName}.tsx

API ENDPOINTS (из CONTRACTS):
  - GET /api/{resource} → PagedResponse<I{Entity}ListDto>
  - POST /api/{resource} → 201 I{Entity}DetailDto
  ...

REFINE HOOKS:
  - useList<I{Entity}ListDto>({ resource: "{resource}" })
  - useCreate({ resource: "{resource}" })
  ...

TYPES (в src/types/models/{module}.ts):
  I{Entity}ListDto: { ... }
  I{Entity}DetailDto: { ... }

DO:
1. [шаги]

DATA-CY:
  - data-cy="{page}-{element}"

VERIFY:
- [ ] Данные загружаются из API (не из моков)
- [ ] CRUD работает через UI
- [ ] npm run build — без ошибок
```

---

## 2. Шаблон: BACKEND_PHASE_XX.md

(Без изменений от v2 — структура задач по слоям Clean Architecture)

```markdown
# ArchiCRM Backend — Phase XX: [Module Name]

> **Workflow:** v3 (DB → Contracts → **Backend** → Frontend → Verify)
> **Step:** 3
> **Prerequisites:** Step 1 (DB seed), Step 2 (Contracts) завершены
> **Reference:** BACKEND_PHASE_XX_CONTRACTS.md

## ⚠️ Обязательное чтение
- [ ] docs/specs/DB_SCHEMA_REFERENCE.md → секция "{prefix}_"
- [ ] docs/tasks/backend/BACKEND_PHASE_XX_CONTRACTS.md

## TASK-B{XX}0: Domain Entities (DB-first)
## TASK-B{XX}1: DTOs + Validators
## TASK-B{XX}2: Repository Layer (Dapper)
## TASK-B{XX}3: Application Service
## TASK-B{XX}4: API Controllers
## TASK-B{XX}5: Unit + Integration Tests
```

---

## 3. Шаблон: BACKEND_PHASE_XX_CONTRACTS.md (🤖 Step 2)

(Без изменений — генерируется агентом по CONTRACTS_GENERATION_SPEC.md)

---

## 4. Шаблон: INTEGRATION_PHASE_XX.md (🤖 Step 2)

(Генерируется агентом по INTEGRATION_GENERATION_SPEC.md — v3 версия без моков)

---

## 5. Шаблон: archCRM_migration_NNNN_seed.sql (🤖 Step 1)

```sql
-- Phase XX: [Module Name] — Seed Data
-- Дата: [дата]
-- Описание: Тестовые данные для разработки Phase XX

BEGIN;

-- Справочники (если не были заполнены ранее)
INSERT INTO {ref_table} (tenant_id, name, code, is_active, sort_order, created_at, created_by)
VALUES
  (1, 'Значение 1', 'code_1', true, 1, NOW(), 1),
  (1, 'Значение 2', 'code_2', true, 2, NOW(), 1)
ON CONFLICT DO NOTHING;

-- Основные сущности (реалистичные тестовые данные)
INSERT INTO {entity_table} (tenant_id, ..., created_at, created_by, updated_at, updated_by)
VALUES
  (1, ..., NOW(), 1, NOW(), 1),
  ...;

-- Связанные сущности
INSERT INTO {child_table} (tenant_id, {parent}_id, ..., created_at, created_by, updated_at, updated_by)
VALUES
  ...;

COMMIT;
```

Правила seed-данных:
- `tenant_id = 1` для всех записей
- `created_by = 1, updated_by = 1` (admin user)
- Реалистичные данные на русском языке (Бишкек контекст)
- 5-10 записей для основных сущностей
- Связанные справочники — если seed ещё нет
- `ON CONFLICT DO NOTHING` для справочников (идемпотентность)
