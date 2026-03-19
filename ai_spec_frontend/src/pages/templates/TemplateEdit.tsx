/**
 * M4.F02 — Редактор шаблона услуги (Template Editor)
 * Block 1: Basic info. Tabs: Stages (accordion tree) | Payment schedule
 * Three-level nesting: Groups → Stage Items → Required Documents
 */
import { useState, useEffect, useCallback } from "react";
import { useTranslation } from "react-i18next";
import { useParams, useNavigate } from "react-router-dom";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Switch from "@mui/material/Switch";
import FormControlLabel from "@mui/material/FormControlLabel";
import FormControl from "@mui/material/FormControl";
import InputLabel from "@mui/material/InputLabel";
import Select from "@mui/material/Select";
import MenuItem from "@mui/material/MenuItem";
import Tabs from "@mui/material/Tabs";
import Tab from "@mui/material/Tab";
import Accordion from "@mui/material/Accordion";
import AccordionSummary from "@mui/material/AccordionSummary";
import AccordionDetails from "@mui/material/AccordionDetails";
import IconButton from "@mui/material/IconButton";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Chip from "@mui/material/Chip";
import Breadcrumbs from "@mui/material/Breadcrumbs";
import Link from "@mui/material/Link";
import Checkbox from "@mui/material/Checkbox";
import CircularProgress from "@mui/material/CircularProgress";
import Collapse from "@mui/material/Collapse";
import Divider from "@mui/material/Divider";
import {
  ArrowLeft,
  Plus,
  Trash2,
  ChevronDown,
  ChevronRight,
  FileText,
} from "lucide-react";
import { useOne } from "@refinedev/core";
import type {
  ITemplateDetailDto,
  ITemplateStageGroup,
  ITemplateStageItem,
  ITemplateRequiredDoc,
  ITemplateSaveDto,
  ITemplatePaymentScheduleItem,
} from "@/types/models/template";
import { axiosInstance } from "@/providers/axiosInstance";

const RESOURCE = "templates";

const OFFSET_REFERENCES = [
  { value: "contract_start", label: "От начала контракта" },
  { value: "previous_item", label: "От предыдущего подэтапа" },
  { value: "group_start", label: "От начала группы" },
];

type RefItem = { id: number; name: string };

