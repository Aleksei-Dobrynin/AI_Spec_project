# ArchiCRM Frontend — Phase 7: Execution (Stages & Documents)

> **Dependencies:** Phase 6 complete  
> **Forms:** M5.F01, M5.F02, M5.F03, M5.F04, M5.F05

---

## TASK-F070: Global Stages Registry (M5.F01)

```
FILE: src/pages/execution/StageList.tsx

Flattens all stage items across all contracts into one table.
Stat cards: Всего, В работе, Завершено, Просрочено
Filters: search, status, only overdue toggle
Columns: Объект, Группа, Подэтап (link → drawer), Исполнитель (Ava), Дни, Спец (badge), Статус (colored badge)
Click row → opens StageDrawer

API: GET /api/stages?search=&statusId[]=&overdue=true
```

---

## TASK-F071: Stage Item Drawer (M5.F02)

```
FILE: src/pages/execution/StageDrawer.tsx

MUI Drawer anchor=right, width ~500px.
Header: breadcrumb (group → contract), status badge
Two tabs: Данные | Документы ({count})

Tab Data: name, status (Select), planned days, executor (Select), specialization (read-only badge), notes
Tab Documents: list of document cards, each clickable → opens DocumentModal

API: GET /api/stages/{id}, PUT /api/stages/{id}
```

---

## TASK-F072: Stage Tree (M5.F03) — Inline Component

```
FILE: src/pages/execution/StageTree.tsx

Reusable component used in: ContractShow (Этапы tab), ObjectShow (Этапы tab).
Props: stages[] (groups with nested items)

Each group: accordion, name, progress bar + percentage
Each item: status dot (colored), name, spec badge, days, executor name, status badge
Click item → opens StageDrawer
```

---

## TASK-F073: Document Modal (M5.F04)

```
FILE: src/pages/execution/DocumentModal.tsx

Info section: type, status badge, authority, mandatory badge
Versions table: version number, doc number, date, valid from/to, status
Current version highlighted. [+ Загрузить новую версию] button (file upload placeholder)

API: GET /api/documents/{id}
```

---

## TASK-F074: Global Documents Registry (M5.F05)

```
FILE: src/pages/execution/DocumentList.tsx

Columns: Документ (link), Объект, Этап, Тип, Орган, Статус (badge), Версий
Click → DocumentModal

API: GET /api/documents?search=&statusId[]=
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/taskData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_TASK_LIST` | `ITaskListDto[]` | Данные для таблицы задач (5-10 записей) |
| `MOCK_TASK_DETAIL` | `ITaskDetailDto` | Данные для карточки задачи (1 запись с вложенностями) |
| `MOCK_MEETING_LIST` | `IMeetingListDto[]` | Данные для таблицы совещаний (5-10 записей) |
| `MOCK_MEETING_DETAIL` | `IMeetingDetailDto` | Данные для карточки совещания (1 запись с вложенностями) |
| `MOCK_COMMENT_LIST` | `ICommentListDto[]` | Данные для списка комментариев (5-10 записей) |
| `MOCK_COMMENT_DETAIL` | `ICommentDetailDto` | Данные для комментария (1 запись) |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `TaskList.tsx` | `"tasks"` | `useList`, `useDelete` |
| `TaskKanban.tsx` | `"tasks"` | `useList`, `useUpdate` |
| `TaskModal.tsx` | `"tasks"` | `useOne`, `useCreate`, `useUpdate` |
| `MeetingList.tsx` | `"meetings"` | `useList`, `useDelete` |
| `MeetingModal.tsx` | `"meetings"` | `useOne`, `useCreate`, `useUpdate` |

### Data-CY Attributes

Каждый интерактивный элемент должен иметь атрибут `data-cy`:

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| TaskList | `task-list-search-input` | Поле поиска |
| TaskList | `task-list-create-btn` | Кнопка создания |
| TaskList | `task-list-table` | Таблица данных |
| TaskList | `task-list-row-{id}` | Строка таблицы |
| TaskKanban | `task-kanban-board` | Канбан-доска |
| TaskKanban | `task-kanban-column-{status}` | Колонка канбана |
| TaskKanban | `task-kanban-card-{id}` | Карточка задачи |
| TaskModal | `task-modal` | Модальное окно |
| TaskModal | `task-modal-save-btn` | Кнопка сохранения |
| TaskModal | `task-modal-cancel-btn` | Кнопка отмены |
| MeetingList | `meeting-list-search-input` | Поле поиска |
| MeetingList | `meeting-list-create-btn` | Кнопка создания |
| MeetingList | `meeting-list-table` | Таблица данных |
| MeetingList | `meeting-list-row-{id}` | Строка таблицы |
| MeetingModal | `meeting-modal` | Модальное окно |
| MeetingModal | `meeting-modal-save-btn` | Кнопка сохранения |
| MeetingModal | `meeting-modal-cancel-btn` | Кнопка отмены |
