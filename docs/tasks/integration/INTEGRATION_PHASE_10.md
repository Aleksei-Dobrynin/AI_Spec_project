# ArchiCRM Integration — Phase 10: Уведомления (M9)

> **Prerequisite:** Backend Phase 10 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 10 реализован (mock data)
> **Forms:** M9.F01 (Каналы уведомлений), M9.F02 (Шаблоны уведомлений)

---

## TASK-I100: Integration — NotificationChannelList.tsx

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_CHANNELS } from "@/mocks/notificationData"

STEP 2 — Connect:
  - useList<INotificationChannelDto>({ resource: "notification-channels" })
  - useUpdate для toggle isActive

STEP 3 — CRUD:
  - useCreate({ resource: "notification-channels" }) — добавление канала
  - useDelete({ resource: "notification-channels" }) — удаление

VERIFY:
- [ ] Список каналов загружается из API
- [ ] Toggle активности → PUT → toast
- [ ] Создание нового канала → POST → toast
- [ ] Удаление → DELETE → toast
```

---

## TASK-I101: Integration — NotificationTemplateList.tsx

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_TEMPLATES } from "@/mocks/notificationData"

STEP 2 — Connect:
  - useList<INotificationTemplateDto>({ resource: "notification-templates" })
  - Фильтры: channelId, eventType

STEP 3 — CRUD:
  - useCreate({ resource: "notification-templates" })
  - useUpdate({ resource: "notification-templates" })

STEP 4 — Reference data:
  - Каналы: GET /api/notification-channels (для выпадающего списка)
  - Типы событий: GET /api/refs/notif_ref_event_type

VERIFY:
- [ ] Список шаблонов загружается
- [ ] Фильтры работают
- [ ] Создание/редактирование шаблона → POST/PUT → toast
- [ ] Справочники загружаются в Select
```

---

## TASK-I109: Mock Cleanup + Build Verification

```
DO:
1. Если src/mocks/notificationData.ts не импортируется → удалить
2. Убрать неиспользуемые imports

VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все формы Phase 10 работают с реальным API
```