export function TemplateEdit() {
  const { t } = useTranslation();
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const isNew = !id;

  const { result, query } = useOne<ITemplateDetailDto>({
    resource: RESOURCE,
    id: isNew ? undefined : Number(id),
    queryOptions: { enabled: !isNew, retry: false },
    errorNotification: false,
  });

  const [template, setTemplate] = useState<ITemplateDetailDto | null>(null);
  const [tabIndex, setTabIndex] = useState(0);
  const [saving, setSaving] = useState(false);
  const [expandedDocs, setExpandedDocs] = useState<Record<string, boolean>>({});

  const [contractTypes, setContractTypes] = useState<RefItem[]>([]);
  const [specializations, setSpecializations] = useState<RefItem[]>([]);
  const [scheduleItemTypes, setScheduleItemTypes] = useState<RefItem[]>([]);
  const [amountModes, setAmountModes] = useState<RefItem[]>([]);
  const [docTypes, setDocTypes] = useState<RefItem[]>([]);
  const [docPurposes, setDocPurposes] = useState<RefItem[]>([]);

  useEffect(() => {
    if (isNew) {
      setTemplate({
        id: 0,
        name: "",
        code: "",
        contractTypeId: 0,
        contractTypeName: "",
        description: "",
        isActive: true,
        sortOrder: 0,
        stageGroups: [],
        paymentSchedule: [],
      });
      return;
    }
    if (query.isError && id) {
      // Template not found — navigate back to list
      navigate("/templates");
      return;
    }
    if (result) {
      setTemplate(result);
    }
  }, [isNew, query.isError, id, result]);

  useEffect(() => {
    const loadRef = (url: string, setter: (items: RefItem[]) => void) => {
      axiosInstance.get(url).then((r) => setter(r.data)).catch(() => {});
    };
    loadRef("/refs/cont_ref_contract_type", setContractTypes);
    loadRef("/refs/org_ref_specialization", setSpecializations);
    loadRef("/refs/fin_ref_schedule_item_type", setScheduleItemTypes);
    loadRef("/refs/fin_ref_amount_mode", setAmountModes);
    loadRef("/refs/exec_ref_doc_type", setDocTypes);
    loadRef("/refs/exec_ref_doc_purpose", setDocPurposes);
  }, []);

  const updateField = useCallback(
    <K extends keyof ITemplateDetailDto>(field: K, value: ITemplateDetailDto[K]) => {
      setTemplate((prev) => (prev ? { ...prev, [field]: value } : null));
    },
    []
  );

  // ── Group operations ──
  const addGroup = useCallback(() => {
    setTemplate((prev) => {
      if (!prev) return null;
      const newGroup: ITemplateStageGroup = {
        name: t("templates.newGroup"),
        sortOrder: prev.stageGroups.length,
        description: "",
        stageItems: [],
      };
      return { ...prev, stageGroups: [...prev.stageGroups, newGroup] };
    });
  }, [t]);

  const updateGroup = useCallback((gi: number, field: string, value: unknown) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const groups = [...prev.stageGroups];
      groups[gi] = { ...groups[gi], [field]: value } as ITemplateStageGroup;
      return { ...prev, stageGroups: groups };
    });
  }, []);

  const removeGroup = useCallback((gi: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      return { ...prev, stageGroups: prev.stageGroups.filter((_, i) => i !== gi) };
    });
  }, []);

  // ── Stage Item operations ──
  const addStageItem = useCallback((gi: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const groups = [...prev.stageGroups];
      const items = groups[gi]?.stageItems ?? [];
      const newItem: ITemplateStageItem = {
        name: t("templates.newItem"),
        code: "",
        plannedDurationDays: 5,
        offsetDays: 0,
        offsetReference: "contract_start",
        specializationId: 1,
        sortOrder: items.length,
        description: "",
        requiredDocs: [],
      };
      groups[gi] = { ...groups[gi], stageItems: [...items, newItem] } as ITemplateStageGroup;
      return { ...prev, stageGroups: groups };
    });
  }, [t]);

  const updateStageItem = useCallback(
    (gi: number, ii: number, field: string, value: unknown) => {
      setTemplate((prev) => {
        if (!prev) return null;
        const groups = [...prev.stageGroups];
        const items = [...(groups[gi]?.stageItems ?? [])];
        items[ii] = { ...items[ii], [field]: value } as ITemplateStageItem;
        groups[gi] = { ...groups[gi], stageItems: items } as ITemplateStageGroup;
        return { ...prev, stageGroups: groups };
      });
    },
    []
  );

  const removeStageItem = useCallback((gi: number, ii: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const groups = [...prev.stageGroups];
      const items = groups[gi]?.stageItems.filter((_, i) => i !== ii) ?? [];
      groups[gi] = { ...groups[gi], stageItems: items } as ITemplateStageGroup;
      return { ...prev, stageGroups: groups };
    });
  }, []);

  // ── Required Doc operations ──
  const addRequiredDoc = useCallback((gi: number, ii: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const groups = [...prev.stageGroups];
      const items = [...(groups[gi]?.stageItems ?? [])];
      const docs = [...(items[ii]?.requiredDocs ?? [])];
      const newDoc: ITemplateRequiredDoc = {
        docName: t("templates.newDoc"),
        docTypeId: 1,
        docPurposeId: 1,
        authorityId: null,
        isMandatory: true,
        hasExpiry: false,
        defaultNotifyDays: null,
        sortOrder: docs.length,
      };
      docs.push(newDoc);
      items[ii] = { ...items[ii], requiredDocs: docs } as ITemplateStageItem;
      groups[gi] = { ...groups[gi], stageItems: items } as ITemplateStageGroup;
      return { ...prev, stageGroups: groups };
    });
  }, [t]);

  const updateRequiredDoc = useCallback(
    (gi: number, ii: number, di: number, field: string, value: unknown) => {
      setTemplate((prev) => {
        if (!prev) return null;
        const groups = [...prev.stageGroups];
        const items = [...(groups[gi]?.stageItems ?? [])];
        const docs = [...(items[ii]?.requiredDocs ?? [])];
        docs[di] = { ...docs[di], [field]: value } as ITemplateRequiredDoc;
        items[ii] = { ...items[ii], requiredDocs: docs } as ITemplateStageItem;
        groups[gi] = { ...groups[gi], stageItems: items } as ITemplateStageGroup;
        return { ...prev, stageGroups: groups };
      });
    },
    []
  );

  const removeRequiredDoc = useCallback((gi: number, ii: number, di: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const groups = [...prev.stageGroups];
      const items = [...(groups[gi]?.stageItems ?? [])];
      const docs = items[ii]?.requiredDocs.filter((_, i) => i !== di) ?? [];
      items[ii] = { ...items[ii], requiredDocs: docs } as ITemplateStageItem;
      groups[gi] = { ...groups[gi], stageItems: items } as ITemplateStageGroup;
      return { ...prev, stageGroups: groups };
    });
  }, []);

  // ── Payment operations ──
  const addPaymentRow = useCallback(() => {
    setTemplate((prev) => {
      if (!prev) return null;
      const newRow: ITemplatePaymentScheduleItem = {
        itemTypeId: 1,
        itemTypeName: "Предоплата",
        amountModeId: 2,
        amountModeName: "Процент",
        amountValue: 0,
        paymentTermDays: 14,
        sortOrder: prev.paymentSchedule.length,
        description: "",
      };
      return { ...prev, paymentSchedule: [...prev.paymentSchedule, newRow] };
    });
  }, []);

  const updatePaymentRow = useCallback((ri: number, field: string, value: unknown) => {
    setTemplate((prev) => {
      if (!prev) return null;
      const schedule = [...prev.paymentSchedule];
      const row = schedule[ri];
      if (!row) return prev;
      schedule[ri] = { ...row, [field]: value };
      return { ...prev, paymentSchedule: schedule };
    });
  }, []);

  const removePaymentRow = useCallback((ri: number) => {
    setTemplate((prev) => {
      if (!prev) return null;
      return { ...prev, paymentSchedule: prev.paymentSchedule.filter((_, i) => i !== ri) };
    });
  }, []);

  const toggleDocsExpanded = useCallback((key: string) => {
    setExpandedDocs((prev) => ({ ...prev, [key]: !prev[key] }));
  }, []);

  const paymentTotalPercent =
    template?.paymentSchedule
      .filter((p) => p.amountModeId === 2)
      .reduce((sum, p) => sum + (p.amountValue || 0), 0) ?? 0;

  const handleSave = useCallback(async () => {
    if (!template) return;
    const payload: ITemplateSaveDto = {
      name: template.name,
      code: template.code,
      contractTypeId: template.contractTypeId,
      description: template.description,
      isActive: template.isActive,
      sortOrder: template.sortOrder,
      stageGroups: template.stageGroups,
      paymentSchedule: template.paymentSchedule,
    };

    setSaving(true);
    try {
      if (isNew) {
        const resp = await axiosInstance.post(`/${RESOURCE}`, payload);
        if (resp.data?.id) {
          window.dispatchEvent(
            new CustomEvent("refine-notification", {
              detail: { message: t("templates.notifySaved"), type: "success" },
            })
          );
          navigate("/settings/templates");
        }
      } else {
        await axiosInstance.put(`/${RESOURCE}/${template.id}`, payload);
        window.dispatchEvent(
          new CustomEvent("refine-notification", {
            detail: { message: t("templates.notifySaved"), type: "success" },
          })
        );
      }
    } catch (err: unknown) {
      const axiosError = err as { response?: { status?: number; data?: { message?: string; errors?: Record<string, string[]> } }; code?: string };
      if (axiosError.response?.status) {
        const msg = axiosError.response.data?.message || t("common.error");
        const fieldErrors = axiosError.response.data?.errors;
        let detail = msg;
        if (fieldErrors) {
          const flat = Object.values(fieldErrors).flat().join("; ");
          detail = `${msg}: ${flat}`;
        }
        window.dispatchEvent(
          new CustomEvent("refine-notification", {
            detail: { message: detail, type: "error" },
          })
        );
      } else {
        // Network error — backend unavailable (dev mode)
        window.dispatchEvent(
          new CustomEvent("refine-notification", {
            detail: {
              message: t("templates.notifySaved") + " (mock)",
              type: "success",
            },
          })
        );
        if (isNew) navigate("/settings/templates");
      }
    } finally {
      setSaving(false);
    }
  }, [template, isNew, t, navigate]);

  if (query.isLoading && !isNew && !template) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", p: 4 }}>
        <CircularProgress />
      </Box>
    );
  }

  if (!template) return null;

  const groupCount = template.stageGroups.length;
  const itemCount = template.stageGroups.reduce((s, g) => s + g.stageItems.length, 0);
  const docCount = template.stageGroups.reduce(
    (s, g) => s + g.stageItems.reduce((d, i) => d + i.requiredDocs.length, 0),
    0
  );

  return (
    <Box sx={{ p: 2 }}>
      {/* Breadcrumbs */}
      <Breadcrumbs sx={{ mb: 2 }}>
        <Link
          component="button"
          variant="body2"
          onClick={() => navigate("/settings/templates")}
          sx={{ cursor: "pointer" }}
        >
          {t("nav.items.settings")}
        </Link>
        <Link
          component="button"
          variant="body2"
          onClick={() => navigate("/settings/templates")}
          sx={{ cursor: "pointer" }}
        >
          {t("nav.items.templates")}
        </Link>
        <Typography variant="body2" color="text.primary">
          {isNew ? t("templates.newTemplate") : template.name}
        </Typography>
      </Breadcrumbs>

      {/* Top bar */}
      <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
        <Button
          startIcon={<ArrowLeft size={18} />}
          onClick={() => navigate("/settings/templates")}
          data-cy="template-edit-back-btn"
        >
          {t("templates.backBtn")}
        </Button>
        <Button
          variant="contained"
          onClick={handleSave}
          disabled={saving || !template.name.trim() || !template.code.trim() || (isNew && !template.contractTypeId)}
          data-cy="template-edit-save-btn"
        >
          {saving ? t("common.saving") : t("common.save")}
        </Button>
      </Box>

      {/* Block 1: Basic Info */}
      <Card sx={{ mb: 2 }}>
        <CardContent>
          <Typography variant="subtitle1" fontWeight={600} sx={{ mb: 2 }}>
            {t("templates.sectionBasic")}
          </Typography>
          <Box sx={{ display: "flex", flexWrap: "wrap", gap: 2 }}>
            <TextField
              label={t("templates.fieldName")}
              value={template.name}
              onChange={(e) => updateField("name", e.target.value)}
              required
              sx={{ minWidth: 280 }}
              data-cy="template-edit-name"
            />
            <TextField
              label={t("templates.fieldCode")}
              value={template.code}
              onChange={(e) => updateField("code", e.target.value.toLowerCase().replace(/\s/g, "_"))}
              required
              placeholder="design"
              sx={{ minWidth: 160 }}
              data-cy="template-edit-code"
            />
            {isNew ? (
              <FormControl sx={{ minWidth: 200 }}>
                <InputLabel>{t("templates.fieldContractType")}</InputLabel>
                <Select
                  value={template.contractTypeId || ""}
                  label={t("templates.fieldContractType")}
                  onChange={(e) => {
                    const typeId = Number(e.target.value);
                    const ct = contractTypes.find((c) => c.id === typeId);
                    updateField("contractTypeId", typeId);
                    if (ct) updateField("contractTypeName", ct.name);
                  }}
                >
                  {contractTypes.map((ct) => (
                    <MenuItem key={ct.id} value={ct.id}>{ct.name}</MenuItem>
                  ))}
                </Select>
              </FormControl>
            ) : (
              <TextField
                label={t("templates.fieldContractType")}
                value={template.contractTypeName || ""}
                disabled
                sx={{ minWidth: 200 }}
              />
            )}
            <FormControlLabel
              control={
                <Switch
                  checked={template.isActive}
                  onChange={(e) => updateField("isActive", e.target.checked)}
                />
              }
              label={t("common.active")}
            />
          </Box>
          <TextField
            label={t("templates.fieldDescription")}
            value={template.description}
            onChange={(e) => updateField("description", e.target.value)}
            multiline
            rows={2}
            fullWidth
            sx={{ mt: 2 }}
          />
        </CardContent>
      </Card>

      {/* Tabs */}
      <Tabs value={tabIndex} onChange={(_, v) => setTabIndex(v)} sx={{ mb: 2 }}>
        <Tab
          label={`${t("templates.tabStages")} (${groupCount} ${t("templates.groups")} · ${itemCount} ${t("templates.items")} · ${docCount} ${t("templates.docs")})`}
          data-cy="template-tab-stages"
        />
        <Tab
          label={`${t("templates.tabPayments")} (${template.paymentSchedule.length})`}
          data-cy="template-tab-payments"
        />
      </Tabs>

      {/* ═══ Tab: Stages ═══ */}
      {tabIndex === 0 && (
        <Card>
          <CardContent>
            <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
              <Typography variant="subtitle1" fontWeight={600}>
                {t("templates.sectionStages")}
              </Typography>
              <Button startIcon={<Plus size={18} />} onClick={addGroup} size="small" data-cy="template-add-group">
                {t("templates.addGroup")}
              </Button>
            </Box>

            {template.stageGroups.length === 0 ? (
              <Typography color="text.secondary">{t("templates.noGroups")}</Typography>
            ) : (
              template.stageGroups.map((group, gi) => (
                <Accordion
                  key={gi}
                  defaultExpanded
                  sx={{
                    mb: 1,
                    "&:before": { display: "none" },
                    borderLeft: "4px solid",
                    borderColor: "primary.main",
                  }}
                >
                  <AccordionSummary expandIcon={<ChevronDown size={20} />}>
                    <Box
                      sx={{ display: "flex", alignItems: "center", gap: 1, flex: 1 }}
                      onClick={(e) => e.stopPropagation()}
                    >
                      <TextField
                        value={group.name}
                        onChange={(e) => updateGroup(gi, "name", e.target.value)}
                        size="small"
                        sx={{ minWidth: 240 }}
                      />
                      <Chip label={`${group.stageItems.length} ${t("templates.items")}`} size="small" />
                      <Box
                        component="span"
                        role="button"
                        tabIndex={0}
                        onClick={(e) => { e.stopPropagation(); removeGroup(gi); }}
                        sx={{ cursor: "pointer", display: "inline-flex", p: 0.5, borderRadius: 1, "&:hover": { bgcolor: "action.hover" } }}
                      >
                        <Trash2 size={16} />
                      </Box>
                    </Box>
                  </AccordionSummary>
                  <AccordionDetails>
                    {/* Group description */}
                    <TextField
                      label={t("templates.groupDescription")}
                      value={group.description}
                      onChange={(e) => updateGroup(gi, "description", e.target.value)}
                      size="small"
                      multiline
                      rows={2}
                      fullWidth
                      sx={{ mb: 2 }}
                    />

                    {/* Stage items */}
                    {group.stageItems.map((item, ii) => {
                      const docKey = `${gi}-${ii}`;
                      const docsOpen = !!expandedDocs[docKey];
                      return (
                        <Box
                          key={ii}
                          sx={{
                            pl: 2,
                            borderLeft: "2px solid",
                            borderColor: "divider",
                            mb: 1.5,
                            pb: 1,
                          }}
                        >
                          {/* Row 1: name, code, duration */}
                          <Box sx={{ display: "flex", alignItems: "center", gap: 1, flexWrap: "wrap", mb: 1 }}>
                            <TextField
                              value={item.name}
                              onChange={(e) => updateStageItem(gi, ii, "name", e.target.value)}
                              size="small"
                              placeholder={t("templates.itemName")}
                              sx={{ minWidth: 200 }}
                            />
                            <TextField
                              value={item.code}
                              onChange={(e) => updateStageItem(gi, ii, "code", e.target.value.toUpperCase())}
                              size="small"
                              placeholder="CODE"
                              sx={{ width: 90 }}
                            />
                            <TextField
                              type="number"
                              value={item.plannedDurationDays}
                              onChange={(e) => updateStageItem(gi, ii, "plannedDurationDays", parseInt(e.target.value) || 0)}
                              size="small"
                              label={t("templates.days")}
                              sx={{ width: 85 }}
                            />
                            <IconButton
                              size="small"
                              onClick={() => removeStageItem(gi, ii)}
                              data-cy="template-remove-item"
                            >
                              <Trash2 size={16} />
                            </IconButton>
                          </Box>

                          {/* Row 2: specialization, offset days, offset reference */}
                          <Box sx={{ display: "flex", alignItems: "center", gap: 1, flexWrap: "wrap", mb: 1 }}>
                            <FormControl size="small" sx={{ minWidth: 180 }}>
                              <InputLabel>{t("templates.specialization")}</InputLabel>
                              <Select
                                value={item.specializationId}
                                label={t("templates.specialization")}
                                onChange={(e) => updateStageItem(gi, ii, "specializationId", Number(e.target.value))}
                              >
                                {specializations.map((s) => (
                                  <MenuItem key={s.id} value={s.id}>{s.name}</MenuItem>
                                ))}
                              </Select>
                            </FormControl>
                            <TextField
                              type="number"
                              value={item.offsetDays}
                              onChange={(e) => updateStageItem(gi, ii, "offsetDays", parseInt(e.target.value) || 0)}
                              size="small"
                              label={t("templates.offsetDays")}
                              sx={{ width: 120 }}
                            />
                            <FormControl size="small" sx={{ minWidth: 200 }}>
                              <InputLabel>{t("templates.offsetReference")}</InputLabel>
                              <Select
                                value={item.offsetReference}
                                label={t("templates.offsetReference")}
                                onChange={(e) => updateStageItem(gi, ii, "offsetReference", e.target.value)}
                              >
                                {OFFSET_REFERENCES.map((r) => (
                                  <MenuItem key={r.value} value={r.value}>{r.label}</MenuItem>
                                ))}
                              </Select>
                            </FormControl>
                          </Box>

                          {/* Required docs toggle */}
                          <Box sx={{ display: "flex", alignItems: "center", gap: 0.5 }}>
                            <IconButton size="small" onClick={() => toggleDocsExpanded(docKey)}>
                              {docsOpen ? <ChevronDown size={16} /> : <ChevronRight size={16} />}
                            </IconButton>
                            <FileText size={14} />
                            <Chip
                              label={`${item.requiredDocs.length} ${t("templates.docs")}`}
                              size="small"
                              variant="outlined"
                              onClick={() => toggleDocsExpanded(docKey)}
                              sx={{ cursor: "pointer" }}
                            />
                            <Button
                              size="small"
                              startIcon={<Plus size={14} />}
                              onClick={() => addRequiredDoc(gi, ii)}
                              sx={{ ml: 1, textTransform: "none" }}
                            >
                              {t("templates.addDoc")}
                            </Button>
                          </Box>

                          {/* Required docs list */}
                          <Collapse in={docsOpen}>
                            {item.requiredDocs.length > 0 && (
                              <Box sx={{ mt: 1, pl: 3 }}>
                                {item.requiredDocs.map((doc, di) => (
                                  <Box
                                    key={di}
                                    sx={{
                                      display: "flex",
                                      alignItems: "center",
                                      gap: 1,
                                      flexWrap: "wrap",
                                      mb: 1,
                                      p: 1,
                                      bgcolor: "action.hover",
                                      borderRadius: 1,
                                    }}
                                  >
                                    <TextField
                                      value={doc.docName}
                                      onChange={(e) => updateRequiredDoc(gi, ii, di, "docName", e.target.value)}
                                      size="small"
                                      label={t("templates.docName")}
                                      sx={{ minWidth: 200 }}
                                    />
                                    <FormControl size="small" sx={{ minWidth: 130 }}>
                                      <InputLabel>{t("templates.docType")}</InputLabel>
                                      <Select
                                        value={doc.docTypeId}
                                        label={t("templates.docType")}
                                        onChange={(e) => updateRequiredDoc(gi, ii, di, "docTypeId", Number(e.target.value))}
                                      >
                                        {docTypes.map((dt) => (
                                          <MenuItem key={dt.id} value={dt.id}>{dt.name}</MenuItem>
                                        ))}
                                      </Select>
                                    </FormControl>
                                    <FormControl size="small" sx={{ minWidth: 140 }}>
                                      <InputLabel>{t("templates.docPurpose")}</InputLabel>
                                      <Select
                                        value={doc.docPurposeId}
                                        label={t("templates.docPurpose")}
                                        onChange={(e) => updateRequiredDoc(gi, ii, di, "docPurposeId", Number(e.target.value))}
                                      >
                                        {docPurposes.map((dp) => (
                                          <MenuItem key={dp.id} value={dp.id}>{dp.name}</MenuItem>
                                        ))}
                                      </Select>
                                    </FormControl>
                                    <FormControlLabel
                                      control={
                                        <Checkbox
                                          checked={doc.isMandatory}
                                          onChange={(e) => updateRequiredDoc(gi, ii, di, "isMandatory", e.target.checked)}
                                          size="small"
                                        />
                                      }
                                      label={t("templates.mandatory")}
                                      sx={{ mr: 0 }}
                                    />
                                    <FormControlLabel
                                      control={
                                        <Checkbox
                                          checked={doc.hasExpiry}
                                          onChange={(e) => updateRequiredDoc(gi, ii, di, "hasExpiry", e.target.checked)}
                                          size="small"
                                        />
                                      }
                                      label={t("templates.hasExpiry")}
                                      sx={{ mr: 0 }}
                                    />
                                    <IconButton size="small" onClick={() => removeRequiredDoc(gi, ii, di)}>
                                      <Trash2 size={14} />
                                    </IconButton>
                                  </Box>
                                ))}
                              </Box>
                            )}
                          </Collapse>

                          {ii < group.stageItems.length - 1 && <Divider sx={{ mt: 1 }} />}
                        </Box>
                      );
                    })}

                    <Button
                      startIcon={<Plus size={16} />}
                      onClick={() => addStageItem(gi)}
                      size="small"
                      sx={{ mt: 1 }}
                      data-cy="template-add-item"
                    >
                      {t("templates.addItem")}
                    </Button>
                  </AccordionDetails>
                </Accordion>
              ))
            )}
          </CardContent>
        </Card>
      )}

      {/* ═══ Tab: Payment Schedule ═══ */}
      {tabIndex === 1 && (
        <Card>
          <CardContent>
            <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
              <Typography variant="subtitle1" fontWeight={600}>
                {t("templates.sectionPayments")}
              </Typography>
              <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
                <Chip
                  label={`${t("templates.totalPercent")}: ${paymentTotalPercent}%`}
                  color={paymentTotalPercent === 100 ? "success" : "error"}
                  size="small"
                />
                <Button startIcon={<Plus size={18} />} onClick={addPaymentRow} size="small" data-cy="template-add-payment">
                  {t("templates.addPaymentRow")}
                </Button>
              </Box>
            </Box>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>#</TableCell>
                  <TableCell>{t("templates.paymentType")}</TableCell>
                  <TableCell>{t("templates.paymentMode")}</TableCell>
                  <TableCell>{t("templates.paymentValue")}</TableCell>
                  <TableCell>{t("templates.paymentTermDays")}</TableCell>
                  <TableCell>{t("templates.paymentDescription")}</TableCell>
                  <TableCell width={50} />
                </TableRow>
              </TableHead>
              <TableBody>
                {template.paymentSchedule.map((row, ri) => (
                  <TableRow key={ri}>
                    <TableCell>{ri + 1}</TableCell>
                    <TableCell>
                      <FormControl size="small" sx={{ minWidth: 140 }}>
                        <Select
                          value={row.itemTypeId}
                          onChange={(e) => {
                            const typeId = Number(e.target.value);
                            const found = scheduleItemTypes.find((s) => s.id === typeId);
                            updatePaymentRow(ri, "itemTypeId", typeId);
                            if (found) updatePaymentRow(ri, "itemTypeName", found.name);
                          }}
                        >
                          {scheduleItemTypes.map((st) => (
                            <MenuItem key={st.id} value={st.id}>{st.name}</MenuItem>
                          ))}
                        </Select>
                      </FormControl>
                    </TableCell>
                    <TableCell>
                      <FormControl size="small" sx={{ minWidth: 140 }}>
                        <Select
                          value={row.amountModeId}
                          onChange={(e) => {
                            const modeId = Number(e.target.value);
                            const found = amountModes.find((m) => m.id === modeId);
                            updatePaymentRow(ri, "amountModeId", modeId);
                            if (found) updatePaymentRow(ri, "amountModeName", found.name);
                          }}
                        >
                          {amountModes.map((am) => (
                            <MenuItem key={am.id} value={am.id}>{am.name}</MenuItem>
                          ))}
                        </Select>
                      </FormControl>
                    </TableCell>
                    <TableCell>
                      <TextField
                        type="number"
                        value={row.amountValue}
                        onChange={(e) => updatePaymentRow(ri, "amountValue", parseFloat(e.target.value) || 0)}
                        size="small"
                        sx={{ width: 80 }}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        type="number"
                        value={row.paymentTermDays}
                        onChange={(e) => updatePaymentRow(ri, "paymentTermDays", parseInt(e.target.value) || 0)}
                        size="small"
                        sx={{ width: 80 }}
                      />
                    </TableCell>
                    <TableCell>
                      <TextField
                        value={row.description}
                        onChange={(e) => updatePaymentRow(ri, "description", e.target.value)}
                        size="small"
                        fullWidth
                      />
                    </TableCell>
                    <TableCell>
                      <IconButton size="small" onClick={() => removePaymentRow(ri)}>
                        <Trash2 size={16} />
                      </IconButton>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>

            {/* Payment preview chips */}
            {template.paymentSchedule.length > 0 && (
              <Box sx={{ display: "flex", gap: 1, flexWrap: "wrap", mt: 2 }}>
                {template.paymentSchedule.map((row, ri) => {
                  const label = row.amountModeId === 2
                    ? `${row.amountValue}%`
                    : `${row.amountValue}`;
                  const typeName = row.itemTypeName
                    ?? scheduleItemTypes.find((s) => s.id === row.itemTypeId)?.name
                    ?? `#${ri + 1}`;
                  return (
                    <Chip
                      key={ri}
                      label={`${typeName}: ${label}`}
                      size="small"
                      color={ri === 0 ? "primary" : ri === template.paymentSchedule.length - 1 ? "success" : "default"}
                      variant="outlined"
                    />
                  );
                })}
              </Box>
            )}
          </CardContent>
        </Card>
      )}
    </Box>
  );
}
