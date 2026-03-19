# ArchiCRM Integration — Phase 08: Финансы (M6)

> **Prerequisite:** Backend Phase 08 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 08 реализован (mock data)
> **Forms:** M6.F02 (Счёт), M6.F03 (Платёж), M6.F04 (Реестр финансов)

---

## TASK-I080: Integration — FinanceRegistry.tsx (Глобальный реестр)

```
STEP 1 — Remove mock imports
STEP 2 — Connect:
  - useList<IPaymentScheduleDto>({ resource: "payment-schedule" })
  - useList<IInvoiceListDto>({ resource: "invoices" })
  - useList<IPaymentListDto>({ resource: "payments" })
STEP 3 — Tabs или сводная таблица с тремя типами записей
STEP 4 — Суммы: formatMoney для отображения

VERIFY:
- [ ] Все три типа данных загружаются
- [ ] Фильтры по контракту/объекту работают
- [ ] Суммы отформатированы корректно
```

---

## TASK-I081: Integration — InvoiceModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "invoices" }) / useUpdate
STEP 3 — Привязка к contractId, stageGroupId

VERIFY:
- [ ] Создание счёта → POST → toast → в реестре
- [ ] Редактирование → PUT → toast
```

---

## TASK-I082: Integration — PaymentModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "payments" })
STEP 3 — Привязка к invoiceId

VERIFY:
- [ ] Создание платежа → POST → toast → в реестре
- [ ] Баланс обновляется
```

---

## TASK-I089: Mock Cleanup + Build Verification

```
VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все формы Phase 08 работают с реальным API
```
