/**
 * M2.F02 — Organization Counterparty Modal (Карточка организации-контрагента)
 * Three tabs: Данные / Банк. счета / Связи.
 * Reusable: mode "standalone" (from list) or "inline" (from contract wizard).
 */
import { useState, useEffect } from "react";
import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import DialogActions from "@mui/material/DialogActions";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Grid from "@mui/material/Grid";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import Tabs from "@mui/material/Tabs";
import Tab from "@mui/material/Tab";
import Chip from "@mui/material/Chip";
import FormControl from "@mui/material/FormControl";
import InputLabel from "@mui/material/InputLabel";
import Select from "@mui/material/Select";
import MenuItem from "@mui/material/MenuItem";
import Switch from "@mui/material/Switch";
import FormControlLabel from "@mui/material/FormControlLabel";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import IconButton from "@mui/material/IconButton";
import Divider from "@mui/material/Divider";
import CircularProgress from "@mui/material/CircularProgress";
import {
  Close as CloseIcon,
  Add as AddIcon,
  Delete as DeleteIcon,
  Save as SaveIcon,
} from "@mui/icons-material";
import { axiosInstance } from "@/providers/axiosInstance";
import type {
  ICptyOrgDetailDto,
  ICptyBankAccountSaveDto,
  ILegalFormRef,
  ICurrencyRef,
} from "@/types/models/counterparty";

// ── TabPanel ─────────────────────────────────────────────────────────────────

function TabPanel({ children, value, index }: { children: React.ReactNode; value: number; index: number }) {
  return (
    <Box role="tabpanel" hidden={value !== index} sx={{ pt: 2 }}>
      {value === index && children}
    </Box>
  );
}

// ── Form state ───────────────────────────────────────────────────────────────

interface OrgFormState {
  name: string;
  shortName: string;
  legalFormId: number | "";
  address: string;
  inn: string;
  okpo: string;
  directorName: string;
  phone: string;
  email: string;
  isActive: boolean;
}

function emptyForm(): OrgFormState {
  return {
    name: "", shortName: "", legalFormId: "",
    address: "", inn: "", okpo: "",
    directorName: "", phone: "", email: "",
    isActive: true,
  };
}

// ── Props ────────────────────────────────────────────────────────────────────

interface OrgModalProps {
  open: boolean;
  orgId?: number;
  onClose: () => void;
  onSaved?: (org?: ICptyOrgDetailDto) => void;
  mode?: "standalone" | "inline";
}

// ── Component ────────────────────────────────────────────────────────────────

