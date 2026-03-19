import { useState, useEffect, useCallback, useMemo, useRef } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Card from "@mui/material/Card";
import Switch from "@mui/material/Switch";
import Breadcrumbs from "@mui/material/Breadcrumbs";
import Link from "@mui/material/Link";
import InputAdornment from "@mui/material/InputAdornment";
import Chip from "@mui/material/Chip";
import List from "@mui/material/List";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemText from "@mui/material/ListItemText";
import Badge from "@mui/material/Badge";
import Collapse from "@mui/material/Collapse";
import IconButton from "@mui/material/IconButton";
import Tooltip from "@mui/material/Tooltip";
import CircularProgress from "@mui/material/CircularProgress";
import useMediaQuery from "@mui/material/useMediaQuery";
import { useTheme } from "@mui/material/styles";
import {
  Search,
  Plus,
  ChevronDown,
  ChevronRight,
  ArrowUp,
  ArrowDown,
  Trash2,
  BookOpen,
} from "lucide-react";
import { useNavigate } from "react-router-dom";

import { axiosInstance } from "@/providers/axiosInstance";
import { ColorPicker } from "@/components/forms/ColorPicker";
import {
  REFERENCE_GROUPS,
  type IReferenceItem,
  type IReferenceTable,
} from "@/types/models/reference";

// ── DEV_MODE: мок-данные в localStorage ─────────────────────────────

const DEV_MODE = true;
const STORAGE_KEY = "archcrm_refs";

type RefStore = Record<string, IReferenceItem[]>;

