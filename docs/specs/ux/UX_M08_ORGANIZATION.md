# ArchiCRM — UX: Модуль 8 — Организация и сотрудники

> **DB-область:** `org_` (8 таблиц)

### M8.F01 — Реестр сотрудников

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Реестр |
| **URL** | `/employees` |
| **Роли** | Админ, Руководитель |
| **Приоритет** | 🟡 Высокий |

**Фильтры:** Отдел, Должность, Активен (Toggle), Поиск по ФИО.

**Колонки:**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| ФИО | `last_name` + `first_name` + `middle_name` | Link |
| Отдел | `department_id` | Badge |
| Должность | `position_id` | Text |
| Телефон | `phone` | Text |
| Email | `email` | Text |
| Дата приёма | `hire_date` | Date |
| Активен | `is_active` | Toggle |
| Объектов | COUNT(связанных `obj_object`) | Number Badge |
| Задач | COUNT(активных `task_task`) | Number Badge |

---

### M8.F02 — Карточка сотрудника

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка с вкладками |
| **URL** | `/employees/:id` |
| **Приоритет** | 🟡 Высокий |

**Блок 1: Основные данные**

| Поле | DB-поле | Тип | Обяз. |
|------|---------|-----|-------|
| Фамилия | `last_name` | Text Input | ✓ |
| Имя | `first_name` | Text Input | ✓ |
| Отчество | `middle_name` | Text Input | — |
| Компания | `company_id` | Select (`org_company`) | ✓ |
| Отдел | `department_id` | Select (`org_department`) | ✓ |
| Должность | `position_id` | Select (`org_ref_employee_position`) | ✓ |
| Учётная запись | `user_account_id` | Link на `auth_user_account` | — |
| Телефон | `phone` | Text Input | — |
| Email | `email` | Text Input | — |
| Дата приёма | `hire_date` | Date Picker | ✓ |
| Дата увольнения | `dismiss_date` | Date Picker | — |
| Активен | `is_active` | Toggle | ✓ |

**Блок 2: Специализации и сертификаты (`org_employee_specialization`)**

Inline-таблица:

| Поле | DB-поле | Тип |
|------|---------|-----|
| Специализация | `specialization_id` | Select (`org_ref_specialization`) |
| Основная | `is_primary` | Radio |
| Серия сертификата | `certificate_series` | Text Input |
| Номер сертификата | `certificate_number` | Text Input |
| Дата выдачи | `certificate_issued` | Date Picker |
| Срок действия | `certificate_expires` | Date Picker |

[+ Добавить специализацию]

**Вкладки:**

| Вкладка | Содержание |
|---------|-----------|
| Объекты | Объекты, где сотрудник = ответственный |
| Задачи | Активные задачи сотрудника |
| Загрузка | Виджеты: объектов / задач / % загрузки |
| История | Audit log |

---

### M8.F03 — Карточка компании

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка |
| **URL** | `/settings/company` |
| **Роли** | Админ |
| **Приоритет** | 🟡 Высокий |

**Поля:**

| Поле | DB-поле | Тип | Обяз. |
|------|---------|-----|-------|
| Наименование | `name` | Text Input | ✓ |
| Краткое наименование | `short_name` | Text Input | — |
| Орг-правовая форма | `legal_form_id` | Select | ✓ |
| ИНН | `inn` | Text Input | ✓ |
| ОКПО | `okpo` | Text Input | — |
| Адрес | `address` | Text Input | — |
| Телефон | `phone` | Text Input | — |
| Email | `email` | Text Input | — |
| Логотип | `logo_path` | Image Upload | — |

**Блок: Банковские счета (`org_bank_account`)**

Аналогично M2.F02, Блок 2.

---

### M8.F04 — Оргструктура (дерево отделов)

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Дерево (Tree View) |
| **URL** | `/settings/departments` |
| **Роли** | Админ |

**Описание:** Иерархическое дерево из `org_department` (parent_id). Drag&drop для реорганизации. Клик по отделу → inline-редактирование.

Поля отдела:

| Поле | DB-поле | Тип |
|------|---------|-----|
| Название | `name` | Text Input |
| Код | `code` | Text Input |
| Начальник | `head_employee_id` | Autocomplete |
| Порядок | `sort_order` | Drag&drop |
| Активен | `is_active` | Toggle |

---