export function OrgModal({ open, orgId, onClose, onSaved }: OrgModalProps) {
  const isNew = !orgId;
  const [tabIndex, setTabIndex] = useState(0);
  const [form, setForm] = useState<OrgFormState>(emptyForm());
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [bankAccounts, setBankAccounts] = useState<ICptyBankAccountSaveDto[]>([]);
  const [legalForms, setLegalForms] = useState<ILegalFormRef[]>([]);
  const [currencies, setCurrencies] = useState<ICurrencyRef[]>([]);
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  // ── Load ref data ───────────────────────────────────────────────────────────

  useEffect(() => {
    if (!open) return;
    Promise.all([
      axiosInstance.get<ILegalFormRef[]>("/refs/org_ref_legal_form"),
      axiosInstance.get<ICurrencyRef[]>("/refs/fin_ref_currency"),
    ]).then(([lfRes, curRes]) => {
      setLegalForms(lfRes.data as ILegalFormRef[]);
      setCurrencies(curRes.data as ICurrencyRef[]);
    }).catch(() => { /* keep empty arrays */ });
  }, [open]);

  // ── Load org data (edit mode) ───────────────────────────────────────────────

  useEffect(() => {
    if (!open) {
      // Reset on close
      setForm(emptyForm());
      setBankAccounts([]);
      setErrors({});
      setTabIndex(0);
      return;
    }

    if (!orgId) {
      setForm(emptyForm());
      setBankAccounts([]);
      setErrors({});
      setTabIndex(0);
      return;
    }

    setLoading(true);
    axiosInstance.get<ICptyOrgDetailDto>(`/counterparties/orgs/${orgId}`)
      .then((res) => {
        const org = res.data;
        setForm({
          name: org.name,
          shortName: org.shortName,
          legalFormId: org.legalFormId,
          address: org.address,
          inn: org.inn,
          okpo: org.okpo ?? "",
          directorName: org.directorName,
          phone: org.phone,
          email: org.email,
          isActive: org.isActive,
        });
        setBankAccounts(
          org.bankAccounts.map((ba) => ({
            id: ba.id,
            bankName: ba.bankName,
            bankAccount: ba.bankAccount,
            bik: ba.bik,
            currencyId: ba.currencyId,
            isPrimary: ba.isPrimary,
            isActive: ba.isActive,
          }))
        );
      })
      .catch(() => {
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Ошибка загрузки организации", type: "error" },
        }));
      })
      .finally(() => setLoading(false));
  }, [open, orgId]);

  // ── Form helpers ────────────────────────────────────────────────────────────

  const setField = (field: keyof OrgFormState, value: unknown) => {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => { const n = { ...prev }; delete n[field]; return n; });
  };

  // ── Bank account helpers ────────────────────────────────────────────────────

  const addBankAccount = () => {
    setBankAccounts((prev) => [
      ...prev,
      {
        id: null,
        bankName: "", bankAccount: "", bik: "",
        currencyId: currencies[0]?.id ?? 1,
        isPrimary: prev.length === 0,
        isActive: true,
      },
    ]);
  };

  const updateBankAccount = (idx: number, field: keyof ICptyBankAccountSaveDto, value: unknown) => {
    setBankAccounts((prev) => prev.map((ba, i) => i === idx ? { ...ba, [field]: value } : ba));
  };

  const setPrimary = (clickedIdx: number) => {
    setBankAccounts((prev) => prev.map((ba, i) => ({ ...ba, isPrimary: i === clickedIdx })));
  };

  const removeBankAccount = (idx: number) => {
    setBankAccounts((prev) => {
      const newList = prev.filter((_, i) => i !== idx);
      if (prev[idx]?.isPrimary && newList.length > 0) {
        newList[0] = { ...newList[0]!, isPrimary: true };
      }
      return newList;
    });
  };

  // ── Validation ──────────────────────────────────────────────────────────────

  const validate = (): boolean => {
    const errs: Record<string, string> = {};
    if (!form.name.trim()) errs.name = "Наименование обязательно";
    if (!form.shortName.trim()) errs.shortName = "Краткое наименование обязательно";
    if (!form.legalFormId) errs.legalFormId = "Укажите ОПФ";
    if (!form.inn.trim()) errs.inn = "ИНН обязателен";
    if (!form.directorName.trim()) errs.directorName = "ФИО директора обязательно";
    if (!form.address.trim()) errs.address = "Адрес обязателен";
    if (!form.phone.trim()) errs.phone = "Телефон обязателен";
    if (form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
      errs.email = "Укажите корректный email";
    }
    setErrors(errs);
    if (Object.keys(errs).length > 0) setTabIndex(0);
    return Object.keys(errs).length === 0;
  };

  // ── Save ────────────────────────────────────────────────────────────────────

  const handleSave = async () => {
    if (!validate()) return;
    setSaving(true);

    const payload = {
      name: form.name,
      shortName: form.shortName,
      legalFormId: Number(form.legalFormId),
      address: form.address,
      inn: form.inn,
      okpo: form.okpo,
      directorName: form.directorName,
      phone: form.phone,
      email: form.email,
      isActive: form.isActive,
      bankAccounts: bankAccounts.map((ba) => ({
        id: ba.id ?? null,
        bankName: ba.bankName,
        bankAccount: ba.bankAccount,
        bik: ba.bik,
        currencyId: Number(ba.currencyId),
        isPrimary: ba.isPrimary,
        isActive: ba.isActive,
      })),
    };

    try {
      let result: ICptyOrgDetailDto;
      if (isNew) {
        const res = await axiosInstance.post<ICptyOrgDetailDto>("/counterparties/orgs", payload);
        result = res.data;
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Организация создана", type: "success" },
        }));
      } else {
        const res = await axiosInstance.put<ICptyOrgDetailDto>(`/counterparties/orgs/${orgId}`, payload);
        result = res.data;
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Организация сохранена", type: "success" },
        }));
      }
      onSaved?.(result);
    } catch (err: unknown) {
      const apiErr = (err as { response?: { data?: { errors?: Record<string, string[]> } } })
        ?.response?.data;
      if (apiErr?.errors) {
        const fieldErrors: Record<string, string> = {};
        Object.entries(apiErr.errors).forEach(([field, msgs]) => {
          fieldErrors[field] = Array.isArray(msgs) ? (msgs[0] ?? String(msgs)) : String(msgs);
        });
        setErrors(fieldErrors);
        setTabIndex(0);
      } else {
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Ошибка сохранения", type: "error" },
        }));
      }
    } finally {
      setSaving(false);
    }
  };

  // ── Render ──────────────────────────────────────────────────────────────────

  return (
    <Dialog
      open={open}
      onClose={onClose}
      maxWidth="md"
      fullWidth
      data-cy="cpty-org-modal"
    >
      <DialogTitle sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
        <Typography variant="h6">
          {isNew ? "Новая организация" : form.name || "Организация"}
        </Typography>
        <IconButton onClick={onClose} size="small">
          <CloseIcon />
        </IconButton>
      </DialogTitle>

      <DialogContent dividers sx={{ minHeight: 420 }}>
        {loading ? (
          <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
            <CircularProgress />
          </Box>
        ) : (
          <>
            <Tabs
              value={tabIndex}
              onChange={(_e, v: number) => setTabIndex(v)}
              sx={{ mb: 1 }}
            >
              <Tab label="Данные" data-cy="cpty-org-tab-data" />
              <Tab
                label={
                  <Box sx={{ display: "flex", alignItems: "center", gap: 0.5 }}>
                    Банк. счета
                    {bankAccounts.length > 0 && (
                      <Chip label={bankAccounts.length} size="small" />
                    )}
                  </Box>
                }
                data-cy="cpty-org-tab-bank"
              />
              <Tab label="Связи" data-cy="cpty-org-tab-relations" />
            </Tabs>

            {/* ── Tab 0: Данные ── */}
            <TabPanel value={tabIndex} index={0}>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, sm: 8 }}>
                  <TextField
                    fullWidth
                    label="Наименование *"
                    value={form.name}
                    onChange={(e) => setField("name", e.target.value)}
                    error={!!errors.name}
                    helperText={errors.name}
                    data-cy="cpty-org-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 4 }}>
                  <FormControl fullWidth error={!!errors.legalFormId}>
                    <InputLabel>ОПФ *</InputLabel>
                    <Select
                      value={form.legalFormId}
                      label="ОПФ *"
                      onChange={(e) => setField("legalFormId", Number(e.target.value))}
                      data-cy="cpty-org-legal-form-select"
                    >
                      {legalForms.map((lf) => (
                        <MenuItem key={lf.id} value={lf.id}>{lf.name}</MenuItem>
                      ))}
                    </Select>
                    {errors.legalFormId && (
                      <Typography variant="caption" color="error" sx={{ mt: 0.5, ml: 1.75 }}>
                        {errors.legalFormId}
                      </Typography>
                    )}
                  </FormControl>
                </Grid>

                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Краткое наименование *"
                    value={form.shortName}
                    onChange={(e) => setField("shortName", e.target.value)}
                    error={!!errors.shortName}
                    helperText={errors.shortName}
                    data-cy="cpty-org-short-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 3 }}>
                  <TextField
                    fullWidth
                    label="ИНН *"
                    value={form.inn}
                    onChange={(e) => setField("inn", e.target.value)}
                    error={!!errors.inn}
                    helperText={errors.inn}
                    data-cy="cpty-org-inn-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 3 }}>
                  <TextField
                    fullWidth
                    label="ОКПО"
                    value={form.okpo}
                    onChange={(e) => setField("okpo", e.target.value)}
                    data-cy="cpty-org-okpo-input"
                  />
                </Grid>

                <Grid size={{ xs: 12 }}>
                  <TextField
                    fullWidth
                    label="ФИО директора *"
                    value={form.directorName}
                    onChange={(e) => setField("directorName", e.target.value)}
                    error={!!errors.directorName}
                    helperText={errors.directorName}
                    data-cy="cpty-org-director-input"
                  />
                </Grid>

                <Grid size={{ xs: 12 }}>
                  <TextField
                    fullWidth
                    multiline
                    rows={2}
                    label="Адрес *"
                    value={form.address}
                    onChange={(e) => setField("address", e.target.value)}
                    error={!!errors.address}
                    helperText={errors.address}
                    data-cy="cpty-org-address-input"
                  />
                </Grid>

                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Телефон *"
                    value={form.phone}
                    onChange={(e) => setField("phone", e.target.value)}
                    error={!!errors.phone}
                    helperText={errors.phone}
                    placeholder="+996 312 00-00-00"
                    data-cy="cpty-org-phone-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Email *"
                    type="email"
                    value={form.email}
                    onChange={(e) => setField("email", e.target.value)}
                    error={!!errors.email}
                    helperText={errors.email}
                    data-cy="cpty-org-email-input"
                  />
                </Grid>

                {!isNew && (
                  <Grid size={{ xs: 12 }}>
                    <FormControlLabel
                      control={
                        <Switch
                          checked={form.isActive}
                          onChange={(e) => setField("isActive", e.target.checked)}
                        />
                      }
                      label="Активна"
                    />
                  </Grid>
                )}
              </Grid>
            </TabPanel>

            {/* ── Tab 1: Банк. счета ── */}
            <TabPanel value={tabIndex} index={1}>
              <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
                <Typography variant="subtitle2" color="text.secondary">
                  Банковские счета
                </Typography>
                <Button
                  size="small"
                  startIcon={<AddIcon />}
                  onClick={addBankAccount}
                  data-cy="cpty-org-bank-add-btn"
                >
                  Добавить счёт
                </Button>
              </Box>

              {bankAccounts.length === 0 ? (
                <Box sx={{ textAlign: "center", py: 4 }}>
                  <Typography color="text.secondary">Нет банковских счетов</Typography>
                </Box>
              ) : (
                <Box sx={{ display: "flex", flexDirection: "column", gap: 2 }}>
                  {bankAccounts.map((ba, idx) => (
                    <Card key={idx} variant="outlined" data-cy={`cpty-org-bank-card-${idx}`}>
                      <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
                        <Box sx={{ display: "flex", justifyContent: "space-between", mb: 1.5 }}>
                          <Typography variant="subtitle2">
                            Счёт {idx + 1}{ba.isPrimary ? " (основной)" : ""}
                          </Typography>
                          <Box sx={{ display: "flex", alignItems: "center", gap: 1 }}>
                            <FormControlLabel
                              control={
                                <Switch
                                  size="small"
                                  checked={ba.isPrimary}
                                  onChange={() => setPrimary(idx)}
                                  data-cy={`cpty-org-bank-primary-switch-${idx}`}
                                />
                              }
                              label={<Typography variant="caption">Основной</Typography>}
                            />
                            <IconButton
                              size="small"
                              color="error"
                              onClick={() => removeBankAccount(idx)}
                              data-cy={`cpty-org-bank-delete-btn-${idx}`}
                            >
                              <DeleteIcon fontSize="small" />
                            </IconButton>
                          </Box>
                        </Box>
                        <Divider sx={{ mb: 2 }} />
                        <Grid container spacing={2}>
                          <Grid size={{ xs: 12, sm: 6 }}>
                            <TextField
                              fullWidth
                              size="small"
                              label="Банк *"
                              value={ba.bankName}
                              onChange={(e) => updateBankAccount(idx, "bankName", e.target.value)}
                            />
                          </Grid>
                          <Grid size={{ xs: 12, sm: 6 }}>
                            <FormControl fullWidth size="small">
                              <InputLabel>Валюта</InputLabel>
                              <Select
                                value={ba.currencyId || ""}
                                label="Валюта"
                                onChange={(e) => updateBankAccount(idx, "currencyId", Number(e.target.value))}
                              >
                                {currencies.map((c) => (
                                  <MenuItem key={c.id} value={c.id}>
                                    {c.name} ({c.code})
                                  </MenuItem>
                                ))}
                              </Select>
                            </FormControl>
                          </Grid>
                          <Grid size={{ xs: 12, sm: 8 }}>
                            <TextField
                              fullWidth
                              size="small"
                              label="Расчётный счёт *"
                              value={ba.bankAccount}
                              onChange={(e) => updateBankAccount(idx, "bankAccount", e.target.value)}
                            />
                          </Grid>
                          <Grid size={{ xs: 12, sm: 4 }}>
                            <TextField
                              fullWidth
                              size="small"
                              label="БИК *"
                              value={ba.bik}
                              onChange={(e) => updateBankAccount(idx, "bik", e.target.value)}
                            />
                          </Grid>
                        </Grid>
                      </CardContent>
                    </Card>
                  ))}
                </Box>
              )}
            </TabPanel>

            {/* ── Tab 2: Связи ── */}
            <TabPanel value={tabIndex} index={2}>
              <Box sx={{ textAlign: "center", py: 4 }}>
                <Typography color="text.secondary">
                  Связи с объектами и контрактами доступны после Фазы 05-06
                </Typography>
              </Box>
            </TabPanel>
          </>
        )}
      </DialogContent>

      <DialogActions sx={{ px: 3, py: 2 }}>
        <Button onClick={onClose} data-cy="cpty-org-cancel-btn">
          Отмена
        </Button>
        <Button
          variant="contained"
          startIcon={<SaveIcon />}
          onClick={handleSave}
          disabled={saving || loading}
          data-cy="cpty-org-save-btn"
        >
          {saving ? "Сохранение..." : isNew ? "Создать" : "Сохранить"}
        </Button>
      </DialogActions>
    </Dialog>
  );
}