function getSeedData(): RefStore {
  const seed: RefStore = {};

  const s = (
    tableKey: string,
    items: Array<{ name: string; code?: string; color?: string }>
  ) => {
    seed[tableKey] = items.map((it, i) => ({
      id: i + 1,
      name: it.name,
      code: it.code ?? null,
      color: it.color ?? null,
      sort_order: (i + 1) * 10,
      is_active: true,
    }));
  };

  // Организация
  s("org_ref_legal_form", [
    { name: "ОсОО" },
    { name: "ИП" },
    { name: "ОАО" },
    { name: "ЗАО" },
  ]);
  s("org_ref_position", [
    { name: "Генеральный директор" },
    { name: "Главный архитектор" },
    { name: "Архитектор" },
    { name: "Инженер" },
    { name: "Бухгалтер" },
    { name: "Офис-менеджер" },
    { name: "Менеджер проектов" },
  ]);
  s("org_ref_specialization", [
    { name: "Архитектура" },
    { name: "Градостроительство" },
    { name: "Конструктивные решения" },
    { name: "Инженерные сети" },
    { name: "Дизайн интерьера" },
    { name: "Ландшафтный дизайн" },
    { name: "ОВиК" },
    { name: "ВиК" },
  ]);

  // Контрагенты
  s("cpty_ref_customer_type", [
    { name: "Заказчик" },
    { name: "Субподрядчик" },
    { name: "Поставщик" },
    { name: "Партнёр" },
  ]);

  // Объекты
  s("obj_ref_object_type", [
    { name: "Жилой комплекс", code: "ZHK", color: "#4f8cff" },
    { name: "Частный дом", code: "DOM", color: "#22c55e" },
    { name: "Коммерческое здание", code: "COMM", color: "#f59e0b" },
    { name: "Общественное здание", code: "PUB", color: "#7c5cfc" },
    { name: "Промышленное здание", code: "IND", color: "#ef4444" },
    { name: "Реконструкция", code: "REC", color: "#14b8a6" },
  ]);
  s("obj_ref_object_status", [
    { name: "Новый", color: "#3b82f6" },
    { name: "В работе", color: "#f59e0b" },
    { name: "На паузе", color: "#8b5cf6" },
    { name: "Завершён", color: "#22c55e" },
    { name: "Архив", color: "#6b7280" },
  ]);

  // Контракты
  s("cont_ref_contract_type", [
    { name: "Договор на проектирование", code: "PROJ" },
    { name: "Договор субподряда", code: "SUB" },
    { name: "Договор поставки", code: "SUPPLY" },
    { name: "Авторский надзор", code: "AUT" },
  ]);
  s("cont_ref_contract_status", [
    { name: "Черновик", color: "#6b7280" },
    { name: "Активный", color: "#22c55e" },
    { name: "Завершён", color: "#3b82f6" },
    { name: "Расторгнут", color: "#ef4444" },
  ]);
  s("cont_ref_court", [
    { name: "Межрайонный суд г. Бишкек" },
    { name: "Первомайский районный суд" },
    { name: "Октябрьский районный суд" },
  ]);
  s("cont_ref_act_status", [
    { name: "Ожидает подписания", color: "#f59e0b" },
    { name: "Подписан", color: "#22c55e" },
    { name: "Отклонён", color: "#ef4444" },
  ]);

  // Исполнение
  s("exec_ref_stage_status", [
    { name: "Не начат", color: "#6b7280" },
    { name: "В работе", color: "#4f8cff" },
    { name: "На проверке", color: "#f59e0b" },
    { name: "Утверждён", color: "#22c55e" },
  ]);
  s("exec_ref_doc_type", [
    { name: "Чертёж", code: "DWG" },
    { name: "Пояснительная записка", code: "PZ" },
    { name: "Спецификация", code: "SPEC" },
    { name: "Ведомость", code: "VED" },
  ]);
  s("exec_ref_doc_status", [
    { name: "Черновик", color: "#6b7280" },
    { name: "На согласовании", color: "#f59e0b" },
    { name: "Утверждён", color: "#22c55e" },
    { name: "Отклонён", color: "#ef4444" },
  ]);
  s("exec_ref_doc_purpose", [
    { name: "Рабочая документация" },
    { name: "Проектная документация" },
    { name: "Эскизный проект" },
  ]);
  s("exec_ref_authority", [
    { name: "Бишкекглавархитектура" },
    { name: "Госстрой КР" },
    { name: "Госэкотехинспекция" },
  ]);

  // Финансы
  s("fin_ref_currency", [
    { name: "Сом", code: "KGS" },
    { name: "Доллар США", code: "USD" },
    { name: "Евро", code: "EUR" },
    { name: "Рубль", code: "RUB" },
  ]);
  s("fin_ref_schedule_item_type", [
    { name: "Аванс" },
    { name: "Промежуточный платёж" },
    { name: "Окончательный расчёт" },
  ]);
  s("fin_ref_amount_mode", [
    { name: "Фиксированная сумма" },
    { name: "Процент от контракта" },
  ]);
  s("fin_ref_invoice_status", [
    { name: "Выставлен", color: "#3b82f6" },
    { name: "Оплачен частично", color: "#f59e0b" },
    { name: "Оплачен", color: "#22c55e" },
    { name: "Просрочен", color: "#ef4444" },
  ]);
  s("fin_ref_payment_method", [
    { name: "Банковский перевод" },
    { name: "Наличные" },
    { name: "Электронный кошелёк" },
  ]);

  // Задачи
  s("task_ref_task_status", [
    { name: "Новая", color: "#3b82f6" },
    { name: "В работе", color: "#f59e0b" },
    { name: "На проверке", color: "#8b5cf6" },
    { name: "Выполнена", color: "#22c55e" },
    { name: "Отменена", color: "#6b7280" },
  ]);
  s("task_ref_task_priority", [
    { name: "Низкий", color: "#6b7280" },
    { name: "Средний", color: "#3b82f6" },
    { name: "Высокий", color: "#f59e0b" },
    { name: "Критичный", color: "#ef4444" },
  ]);
  s("task_ref_meeting_type", [
    { name: "Планёрка" },
    { name: "Согласование" },
    { name: "Презентация" },
  ]);

  // Уведомления
  s("ntf_ref_event", [
    { name: "Новая задача", code: "TASK_NEW" },
    { name: "Срок задачи", code: "TASK_DUE" },
    { name: "Новый платёж", code: "PAY_NEW" },
    { name: "Статус контракта", code: "CONT_STATUS" },
  ]);
  s("ntf_ref_channel", [
    { name: "В приложении", code: "APP" },
    { name: "Email", code: "EMAIL" },
    { name: "Telegram", code: "TG" },
  ]);
  s("ntf_ref_priority", [
    { name: "Низкий", color: "#6b7280" },
    { name: "Обычный", color: "#3b82f6" },
    { name: "Высокий", color: "#ef4444" },
  ]);

  // Файлы
  s("fs_ref_file_category", [
    { name: "Чертежи" },
    { name: "Фотографии" },
    { name: "Документы" },
    { name: "Презентации" },
  ]);

  return seed;
}

