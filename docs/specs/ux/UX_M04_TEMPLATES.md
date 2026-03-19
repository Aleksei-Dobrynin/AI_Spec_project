# ArchiCRM — UX: Модуль 4 — Конфигуратор (шаблоны услуг)

> **DB-область:** `tmpl_` (5 таблиц)

### M4.F01 — Реестр шаблонов услуг

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Реестр |
| **URL** | `/settings/templates` |
| **Роли** | Админ, Руководитель |
| **Приоритет** | 🟡 Высокий |

**Колонки:**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| Название | `tmpl_service.name` | Link |
| Код | `code` | Text |
| Тип контракта | `contract_type_id` | Badge |
| Групп этапов | COUNT(`tmpl_stage_group`) | Number |
| Подэтапов | COUNT(`tmpl_stage_item`) | Number |
| Документов | COUNT(`tmpl_required_doc`) | Number |
| Строк в графике | COUNT(`tmpl_payment_schedule`) | Number |
| Активен | `is_active` | Toggle |

---

### M4.F02 — Редактор шаблона услуги

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка-редактор с вложенными секциями |
| **URL** | `/settings/templates/:id` |
| **Роли** | Админ, Руководитель |
| **Приоритет** | 🟡 Высокий |

**Описание:** Визуальный конструктор workflow. Задаёт шаблон, из которого при создании контракта клонируется вся структура.

**Блок 1: Основная информация**

| Поле | DB-поле | Тип | Обяз. |
|------|---------|-----|-------|
| Название | `name` | Text Input | ✓ |
| Код | `code` | Text Input (slug) | ✓ |
| Тип контракта | `contract_type_id` | Select | ✓ |
| Описание | `description` | Textarea | — |
| Активен | `is_active` | Toggle | ✓ |
| Порядок | `sort_order` | Number Input | — |

**Блок 2: Группы этапов и подэтапы (дерево с drag&drop)**

Иерархия: Шаблон услуги → Группы → Подэтапы → Требуемые документы.

Каждая **группа** (`tmpl_stage_group`):

| Поле | DB-поле | Тип |
|------|---------|-----|
| Название группы | `name` | Text Input |
| Порядок | `sort_order` | Drag&drop |
| Описание | `description` | Textarea (collapsible) |

Каждый **подэтап** (`tmpl_stage_item`):

| Поле | DB-поле | Тип |
|------|---------|-----|
| Название | `name` | Text Input |
| Код | `code` | Text Input |
| Плановый срок (дни) | `planned_duration_days` | Number |
| Смещение (дни) | `offset_days` | Number |
| Точка отсчёта | `offset_reference` | Select: от начала контракта / от конца предыдущего / от начала группы |
| Специализация | `specialization_id` | Select (`org_ref_specialization`) |
| Порядок | `sort_order` | Drag&drop |

Каждый **требуемый документ** (`tmpl_required_doc`):

| Поле | DB-поле | Тип |
|------|---------|-----|
| Название документа | `doc_name` | Text Input |
| Тип документа | `doc_type_id` | Select (`exec_ref_doc_type`) |
| Назначение | `doc_purpose_id` | Select (`exec_ref_doc_purpose`) |
| Гос. орган | `authority_id` | Select (`exec_ref_authority`) |
| Обязательный | `is_mandatory` | Toggle |
| Имеет срок действия | `has_expiry` | Toggle |
| Дней до уведомления | `default_notify_days` | Number (если `has_expiry`) |

**Блок 3: Шаблон графика платежей**

Inline-таблица `tmpl_payment_schedule` (аналог M3.F02 Шаг 5, но на уровне шаблона).

---

