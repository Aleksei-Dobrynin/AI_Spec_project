# ArchiCRM — UX: Модуль 7 — Задачи и совещания

> **DB-область:** `task_` (9 таблиц)

### M7.F01 — Реестр задач

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Реестр |
| **URL** | `/tasks` |
| **Роли** | Все |
| **Приоритет** | 🔴 Критический (MVP) |

**Табы:** Мои задачи / Все задачи (если есть права) / Поручил я

**Фильтры:**

| Фильтр | Тип | Источник |
|--------|-----|----------|
| Статус | Multi-select | `task_ref_task_status` |
| Приоритет | Multi-select | `task_ref_task_priority` |
| Объект | Autocomplete | `obj_object` |
| Контракт | Autocomplete | `cont_contract` |
| Исполнитель | Autocomplete | `org_employee` (через `task_assignee`) |
| Автор | Autocomplete | `org_employee` |
| Период (дедлайн) | Date Range | `deadline` |
| Только просроченные | Toggle | `deadline < now AND status ≠ done` |

**Колонки:**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| Заголовок | `title` | Link |
| Объект | `object_id` | Link |
| Приоритет | `priority_id` | Badge (цвет из `color`) |
| Исполнители | `task_assignee` | Avatar Stack (до 3 + "+N") |
| Дедлайн | `deadline` | Date + Time (красный если просрочен) |
| Статус | `status_id` | Badge (цвет) |
| Автор | `created_by` | Avatar |
| Совещание | `meeting_id` | Link (если есть) |

**Переключатель вида:** Таблица / Kanban (столбцы = статусы).

---

### M7.F02 — Карточка задачи

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Drawer (выдвижная панель) |
| **URL** | `/tasks/:id` (или inline drawer) |
| **Приоритет** | 🔴 Критический |

**Основные поля:**

| Поле | DB-поле | Тип | Обяз. |
|------|---------|-----|-------|
| Заголовок | `title` | Text Input | ✓ |
| Описание | `description` | WYSIWYG Editor (TipTap) | — |
| Объект | `object_id` | Autocomplete (`obj_object`) | — |
| Контракт | `contract_id` | Autocomplete (`cont_contract`, filtered по объекту) | — |
| Подэтап | `stage_item_id` | Autocomplete (`exec_stage_item`, filtered по контракту) | — |
| Совещание | `meeting_id` | Autocomplete (`task_meeting`) | — |
| Приоритет | `priority_id` | Select (`task_ref_task_priority`) | ✓ |
| Дедлайн | `deadline` | DateTime Picker | ✓ |
| Статус | `status_id` | Select (`task_ref_task_status`) | ✓ |

**Блок: Исполнители (`task_assignee`)**

Multi-select Autocomplete из `org_employee`. Отображаются как Avatar Stack. Один может быть помечен «Основной» (`is_primary`).

**Блок: Комментарии (`task_comment`)**

| Элемент | Описание |
|---------|----------|
| Лента | Хронологический список комментариев |
| Каждый комментарий | Avatar + ФИО + дата + текст + вложения |
| Файлы комментария | `task_comment_file` → `fs_file`. Превью + скачивание |
| Форма добавления | Textarea + [📎 Прикрепить файл] + [Отправить] |

**Блок: История статусов (`task_status_history`)**

Timeline: Из какого → В какой статус, кто, когда, комментарий.

---

### M7.F03 — Модальное окно: Создание задачи

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Модальное окно |
| **Вызов из** | M7.F01, M1.F02 (вкладка Задачи), M5.F02, M8.F05 (из совещания) |

Поля — те же что в M7.F02, но все обязательные поля заполняются сразу. Автозаполнение `created_by` = текущий пользователь.

---

### M7.F04 — Реестр совещаний

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Реестр |
| **URL** | `/meetings` |
| **Роли** | Все |
| **Приоритет** | 🟢 Средний |

**Колонки:**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| Заголовок | `title` | Link |
| Тип | `meeting_type_id` | Badge |
| Дата | `meeting_date` | Date |
| Время | `meeting_time` | Time |
| Длительность | `duration_minutes` | Text (напр. "30 мин") |
| Zoom | `zoom_join_url` | Button Link [Подключиться] |
| Задач | COUNT(`task_task` WHERE `meeting_id`) | Number |

---

### M7.F05 — Карточка совещания

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка |
| **URL** | `/meetings/:id` |

**Поля:**

| Поле | DB-поле | Тип | Обяз. |
|------|---------|-----|-------|
| Заголовок | `title` | Text Input | ✓ |
| Тип совещания | `meeting_type_id` | Select (`task_ref_meeting_type`) | ✓ |
| Дата | `meeting_date` | Date Picker | ✓ |
| Время начала | `meeting_time` | Time Picker | ✓ |
| Длительность (мин) | `duration_minutes` | Number Input | — |
| Zoom ID | `zoom_meeting_id` | Text Input | — |
| Ссылка Zoom | `zoom_join_url` | URL Input | — |
| Пароль Zoom | `zoom_password` | Text Input | — |
| Видеозапись | `video_file_id` | File Upload | — |
| Аудиозапись | `audio_file_id` | File Upload | — |
| Примечания | `notes` | WYSIWYG Editor | — |

**Секция: Задачи из совещания**

Inline-список задач с `meeting_id` = текущее. Кнопка [+ Создать задачу из совещания].

---