function loadStore(): RefStore {
  try {
    const raw = localStorage.getItem(STORAGE_KEY);
    if (raw) return JSON.parse(raw) as RefStore;
  } catch {
    /* ignore */
  }
  const seed = getSeedData();
  localStorage.setItem(STORAGE_KEY, JSON.stringify(seed));
  return seed;
}

function saveStore(store: RefStore) {
  localStorage.setItem(STORAGE_KEY, JSON.stringify(store));
}

function getNextId(items: IReferenceItem[]): number {
  return items.length === 0 ? 1 : Math.max(...items.map((i) => i.id)) + 1;
}

// ── Left Panel: Group Navigator ─────────────────────────────────────

interface GroupNavProps {
  counts: Record<string, number>;
  selectedTable: string;
  onSelect: (table: IReferenceTable) => void;
}

function GroupNav({ counts, selectedTable, onSelect }: GroupNavProps) {
  const { t } = useTranslation();
  const [expanded, setExpanded] = useState<Record<string, boolean>>(() => {
    const init: Record<string, boolean> = {};
    REFERENCE_GROUPS.forEach((g) => {
      init[g.label] = true;
    });
    return init;
  });

  const toggleGroup = (label: string) =>
    setExpanded((prev) => ({ ...prev, [label]: !prev[label] }));

  const totalTables = REFERENCE_GROUPS.reduce(
    (sum, g) => sum + g.tables.length,
    0
  );
  const totalRecords = Object.values(counts).reduce((s, c) => s + c, 0);

  return (
    <Box data-cy="ref-group-nav">
      <Typography
        variant="caption"
        color="text.secondary"
        sx={{ px: 2, py: 1, display: "block" }}
      >
        {t("refs.tablesCount", { tables: totalTables })} &middot; {t("refs.totalRecords", { records: totalRecords })}
      </Typography>

      <List disablePadding dense>
        {REFERENCE_GROUPS.map((group) => (
          <Box key={group.label}>
            <ListItemButton
              onClick={() => toggleGroup(group.label)}
              sx={{ py: 0.5 }}
              data-cy={`ref-group-${group.label}`}
            >
              {expanded[group.label] ? (
                <ChevronDown size={16} />
              ) : (
                <ChevronRight size={16} />
              )}
              <ListItemText
                primary={t(group.label)}
                primaryTypographyProps={{
                  variant: "body2",
                  fontWeight: 600,
                  sx: { ml: 0.5 },
                }}
              />
              <Chip
                label={group.tables.length}
                size="small"
                variant="outlined"
                sx={{ height: 20, fontSize: "0.7rem" }}
              />
            </ListItemButton>

            <Collapse in={expanded[group.label]}>
              <List disablePadding dense>
                {group.tables.map((table) => (
                  <ListItemButton
                    key={table.key}
                    selected={selectedTable === table.key}
                    onClick={() => onSelect(table)}
                    sx={{ pl: 4.5, py: 0.25 }}
                    data-cy={`ref-item-${table.key}`}
                  >
                    <ListItemText
                      primary={t(table.label)}
                      primaryTypographyProps={{ variant: "body2" }}
                    />
                    <Badge
                      badgeContent={counts[table.key] ?? 0}
                      color="primary"
                      max={999}
                      sx={{
                        "& .MuiBadge-badge": {
                          fontSize: "0.65rem",
                          minWidth: 18,
                          height: 18,
                        },
                      }}
                    />
                  </ListItemButton>
                ))}
              </List>
            </Collapse>
          </Box>
        ))}
      </List>
    </Box>
  );
}

