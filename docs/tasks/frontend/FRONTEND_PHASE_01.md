# ArchiCRM Frontend — Phase 1: Organization Module

> **Stack:** Refine 4 + MUI 5 + MobX + TypeScript  
> **Dependencies:** Phase 0 complete  
> **Forms:** M8.F03, M8.F04, M8.F01, M8.F02

---

## TASK-F010: Company Card (M8.F03)

```
CONTEXT: Single company card with view/edit toggle and inline bank accounts.

FILE: src/pages/organization/CompanyCard.tsx

REFERENCE UI: Alpha prototype — card with company info, toggle view/edit mode,
  inline bank accounts table below.

DO:
1. View mode: read-only display of all fields (MUI Typography, Grid)
2. Edit mode: all fields become MUI TextFields
3. Fields: Название, Краткое наименование, ОПФ (Select), ИНН (14 digits mask),
   ОКПО, Адрес, ФИО директора, Телефон (mask), Email
4. Bank accounts section (inline MUI Table):
   - Columns: Банк, Расчётный счёт, БИК, Валюта (Select: KGS/USD/EUR), Основной (Radio)
   - [+ Добавить счёт] button, delete icon per row
   - Only one account can be "Основной" (radio behavior)
5. Header: breadcrumb + edit/save/cancel buttons
6. Toast on save

API: GET /api/company, PUT /api/company

VERIFY:
- View mode shows all data read-only
- Toggle to edit → fields become editable
- Add bank account → row appears
- Set primary → others unset
- Save → toast "Данные компании обновлены"
```

---

## TASK-F011: Organization Tree (M8.F04)

```
CONTEXT: Department hierarchy displayed as expandable tree.

FILE: src/pages/organization/DepartmentTree.tsx

DO:
1. Recursive tree component (MUI TreeView or custom)
2. Each node: department name, head employee avatar+name, employee count badge
3. Expand/collapse per node
4. Click node → could highlight or navigate (future: edit department inline)
5. Breadcrumb: Организация → Оргструктура

API: GET /api/departments/tree → nested structure

VERIFY:
- Tree renders all 6 departments with correct hierarchy
- Expand/collapse works per node
- Employee counts correct
```

---

## TASK-F012: Employees Registry (M8.F01)

```
FILE: src/pages/organization/EmployeeList.tsx

DO:
1. MUI DataGrid with columns:
   - Ava (photo/initials), ФИО (link), Должность, Отдел, Телефон, Email, Специализации (badges)
2. Filters: search (debounce 300ms), department Select, active toggle
3. Stat cards: total, active, by department breakdown
4. Click row → opens EmployeeModal

API: GET /api/employees?search=&departmentId=&isActive=

VERIFY:
- Search filters by name
- Department filter works
- Specialization badges show correct codes (АР, КР, ОВ...)
```

---

## TASK-F013: Employee Modal (M8.F02)

```
FILE: src/pages/organization/EmployeeModal.tsx

DO:
1. MUI Dialog (maxWidth=md)
2. Two tabs: "Данные" and "Специализации"
3. Tab 1 — Data:
   - Fields: Фамилия, Имя, Отчество, Отдел (Select), Должность (Select),
     Телефон, Email, Дата приёма (DatePicker), Активен (Switch)
4. Tab 2 — Specializations:
   - Dynamic list of specialization cards
   - Each: specialization Select, primary checkbox, cert series, cert number,
     issued date, expiry date
   - [+ Добавить] button, delete per card
5. Save/Cancel footer

API: GET /api/employees/{id}, PUT /api/employees/{id}, POST /api/employees

VERIFY:
- Edit employee → save → toast
- Add specialization with certificate → persisted
- Create new employee → appears in list
```
