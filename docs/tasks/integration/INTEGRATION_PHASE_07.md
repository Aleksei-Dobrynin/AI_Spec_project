# ArchiCRM Integration — Phase 07: Исполнение / Этапы (M5)

> **Prerequisite:** Backend Phase 07 реализован и запущен на localhost:5000
> **Prerequisite:** Frontend Phase 07 реализован (mock data)
> **Forms:** M5.F01-F05 (Реестр этапов, Drawer, Дерево, Документ, Реестр документов)

---

## TASK-I070: Integration — StageGroupList.tsx (Глобальный реестр)

```
STEP 1 — Remove mock imports
STEP 2 — Connect: useList<IStageGroupListDto>({ resource: "stage-groups" })
STEP 3 — Фильтры: objectId, contractId, status

VERIFY:
- [ ] Список групп этапов загружается из API
- [ ] Фильтры по объекту/контракту работают
```

---

## TASK-I071: Integration — StageItemDrawer.tsx

```
STEP 1 — Remove mock detail data
STEP 2 — Connect:
  - useOne<IStageItemDetailDto>({ resource: "stage-items", id })
  - useUpdate для изменения статуса, % выполнения
STEP 3 — Документы этапа: useList с фильтром stageItemId

VERIFY:
- [ ] Drawer открывается с данными из API
- [ ] Обновление статуса → PUT → toast
- [ ] Список документов этапа загружается
```

---

## TASK-I072: Integration — StageTree.tsx (Inline в ContractCard)

```
STEP 1 — Remove mock tree data
STEP 2 — Connect: useList<IStageGroupDetailDto> с фильтром contractId
STEP 3 — Вложенная структура: groups → items из одного ответа API

VERIFY:
- [ ] Дерево этапов рендерится из API данных
- [ ] Раскрытие/сворачивание работает
```

---

## TASK-I073: Integration — DocumentModal.tsx

```
STEP 1 — Remove mock data
STEP 2 — useCreate({ resource: "documents" })
STEP 3 — File upload (если есть): multipart/form-data

VERIFY:
- [ ] Создание документа → POST → toast
- [ ] Загрузка файла работает (если реализовано)
```

---

## TASK-I074: Integration — DocumentList.tsx (Глобальный реестр)

```
STEP 1 — Remove mock data
STEP 2 — useList<IDocumentListDto>({ resource: "documents" })
STEP 3 — Фильтры: objectId, contractId, stageItemId, docType

VERIFY:
- [ ] Реестр документов загружается
- [ ] Фильтры работают
```

---

## TASK-I079: Mock Cleanup + Build Verification

```
VERIFY:
- [ ] npm run build — без ошибок
- [ ] npm run typecheck — без ошибок
- [ ] Все 5 форм Phase 07 работают с реальным API
```