// ── Inline Edit Cell ────────────────────────────────────────────────

interface InlineEditProps {
  value: string;
  onChange: (val: string) => void;
  disabled?: boolean;
  placeholder?: string;
  dataCy?: string;
}

function InlineEdit({
  value,
  onChange,
  disabled,
  placeholder,
  dataCy,
}: InlineEditProps) {
  const [editing, setEditing] = useState(false);
  const [draft, setDraft] = useState(value);

  useEffect(() => {
    setDraft(value);
  }, [value]);

  if (!editing) {
    return (
      <Typography
        variant="body2"
        onClick={() => !disabled && setEditing(true)}
        sx={{
          cursor: disabled ? "default" : "pointer",
          minHeight: 24,
          display: "flex",
          alignItems: "center",
          color: value ? "text.primary" : "text.disabled",
          "&:hover": disabled
            ? {}
            : { bgcolor: "action.hover", borderRadius: 1, px: 0.5, mx: -0.5 },
        }}
        data-cy={dataCy}
      >
        {value || placeholder || "—"}
      </Typography>
    );
  }

  return (
    <TextField
      autoFocus
      size="small"
      value={draft}
      onChange={(e) => setDraft(e.target.value)}
      onBlur={() => {
        setEditing(false);
        if (draft !== value) onChange(draft);
      }}
      onKeyDown={(e) => {
        if (e.key === "Enter") {
          setEditing(false);
          if (draft !== value) onChange(draft);
        }
        if (e.key === "Escape") {
          setEditing(false);
          setDraft(value);
        }
      }}
      variant="standard"
      sx={{ "& input": { py: 0.25, fontSize: "0.875rem" } }}
      data-cy={`${dataCy}-input`}
    />
  );
}

// ── Row Component ───────────────────────────────────────────────────

interface RowProps {
  item: IReferenceItem;
  index: number;
  total: number;
  hasColor: boolean;
  hasCode: boolean;
  onUpdate: (id: number, patch: Partial<IReferenceItem>) => void;
  onDelete: (id: number) => void;
  onReorder: (id: number, direction: "up" | "down") => void;
}

