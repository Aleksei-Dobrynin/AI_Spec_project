# ArchiCRM Integration — Phase 12: Дашборд и профиль (M12)

> **Prerequisite:** Backend Phase 12 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 12 реализован (mock data)
> **Forms:** M12.F01 (Дашборд — 6 виджетов), M12.F02 (Профиль пользователя)

---

## TASK-I120: Integration — Dashboard.tsx (6 виджетов)

```
STEP 1 — Remove mock imports:
  - Remove: import { MOCK_DASHBOARD } from "@/mocks/dashboardData"

STEP 2 — Connect виджеты:
  - Объекты: GET /api/dashboard/objects-summary
  - Контракты: GET /api/dashboard/contracts-summary
  - Финансы: GET /api/dashboard/finance-summary
  - Задачи: GET /api/dashboard/tasks-summary
  - Этапы: GET /api/dashboard/stages-summary
  - Уведомления: GET /api/dashboard/notifications-recent

STEP 3 — Каждый виджет:
  - useCustom({ url: "/dashboard/...", method: "get" }) или отдельные useList
  - Loading skeleton для каждого виджета
  - Error fallback (показать пустой виджет, не ломать страницу)

STEP 4 — Автообновление:
  - refetchInterval: 60000 (1 мин) для критичных виджетов

VERIFY:
- [ ] Все 6 виджетов загружают данные
- [ ] Графики/числа отображаются корректно
- [ ] Ошибка одного виджета не ломает остальные
- [ ] Автообновление работает
```

---

## TASK-I121: Integration — ProfilePage.tsx

```
STEP 1 — Remove mock profile data

STEP 2 — Connect:
  - Данные профиля: из authProvider.getIdentity() (уже реализовано)
  - Обновление: useUpdate({ resource: "profile" })

STEP 3 — Смена пароля:
  - useCustom({ url: "/auth/change-password", method: "post" })

VERIFY:
- [ ] Профиль показывает данные текущего пользователя
- [ ] Редактирование профиля → PUT → toast
- [ ] Смена пароля работает
```

---

## TASK-I129: Final Cleanup + Full Build Verification

```
DO:
1. Удалить все неиспользуемые mock файлы из src/mocks/
2. Убрать все DEV_MODE условия (если больше не нужны)
3. Убрать неиспользуемые imports во всех файлах

VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] npm run lint — без ошибок
- [ ] Все страницы приложения работают с реальным API
- [ ] Авторизация работает (login → JWT → refresh)
- [ ] Навигация между модулями без ошибок
```
