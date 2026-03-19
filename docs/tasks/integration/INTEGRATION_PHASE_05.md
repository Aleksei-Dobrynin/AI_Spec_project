# ArchiCRM Integration — Phase 05: Объекты строительства (M1)

> **Prerequisite:** Backend Phase 05 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 05 реализован (mock data)
> **Forms:** M1.F01 (Реестр), M1.F02 (Карточка), M1.F03 (Создание)

---

## TASK-I050: Integration — ObjectList.tsx

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_OBJECT_LIST } from "@/mocks/objectData"

STEP 2 — Connect Refine hooks:
  const { data, isLoading, isError } = useList<IObjectListDto>({
    resource: "objects",
    pagination: { current: page, pageSize },
    sorters: [{ field: sortField, order: sortDir }],
    filters: [
      { field: "status", operator: "eq", value: statusFilter },
      { field: "search", operator: "contains", value: search },
    ],
  });

STEP 3 — Loading/Error/Empty states

STEP 4 — Field mapping:
  | Mock field | API field | Transform |
  |-----------|-----------|-----------|
  | name | name | — |
  | address | address | — |
  | status | statusName | — (resolved by backend) |
  | type | typeName | — |
  | startDate | startDate | dayjs format |

VERIFY:
- [ ] Список объектов загружается из API
- [ ] Фильтр по статусу работает
- [ ] Поиск работает
- [ ] Сортировка работает
```

---

## TASK-I051: Integration — ObjectCreate.tsx (Wizard)

```
STEP 1 — Remove mock data for wizard steps

STEP 2 — Connect hooks:
  - useCreate для POST /api/objects
  - useList для справочников (типы объектов, статусы)
  - Wizard шаги собирают данные → финальный POST

STEP 3 — Reference data:
  - Типы объектов: GET /api/refs/obj_ref_object_type
  - Статусы: GET /api/refs/obj_ref_object_status

VERIFY:
- [ ] Wizard проходится до конца
- [ ] POST создаёт объект
- [ ] Redirect на карточку после создания
```

---

## TASK-I052: Integration — ObjectCard.tsx

```
STEP 1 — Remove mock detail data

STEP 2 — Connect hooks:
  - useOne<IObjectDetailDto>({ resource: "objects", id })
  - useUpdate для редактирования inline-полей
  - useDelete для удаления

STEP 3 — Tabs:
  - Вкладки загружают связанные данные (контракты, этапы, документы)
  - Используют отдельные useList с фильтром по objectId

VERIFY:
- [ ] Карточка загружается по ID из URL
- [ ] Вкладки показывают связанные данные
- [ ] Редактирование полей → PUT → toast
- [ ] Удаление → DELETE → redirect на список
```

---

## TASK-I059: Mock Cleanup + Build Verification

```
DO:
1. Если src/mocks/objectData.ts не импортируется → удалить
2. Убрать неиспользуемые imports

VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все страницы Phase 05 работают с реальным API
```