function RefRow({
  item,
  index,
  total,
  hasColor,
  hasCode,
  onUpdate,
  onDelete,
  onReorder,
}: RowProps) {
  const { t } = useTranslation();
  return (
    <Box
      sx={{
        display: "flex",
        alignItems: "center",
        gap: 1.5,
        px: 2,
        py: 0.75,
        borderBottom: "1px solid",
        borderColor: "divider",
        opacity: item.is_active ? 1 : 0.45,
        "&:hover": { bgcolor: "action.hover" },
      }}
      data-cy={`ref-row-${item.id}`}
    >
      {/* Sort order # */}
      <Typography
        variant="caption"
        color="text.secondary"
        sx={{ width: 28, textAlign: "center", flexShrink: 0 }}
      >
        {item.sort_order}
      </Typography>

      {/* Color */}
      {hasColor && (
        <Box sx={{ flexShrink: 0 }}>
          <ColorPicker
            value={item.color}
            onChange={(color) => onUpdate(item.id, { color })}
          />
        </Box>
      )}

      {/* Name */}
      <Box sx={{ flex: 2, minWidth: 120 }}>
        <InlineEdit
          value={item.name}
          onChange={(name) => onUpdate(item.id, { name })}
          dataCy={`ref-row-${item.id}-name`}
        />
      </Box>

      {/* Code */}
      {hasCode && (
        <Box sx={{ flex: 1, minWidth: 80 }}>
          <InlineEdit
            value={item.code ?? ""}
            onChange={(code) => onUpdate(item.id, { code: code || null })}
            placeholder={t("refs.colCode")}
            dataCy={`ref-row-${item.id}-code`}
          />
        </Box>
      )}

      {/* Active switch */}
      <Switch
        checked={item.is_active}
        size="small"
        onChange={(_, checked) => onUpdate(item.id, { is_active: checked })}
        data-cy={`ref-row-${item.id}-active`}
      />

      {/* Reorder buttons */}
      <Box sx={{ display: "flex", flexShrink: 0 }}>
        <Tooltip title={t("refs.tooltipUp")}>
          <span>
            <IconButton
              size="small"
              disabled={index === 0}
              onClick={() => onReorder(item.id, "up")}
              data-cy={`ref-row-${item.id}-up`}
            >
              <ArrowUp size={16} />
            </IconButton>
          </span>
        </Tooltip>
        <Tooltip title={t("refs.tooltipDown")}>
          <span>
            <IconButton
              size="small"
              disabled={index === total - 1}
              onClick={() => onReorder(item.id, "down")}
              data-cy={`ref-row-${item.id}-down`}
            >
              <ArrowDown size={16} />
            </IconButton>
          </span>
        </Tooltip>
      </Box>

      {/* Delete */}
      <Tooltip title={t("refs.tooltipDelete")}>
        <IconButton
          size="small"
          color="error"
          onClick={() => onDelete(item.id)}
          data-cy={`ref-row-${item.id}-delete`}
        >
          <Trash2 size={16} />
        </IconButton>
      </Tooltip>
    </Box>
  );
}

// ── Table Header ────────────────────────────────────────────────────

function TableHeader({
  hasColor,
  hasCode,
}: {
  hasColor: boolean;
  hasCode: boolean;
}) {
  const { t } = useTranslation();
  return (
    <Box
      sx={{
        display: "flex",
        alignItems: "center",
        gap: 1.5,
        px: 2,
        py: 1,
        borderBottom: "2px solid",
        borderColor: "divider",
        bgcolor: "action.hover",
      }}
    >
      <Typography
        variant="caption"
        fontWeight={600}
        sx={{ width: 28, textAlign: "center", flexShrink: 0 }}
      >
        {t("refs.colOrder")}
      </Typography>
      {hasColor && (
        <Typography
          variant="caption"
          fontWeight={600}
          sx={{ width: 36, flexShrink: 0 }}
        >
          {t("refs.colColor")}
        </Typography>
      )}
      <Typography
        variant="caption"
        fontWeight={600}
        sx={{ flex: 2, minWidth: 120 }}
      >
        {t("refs.colName")}
      </Typography>
      {hasCode && (
        <Typography
          variant="caption"
          fontWeight={600}
          sx={{ flex: 1, minWidth: 80 }}
        >
          {t("refs.colCode")}
        </Typography>
      )}
      <Typography variant="caption" fontWeight={600} sx={{ width: 52 }}>
        {t("refs.colActive")}
      </Typography>
      <Typography variant="caption" fontWeight={600} sx={{ width: 68 }}>
        {t("refs.colSort")}
      </Typography>
      <Typography variant="caption" fontWeight={600} sx={{ width: 40 }} />
    </Box>
  );
}

// ── Main Component ──────────────────────────────────────────────────

