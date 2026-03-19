# ArchiCRM Frontend — Phase 10: Notifications

> **Dependencies:** Phase 0 complete  
> **Forms:** M9.F01, M9.F02, M11.F03

---

## TASK-F100: Bell Panel — Notification Center (M9.F01)

```
FILE: src/components/widgets/NotifPanel.tsx

Dropdown positioned below bell icon (fixed, right-aligned, width 360px, max-height 70vh).
Grouped by date: Сегодня / Вчера / Ранее
Each notification: colored dot (error/warning/ok/info), title (bold if unread), 
  body (truncated), relative time ("5 мин назад")
Unread: highlighted background
[Прочитать все] button, close button
Click notification → mark read

API: GET /api/notifications, PUT /api/notifications/read-all, PUT /api/notifications/{id}/read
```

---

## TASK-F101: Admin Notification Settings (M9.F02 + M11.F03)

```
FILE: src/pages/notifications/NotifSettings.tsx

Four tabs: Каналы доставки | Настройки по ролям | Матрица по умолчанию | Тихие часы

Tab Channels: system-level delivery channel cards
  В системе (always on), Email SMTP, Telegram Bot, SMS, WhatsApp
  Each: toggle on/off, status badge, config summary, [Настроить] button

Tab Role Defaults: table — role | events (badges) | channels (badges)

Tab Matrix: toggle grid (events × channels)

Tab Quiet Hours: global toggle + time range pickers

API: GET /api/notif-settings/channels, PUT /api/notif-settings/channels
     GET /api/notif-settings/matrix, PUT /api/notif-settings/matrix
```

---

## Дополнения по PHASE_WORKFLOW.md

### Mock Data Requirements

Для всех страниц этой фазы создать файл моков:

**File:** `src/mocks/notificationData.ts`

| Export | Тип | Описание |
|--------|-----|----------|
| `MOCK_NOTIFICATION_CHANNEL_LIST` | `INotificationChannelListDto[]` | Данные для таблицы каналов |
| `MOCK_NOTIFICATION_CHANNEL_DETAIL` | `INotificationChannelDetailDto` | Данные для карточки канала |
| `MOCK_NOTIFICATION_TEMPLATE_LIST` | `INotificationTemplateListDto[]` | Данные для таблицы шаблонов |
| `MOCK_NOTIFICATION_TEMPLATE_DETAIL` | `INotificationTemplateDetailDto` | Данные для карточки шаблона |
| `MOCK_NOTIFICATION_PREFERENCE_LIST` | `INotificationPreferenceListDto[]` | Данные для панели настроек |
| `MOCK_NOTIFICATION_PREFERENCE_DETAIL` | `INotificationPreferenceDetailDto` | Данные для карточки настройки |

### Refine Resources

| Страница | Resource | Hooks при интеграции |
|----------|----------|---------------------|
| `ChannelList.tsx` | `"notification-channels"` | `useList`, `useDelete` |
| `TemplateList.tsx` | `"notification-templates"` | `useList`, `useDelete` |
| `PreferencePanel.tsx` | `"notification-prefs"` | `useList`, `useUpdate` |

### Data-CY Attributes

| Страница | Атрибут | Элемент |
|----------|---------|---------|
| ChannelList | `notif-channels-search-input` | Поле поиска |
| ChannelList | `notif-channels-create-btn` | Кнопка создания |
| TemplateList | `notif-templates-search-input` | Поле поиска |
| TemplateList | `notif-templates-create-btn` | Кнопка создания |
| PreferencePanel | `notif-prefs-save-btn` | Кнопка сохранения |
| PreferencePanel | `notif-prefs-reset-btn` | Кнопка сброса |
