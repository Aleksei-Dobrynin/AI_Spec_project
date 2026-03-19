# ArchiCRM Integration — Phase 09: Задачи и совещания (M7)

> **Prerequisite:** Backend Phase 09 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 09 реализован (mock data)
> **Forms:** M7.F01-F05 (Реестр задач, Drawer, Создание, Совещания)

---

## TASK-I090: Integration — TaskList.tsx + TaskKanban.tsx

```
STEP 1 — Remove mock task list data
STEP 2 — Connect:
  - useList<ITaskListDto>({ resource: "tasks", filters, sorters, pagination })
  - Kanban: тот же useList, группировка по statusId на фронте
STEP 3 — Drag & Drop (Kanban):
  - При перетаскивании → useUpdate({ resource: "tasks", id, values: { statusId: newStatus } })

VERIFY:
- [ ] Табличный вид загружает задачи из API
- [ ] Kanban показывает колонки по статусам
- [ ] Drag & Drop меняет статус → PUT
- [ ] Фильтры (assignee, priority, status) работают
```

---

## TASK-I091: Integration — TaskDrawer.tsx

```
STEP 1 — Remove mock task detail
STEP 2 — useOne<ITaskDetailDto>({ resource: "tasks", id })
STEP 3 — Comments: useList({ resource: "tasks/{id}/comments" })
STEP 4 — Add comment: useCreate({ resource: "tasks/{id}/comments" })

VERIFY:
- [ ] Drawer показывает данные из API
- [ ] Комментарии загружаются
- [ ] Новый комментарий → POST → появляется в списке
```

---

## TASK-I092: Integration — TaskCreateModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "tasks" })
STEP 3 — Reference data:
  - Приоритеты: GET /api/refs/task_ref_task_priority
  - Статусы: GET /api/refs/task_ref_task_status
  - Исполнители: GET /api/employees/lookup

VERIFY:
- [ ] Создание задачи → POST → toast → в списке/kanban
- [ ] Справочники загружаются в Select
```

---

## TASK-I093: Integration — MeetingList.tsx + MeetingModal.tsx

```
STEP 1 — Remove mock meeting data
STEP 2 — useList<IMeetingListDto>({ resource: "meetings" })
STEP 3 — useCreate / useUpdate для CRUD

VERIFY:
- [ ] Список совещаний загружается
- [ ] Создание / редактирование совещания работает
```

---

## TASK-I099: Mock Cleanup + Build Verification

```
VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все формы Phase 09 работают с реальным API
```
