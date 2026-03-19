# ArchiCRM Integration — Phase 11: Настройки (M11)

> **Prerequisite:** Backend Phase 11 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 11 реализован (mock data)
> **Forms:** M11.F01 (Управление справочниками), M11.F02 (Журнал аудита)

---

## TASK-I110: Integration — RefsManager.tsx

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_REFS } from "@/mocks/settingsData"

STEP 2 — Connect:
  - Динамический ресурс: useList({ resource: `refs/${selectedTable}` })
  - Выбор таблицы из списка доступных справочников

STEP 3 — CRUD:
  - useCreate({ resource: `refs/${table}` }) — добавление записи
  - useUpdate({ resource: `refs/${table}` }) — редактирование
  - useDelete({ resource: `refs/${table}` }) — удаление (soft)

STEP 4 — Список справочных таблиц:
  - GET /api/refs — список всех доступных таблиц

VERIFY:
- [ ] Список справочных таблиц загружается
- [ ] Выбор таблицы → загрузка записей
- [ ] CRUD операции работают для каждой таблицы
- [ ] Валидация (обязательные поля) работает
```

---

## TASK-I111: Integration — AuditLog.tsx

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_AUDIT } from "@/mocks/settingsData"

STEP 2 — Connect:
  - useList<IAuditLogDto>({ resource: "audit", pagination, filters })

STEP 3 — Фильтры:
  - По пользователю (userId)
  - По действию (action: create/update/delete)
  - По сущности (entityType)
  - По дате (dateRange)

VERIFY:
- [ ] Журнал аудита загружается
- [ ] Фильтры работают
- [ ] Пагинация работает
- [ ] Детали записи показываются (diff до/после)
```

---

## TASK-I119: Mock Cleanup + Build Verification

```
DO:
1. Если src/mocks/settingsData.ts не импортируется → удалить
2. Убрать неиспользуемые imports

VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все формы Phase 11 работают с реальным API
```
