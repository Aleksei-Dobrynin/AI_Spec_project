# ArchiCRM Frontend — Phase 3: Service Templates (Configurator)

> **Dependencies:** Phase 2 complete (references)  
> **Forms:** M4.F01, M4.F02, M11.F04

---

## TASK-F030: Template Registry (M4.F01)

```
FILE: src/pages/templates/TemplateList.tsx

DO:
1. MUI DataGrid: Название (link), Код, Тип контракта (colored badge),
   Групп этапов (count), Подэтапов (count), Документов (count),
   Строк в графике (count), Активен (Switch)
2. [+ Создать шаблон] button → navigates to TemplateEdit with empty template
3. Click name → navigates to TemplateEdit with loaded template

API: GET /api/templates, DELETE /api/templates/{id}

VERIFY:
- Registry shows all templates with correct counts
- Create button opens editor
- Click name opens editor with data loaded
```

---

## TASK-F031: Template Editor (M4.F02) — COMPLEX

```
CONTEXT: Visual workflow constructor. 3-level hierarchy:
  Template → Stage Groups → Stage Items → Required Documents.
  Plus payment schedule template.

FILE: src/pages/templates/TemplateEdit.tsx

REFERENCE UI: Alpha prototype — Block 1 (basic info), Block 2 (stage tree accordion),
  Block 3 (payment schedule table). Two tabs for stages vs payments.

DO:
1. Header: breadcrumb (Настройки → Шаблоны услуг → {name}),
   [Назад] button, [Сохранить] button
   
2. Block 1 — Basic Info (MUI Card):
   - Название (required), Код (required, slug format)
   - Тип контракта (Select from cont_ref_contract_type), Активен (Switch)
   - Описание (multiline TextField)
   
3. Tabs: "Этапы ({groupCount} групп · {itemCount} подэт. · {docCount} док.)" | "График платежей ({count})"

4. Tab: Stages — Accordion tree:
   a. [+ Добавить группу] button at top
   b. Each Group (MUI Accordion with accent left border):
      - Header: expand/collapse, inline-edit name, "{N} подэт." badge,
        ↑/↓ reorder buttons, delete (Trash2) button
      - Body: list of stage items
   c. Each Stage Item (indented row with left border):
      - Expand arrow (if has docs), inline name edit, code input,
        days input (number), specialization Select, "{N} док." badge,
        [+ doc] button (FileText icon), delete button
      - If expanded: nested document list
   d. Each Required Document (deeper indented row):
      - FileText icon, inline name edit, doc type Select, authority Select,
        mandatory Switch, delete button
   e. [+ Подэтап] button at bottom of each group
   f. All levels support add/delete/reorder via drag (@dnd-kit) or ↑/↓ buttons

5. Tab: Payment Schedule:
   - [+ Добавить строку] button + total percentage display (green if 100%, red if not)
   - MUI Table: #, Тип платежа (Select: Предоплата/Промежуточный/Финальный),
     Режим (Select: %/Фикс.), Значение (number input), Описание, Delete button
   - Preview badges below table: colored chips showing each payment

API: GET /api/templates/{id} (deep nested), POST /api/templates, PUT /api/templates/{id}

STATE MANAGEMENT: Keep entire template in local state, send full object on save.
  Use immer or manual immutable updates for deeply nested changes.

VERIFY:
- Load "Проектирование" template → 4 groups, 12 items, 10 docs, 3 payments
- Add group → appears at bottom
- Add item to group → appears in group
- Add doc to item → appears nested
- Reorder groups → sort_order updates
- Payment total = 100% → green, ≠100% → red
- Save → toast "Шаблон сохранён"
```
