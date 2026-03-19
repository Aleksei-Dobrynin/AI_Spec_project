# ArchiCRM Frontend — Phase 2: Reference Tables

> **Dependencies:** Phase 0 complete  
> **Forms:** M11.F01

---

## TASK-F020: Reference Tables Editor (M11.F01)

```
CONTEXT: Generic editor for 28 reference tables across 9 groups.
  This is a single page with a left navigator and right editing area.

FILE: src/pages/settings/ReferenceList.tsx

REFERENCE UI: Alpha prototype — left sidebar with 9 groups containing 28 items
  (each with count badge), right side: inline-editable table rows.

DO:
1. Left panel (sidebar within page, ~200px):
   - 9 groups: Организация, Контрагенты, Объекты, Контракты, Исполнение,
     Финансы, Задачи, Уведомления, Файлы
   - Each group expandable, items inside with record count badge
   - Click item → loads that reference table in right panel
   
2. Right panel (table):
   - Columns: #(sort order), Название (inline edit), Код (inline edit),
     Цвет (ColorPicker popup, only for refs with hasColor flag), Активен (Switch), 
     Порядок (↑/↓ buttons), Delete button
   - Search input above table
   - [+ Добавить] button → appends new row
   - All editing is inline (no modal)
   
3. ColorPicker component:
   - Small colored circle → click opens popup with 18 color grid
   - Selected color shown as preview badge
   
4. Data management:
   - Total count in header: "X справ. · Y записей"
   - Changes auto-save or explicit save button

API: GET /api/refs/{tableName} → items[]
     POST /api/refs/{tableName} → create item
     PUT /api/refs/{tableName}/{id} → update item
     DELETE /api/refs/{tableName}/{id} → soft delete

REFERENCE GROUPS (28 tables):
- Организация: org_ref_legal_form, org_ref_position, org_ref_specialization
- Контрагенты: cpty_ref_customer_type
- Объекты: obj_ref_object_type (hasColor), obj_ref_object_status (hasColor)
- Контракты: cont_ref_contract_type, cont_ref_contract_status, cont_ref_court, cont_ref_act_status
- Исполнение: exec_ref_stage_status, exec_ref_doc_type, exec_ref_doc_status, exec_ref_doc_purpose, exec_ref_authority
- Финансы: fin_ref_currency, fin_ref_schedule_item_type, fin_ref_amount_mode, fin_ref_invoice_status, fin_ref_payment_method
- Задачи: task_ref_task_status, task_ref_task_priority, task_ref_meeting_type
- Уведомления: ntf_ref_event, ntf_ref_channel, ntf_ref_priority
- Файлы: fs_ref_file_category

RESPONSIVE: On mobile, left panel stacks above table (vertical layout).

VERIFY:
- Select "obj_ref_object_type" → shows items with color picker
- Add new item → row appears with inline editing
- Reorder with ↑/↓ → sort_order updates
- Toggle active → item visually dimmed
- Search filters within selected table
```