export function ReferenceList() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down("md"));

  const [selectedTable, setSelectedTable] = useState<IReferenceTable>(
    REFERENCE_GROUPS[2]!.tables[0]! // obj_ref_object_type by default
  );
  const [items, setItems] = useState<IReferenceItem[]>([]);
  const [loading, setLoading] = useState(false);
  const [search, setSearch] = useState("");
  const [counts, setCounts] = useState<Record<string, number>>({});

  // Persistent store ref (for DEV_MODE)
  const storeRef = useRef<RefStore | null>(null);

  function getStore(): RefStore {
    if (!storeRef.current) {
      storeRef.current = loadStore();
    }
    return storeRef.current;
  }

  function persistStore() {
    if (storeRef.current) saveStore(storeRef.current);
  }

  // ── Load counts ──────────────────────────────────────────────

  const loadAllCounts = useCallback(() => {
    if (DEV_MODE) {
      const store = getStore();
      const newCounts: Record<string, number> = {};
      const allTables = REFERENCE_GROUPS.flatMap((g) => g.tables);
      for (const t of allTables) {
        newCounts[t.key] = (store[t.key] ?? []).length;
      }
      setCounts(newCounts);
      return;
    }

    // Production: load from API
    async function fetchCounts() {
      const newCounts: Record<string, number> = {};
      const allTables = REFERENCE_GROUPS.flatMap((g) => g.tables);
      await Promise.all(
        allTables.map(async (table) => {
          try {
            const { data } = await axiosInstance.get(`/refs/${table.key}`);
            const arr: unknown[] = data.items ?? data;
            newCounts[table.key] = arr.length;
          } catch {
            newCounts[table.key] = 0;
          }
        })
      );
      setCounts(newCounts);
    }

    fetchCounts();
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  useEffect(() => {
    loadAllCounts();
  }, [loadAllCounts]);

  // ── Load items for selected table ────────────────────────────

  const loadItems = useCallback(async () => {
    if (!selectedTable) return;

    if (DEV_MODE) {
      const store = getStore();
      const arr = (store[selectedTable.key] ?? []).slice();
      arr.sort((a, b) => a.sort_order - b.sort_order);
      setItems(arr);
      setCounts((prev) => ({ ...prev, [selectedTable.key]: arr.length }));
      return;
    }

    try {
      setLoading(true);
      const { data } = await axiosInstance.get(`/refs/${selectedTable.key}`);
      const arr: IReferenceItem[] = data.items ?? data;
      arr.sort((a, b) => a.sort_order - b.sort_order);
      setItems(arr);
      setCounts((prev) => ({ ...prev, [selectedTable.key]: arr.length }));
    } catch {
      setItems([]);
    } finally {
      setLoading(false);
    }
  // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [selectedTable]);

  useEffect(() => {
    loadItems();
  }, [loadItems]);

  // ── Filtered items ──────────────────────────────────────────

  const filteredItems = useMemo(() => {
    if (!search.trim()) return items;
    const q = search.toLowerCase();
    return items.filter(
      (item) =>
        item.name.toLowerCase().includes(q) ||
        (item.code && item.code.toLowerCase().includes(q))
    );
  }, [items, search]);

  // ── CRUD operations ─────────────────────────────────────────

  const handleUpdate = (id: number, patch: Partial<IReferenceItem>) => {
    if (DEV_MODE) {
      const store = getStore();
      const tableItems = store[selectedTable.key] ?? [];
      store[selectedTable.key] = tableItems.map((it) =>
        it.id === id ? { ...it, ...patch } : it
      );
      persistStore();
      setItems((prev) =>
        prev.map((it) => (it.id === id ? { ...it, ...patch } : it))
      );
      return;
    }

    // Production
    axiosInstance
      .put(`/refs/${selectedTable.key}/${id}`, patch)
      .then(() => {
        setItems((prev) =>
          prev.map((it) => (it.id === id ? { ...it, ...patch } : it))
        );
      })
      .catch(() => loadItems());
  };

  const handleAdd = async () => {
    const maxOrder = items.reduce(
      (max, it) => Math.max(max, it.sort_order),
      0
    );

    if (DEV_MODE) {
      const store = getStore();
      const tableItems = store[selectedTable.key] ?? [];
      const newItem: IReferenceItem = {
        id: getNextId(tableItems),
        name: t("refs.newRecord"),
        code: null,
        color: null,
        sort_order: maxOrder + 10,
        is_active: true,
      };
      store[selectedTable.key] = [...tableItems, newItem];
      persistStore();
      setItems((prev) => [...prev, newItem]);
      setCounts((prev) => ({
        ...prev,
        [selectedTable.key]: (prev[selectedTable.key] ?? 0) + 1,
      }));
      return;
    }

    try {
      const { data } = await axiosInstance.post(`/refs/${selectedTable.key}`, {
        name: t("refs.newRecord"),
        sort_order: maxOrder + 10,
        is_active: true,
      });
      // Backend returns { id }, construct full item
      const newItem: IReferenceItem = {
        id: data.id,
        name: t("refs.newRecord"),
        code: null,
        color: null,
        sort_order: maxOrder + 10,
        is_active: true,
      };
      setItems((prev) => [...prev, newItem]);
      setCounts((prev) => ({
        ...prev,
        [selectedTable.key]: (prev[selectedTable.key] ?? 0) + 1,
      }));
    } catch {
      /* interceptor handles notification */
    }
  };

  const handleDelete = async (id: number) => {
    if (DEV_MODE) {
      const store = getStore();
      store[selectedTable.key] = (store[selectedTable.key] ?? []).filter(
        (it) => it.id !== id
      );
      persistStore();
      setItems((prev) => prev.filter((it) => it.id !== id));
      setCounts((prev) => ({
        ...prev,
        [selectedTable.key]: Math.max(
          (prev[selectedTable.key] ?? 1) - 1,
          0
        ),
      }));
      return;
    }

    try {
      await axiosInstance.delete(`/refs/${selectedTable.key}/${id}`);
      setItems((prev) => prev.filter((it) => it.id !== id));
      setCounts((prev) => ({
        ...prev,
        [selectedTable.key]: Math.max(
          (prev[selectedTable.key] ?? 1) - 1,
          0
        ),
      }));
    } catch {
      /* interceptor */
    }
  };

  const handleReorder = (id: number, direction: "up" | "down") => {
    const sorted = [...items].sort((a, b) => a.sort_order - b.sort_order);
    const idx = sorted.findIndex((it) => it.id === id);
    if (idx < 0) return;

    const swapIdx = direction === "up" ? idx - 1 : idx + 1;
    if (swapIdx < 0 || swapIdx >= sorted.length) return;

    const current = sorted[idx]!;
    const swap = sorted[swapIdx]!;

    const tmpOrder = current.sort_order;
    const newCurrentOrder = swap.sort_order;
    const newSwapOrder = tmpOrder === swap.sort_order ? tmpOrder + 1 : tmpOrder;

    if (DEV_MODE) {
      const store = getStore();
      store[selectedTable.key] = (store[selectedTable.key] ?? []).map((it) => {
        if (it.id === current.id) return { ...it, sort_order: newCurrentOrder };
        if (it.id === swap.id) return { ...it, sort_order: newSwapOrder };
        return it;
      });
      persistStore();
      setItems((prev) => {
        const next = prev.map((it) => {
          if (it.id === current.id)
            return { ...it, sort_order: newCurrentOrder };
          if (it.id === swap.id) return { ...it, sort_order: newSwapOrder };
          return it;
        });
        next.sort((a, b) => a.sort_order - b.sort_order);
        return next;
      });
      return;
    }

    Promise.all([
      axiosInstance.put(`/refs/${selectedTable.key}/${current.id}`, {
        sort_order: newCurrentOrder,
      }),
      axiosInstance.put(`/refs/${selectedTable.key}/${swap.id}`, {
        sort_order: newSwapOrder,
      }),
    ])
      .then(() => {
        setItems((prev) => {
          const next = prev.map((it) => {
            if (it.id === current.id)
              return { ...it, sort_order: newCurrentOrder };
            if (it.id === swap.id) return { ...it, sort_order: newSwapOrder };
            return it;
          });
          next.sort((a, b) => a.sort_order - b.sort_order);
          return next;
        });
      })
      .catch(() => loadItems());
  };

  const handleSelectTable = (table: IReferenceTable) => {
    setSelectedTable(table);
    setSearch("");
  };

  // ── Render ─────────────────────────────────────────────────────

  const leftPanel = (
    <Card
      sx={{
        width: isMobile ? "100%" : 240,
        minWidth: isMobile ? undefined : 240,
        flexShrink: 0,
        overflow: "auto",
        maxHeight: isMobile ? 300 : "calc(100vh - 180px)",
      }}
    >
      <GroupNav
        counts={counts}
        selectedTable={selectedTable.key}
        onSelect={handleSelectTable}
      />
    </Card>
  );

  const rightPanel = (
    <Box sx={{ flex: 1, minWidth: 0 }}>
      {/* Toolbar */}
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          gap: 1.5,
          mb: 2,
          flexWrap: "wrap",
        }}
      >
        <Typography variant="h6" sx={{ fontWeight: 600, mr: 1 }}>
          {t(selectedTable.label)}
        </Typography>
        <Chip
          label={t("refs.recordsCount", { count: filteredItems.length })}
          size="small"
          variant="outlined"
        />
        <Box sx={{ flex: 1 }} />
        <TextField
          placeholder={t("refs.searchPlaceholder")}
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          size="small"
          sx={{ minWidth: 200 }}
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <Search size={16} />
              </InputAdornment>
            ),
          }}
          data-cy="ref-search"
        />
        <Button
          variant="contained"
          size="small"
          startIcon={<Plus size={16} />}
          onClick={handleAdd}
          data-cy="ref-add-btn"
        >
          {t("refs.addBtn")}
        </Button>
      </Box>

      {/* Table */}
      <Card>
        <TableHeader
          hasColor={selectedTable.hasColor}
          hasCode={selectedTable.hasCode}
        />

        {loading ? (
          <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
            <CircularProgress size={32} />
          </Box>
        ) : filteredItems.length === 0 ? (
          <Box sx={{ textAlign: "center", py: 4 }}>
            <Typography color="text.secondary">{t("common.noRecords")}</Typography>
          </Box>
        ) : (
          filteredItems.map((item, index) => (
            <RefRow
              key={item.id}
              item={item}
              index={index}
              total={filteredItems.length}
              hasColor={selectedTable.hasColor}
              hasCode={selectedTable.hasCode}
              onUpdate={handleUpdate}
              onDelete={handleDelete}
              onReorder={handleReorder}
            />
          ))
        )}
      </Card>
    </Box>
  );

  return (
    <Box>
      {/* Breadcrumb */}
      <Breadcrumbs sx={{ mb: 2 }}>
        <Link
          underline="hover"
          color="inherit"
          sx={{ cursor: "pointer" }}
          onClick={() => navigate("/")}
        >
          {t("common.settings")}
        </Link>
        <Typography color="text.primary">{t("refs.breadcrumb")}</Typography>
      </Breadcrumbs>

      {/* Header */}
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          gap: 1.5,
          mb: 3,
        }}
      >
        <BookOpen size={24} />
        <Typography variant="h5" sx={{ fontWeight: 600 }}>
          {t("refs.title")}
        </Typography>
        <Chip
          label={`M11.F01 · ${t("common.phase")} 2`}
          size="small"
          variant="outlined"
          color="primary"
        />
      </Box>

      {/* Layout: sidebar + table */}
      <Box
        sx={{
          display: "flex",
          flexDirection: isMobile ? "column" : "row",
          gap: 2,
          alignItems: "flex-start",
        }}
        data-cy="ref-layout"
      >
        {leftPanel}
        {rightPanel}
      </Box>
    </Box>
  );
}
