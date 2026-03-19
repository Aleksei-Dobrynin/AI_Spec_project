# ArchiCRM — UX: Модуль 2 — Контрагенты

> **DB-область:** `cpty_` (5 таблиц: `cpty_ref_customer_type`, `cpty_organization`, `cpty_person`, `cpty_org_bank_account`)

### M2.F01 — Реестр контрагентов

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Реестр с табами |
| **URL** | `/counterparties` |
| **Роли** | Все |
| **Приоритет** | 🔴 Критический (MVP) |

**Табы над таблицей:** Все / Организации / Физлица

**Фильтры:**

| Фильтр | Тип | Источник |
|--------|-----|----------|
| Тип заказчика | Toggle tab | `cpty_ref_customer_type` |
| Поиск | Search Input | По `name`/`short_name`/`inn` или `last_name`/`first_name`/`inn` |
| Есть объекты | Checkbox | Фильтр по наличию связи с `obj_object` |

**Колонки (организации):**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| Наименование | `cpty_organization.name` | Link |
| Краткое наименование | `short_name` | Text |
| ИНН | `inn` | Text |
| Директор | `director_name` | Text |
| Телефон | `phone` | Text |
| Email | `email` | Text |
| Объектов | COUNT(`obj_object`) | Number Badge |

**Колонки (физлица):**

| Колонка | DB-поле | Тип |
|---------|---------|-----|
| ФИО | `last_name` + `first_name` + `middle_name` | Link |
| ИНН | `inn` | Text |
| Телефон | `phone` | Text |
| Email | `email` | Text |
| Дата рождения | `birth_date` | Date |
| Объектов | COUNT(`obj_object`) | Number Badge |

---

### M2.F02 — Карточка организации-контрагента

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка |
| **URL** | `/counterparties/org/:id` |
| **Приоритет** | 🔴 Критический |

**Блок 1: Основные данные**

| Поле | DB-поле | Тип элемента | Обяз. |
|------|---------|--------------|-------|
| Наименование | `name` | Text Input | ✓ |
| Краткое наименование | `short_name` | Text Input | — |
| Орг-правовая форма | `legal_form_id` | Select Dropdown (`org_ref_legal_form`) | ✓ |
| ИНН | `inn` | Text Input (маска: 14 цифр) | ✓ |
| ОКПО | `okpo` | Text Input | — |
| Адрес | `address` | Text Input | — |
| ФИО директора | `director_name` | Text Input | — |
| Телефон | `phone` | Text Input (маска телефона) | — |
| Email | `email` | Text Input (валидация email) | — |

**Блок 2: Банковские реквизиты (inline-таблица, M:N)**

Динамическая таблица строк из `cpty_org_bank_account`:

| Поле | DB-поле | Тип элемента | Обяз. |
|------|---------|--------------|-------|
| Банк | `bank_name` | Text Input | ✓ |
| Расчётный счёт | `bank_account` | Text Input | ✓ |
| БИК | `bik` | Text Input | ✓ |
| Валюта | `currency_id` | Select (`fin_ref_currency`) | ✓ |
| Основной | `is_primary` | Radio (только один) | — |

Кнопки: [+ Добавить счёт] / [🗑 Удалить] на каждой строке.

**Вкладки карточки:**

| Вкладка | Содержание |
|---------|-----------|
| Объекты | Объекты, где организация — заказчик |
| Контракты | Контракты с этим контрагентом |
| Документы | Связанные документы |
| История | Audit log |

---

### M2.F03 — Карточка физлица-контрагента

| Параметр | Значение |
|----------|----------|
| **Тип формы** | Карточка |
| **URL** | `/counterparties/person/:id` |
| **Приоритет** | 🔴 Критический |

**Поля:**

| Поле | DB-поле | Тип элемента | Обяз. |
|------|---------|--------------|-------|
| Фамилия | `last_name` | Text Input | ✓ |
| Имя | `first_name` | Text Input | ✓ |
| Отчество | `middle_name` | Text Input | — |
| Вариант отчества | `patronymic_variant` | Text Input | — |
| Дата рождения | `birth_date` | Date Picker | — |
| Номер паспорта | `passport_id` | Text Input | — |
| Кем выдан | `passport_issued_by` | Text Input | — |
| Дата выдачи паспорта | `passport_issued_date` | Date Picker | — |
| ИНН | `inn` | Text Input (маска) | — |
| Телефон | `phone` | Text Input (маска) | ✓ |
| Email | `email` | Text Input | — |
| Адрес | `address` | Text Input | — |

**Вкладки:** Объекты, Контракты, История — аналогично M2.F02.

---

