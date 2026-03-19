/**
 * M2.F03 — Person Counterparty Modal (Карточка физлица-контрагента)
 * Three tabs: Личные данные / Паспорт / Связи.
 * ⚠️ cpty_person has NO isActive — only is_deleted via DELETE endpoint.
 * ⚠️ middleName is NOT NULL in DB — send "" if empty.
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
import IconButton from "@mui/material/IconButton";
import CircularProgress from "@mui/material/CircularProgress";
import {
  Close as CloseIcon,
  Save as SaveIcon,
} from "@mui/icons-material";
import { axiosInstance } from "@/providers/axiosInstance";
import type { ICptyPersonDetailDto, ICptyPersonCreateDto } from "@/types/models/counterparty";

// ── TabPanel ─────────────────────────────────────────────────────────────────

function TabPanel({ children, value, index }: { children: React.ReactNode; value: number; index: number }) {
  return (
    <Box role="tabpanel" hidden={value !== index} sx={{ pt: 2 }}>
      {value === index && children}
    </Box>
  );
}

// ── Form state ───────────────────────────────────────────────────────────────

interface PersonFormState {
  lastName: string;
  firstName: string;
  middleName: string;          // send "" if empty (NOT NULL in DB)
  patronymicVariant: string;   // internal: "" → send null
  birthDate: string;           // "YYYY-MM-DD"
  passportId: string;
  passportIssuedBy: string;
  passportIssuedDate: string;  // "YYYY-MM-DD"
  inn: string;
  phone: string;
  email: string;
  address: string;
}

function emptyForm(): PersonFormState {
  return {
    lastName: "", firstName: "", middleName: "", patronymicVariant: "",
    birthDate: "", passportId: "", passportIssuedBy: "", passportIssuedDate: "",
    inn: "", phone: "", email: "", address: "",
  };
}

// ── Props ────────────────────────────────────────────────────────────────────

interface PersonModalProps {
  open: boolean;
  personId?: number;
  onClose: () => void;
  onSaved?: (person?: ICptyPersonDetailDto) => void;
  mode?: "standalone" | "inline";
}

// ── Component ────────────────────────────────────────────────────────────────

export function PersonModal({ open, personId, onClose, onSaved }: PersonModalProps) {
  const isNew = !personId;
  const [tabIndex, setTabIndex] = useState(0);
  const [form, setForm] = useState<PersonFormState>(emptyForm());
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [loading, setLoading] = useState(false);
  const [saving, setSaving] = useState(false);

  // ── Load person data (edit mode) ────────────────────────────────────────────

  useEffect(() => {
    if (!open) {
      setForm(emptyForm());
      setErrors({});
      setTabIndex(0);
      return;
    }

    if (!personId) {
      setForm(emptyForm());
      setErrors({});
      setTabIndex(0);
      return;
    }

    setLoading(true);
    axiosInstance.get<ICptyPersonDetailDto>(`/counterparties/persons/${personId}`)
      .then((res) => {
        const p = res.data;
        setForm({
          lastName: p.lastName,
          firstName: p.firstName,
          middleName: p.middleName ?? "",           // "" if null/undefined
          patronymicVariant: p.patronymicVariant ?? "",
          birthDate: p.birthDate ?? "",
          passportId: p.passportId,
          passportIssuedBy: p.passportIssuedBy,
          passportIssuedDate: p.passportIssuedDate ?? "",
          inn: p.inn,
          phone: p.phone,
          email: p.email,
          address: p.address,
        });
      })
      .catch(() => {
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Ошибка загрузки физлица", type: "error" },
        }));
      })
      .finally(() => setLoading(false));
  }, [open, personId]);

  // ── Form helpers ────────────────────────────────────────────────────────────

  const setField = (field: keyof PersonFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => { const n = { ...prev }; delete n[field]; return n; });
  };

  // ── Validation ──────────────────────────────────────────────────────────────

  const validate = (): boolean => {
    const errs: Record<string, string> = {};
    if (!form.lastName.trim()) errs.lastName = "Фамилия обязательна";
    if (!form.firstName.trim()) errs.firstName = "Имя обязательно";
    if (!form.birthDate) errs.birthDate = "Дата рождения обязательна";
    if (!form.inn.trim()) errs.inn = "ИНН обязателен";
    if (!form.phone.trim()) errs.phone = "Телефон обязателен";
    if (form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
      errs.email = "Некорректный email";
    }
    if (!form.passportId.trim()) errs.passportId = "Номер паспорта обязателен";
    if (!form.passportIssuedBy.trim()) errs.passportIssuedBy = "Кем выдан — обязательно";
    if (!form.passportIssuedDate) errs.passportIssuedDate = "Дата выдачи обязательна";

    setErrors(errs);

    if (errs.lastName || errs.firstName || errs.birthDate || errs.inn || errs.phone || errs.email) {
      setTabIndex(0);
    } else if (errs.passportId || errs.passportIssuedBy || errs.passportIssuedDate) {
      setTabIndex(1);
    }

    return Object.keys(errs).length === 0;
  };

  // ── Save ────────────────────────────────────────────────────────────────────

  const handleSave = async () => {
    if (!validate()) return;
    setSaving(true);

    const payload: ICptyPersonCreateDto = {
      lastName: form.lastName,
      firstName: form.firstName,
      middleName: form.middleName ?? "",         // NOT NULL in DB — never send null!
      patronymicVariant: form.patronymicVariant.trim() || null,
      birthDate: form.birthDate,
      passportId: form.passportId,
      passportIssuedBy: form.passportIssuedBy,
      passportIssuedDate: form.passportIssuedDate,
      inn: form.inn,
      phone: form.phone,
      email: form.email,
      address: form.address,
    };

    try {
      let result: ICptyPersonDetailDto;
      if (isNew) {
        const res = await axiosInstance.post<ICptyPersonDetailDto>("/counterparties/persons", payload);
        result = res.data;
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Физлицо создано", type: "success" },
        }));
      } else {
        const res = await axiosInstance.put<ICptyPersonDetailDto>(`/counterparties/persons/${personId}`, payload);
        result = res.data;
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Физлицо сохранено", type: "success" },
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
      maxWidth="sm"
      fullWidth
      data-cy="cpty-person-modal"
    >
      <DialogTitle sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
        <Typography variant="h6">
          {isNew
            ? "Новое физлицо"
            : form.lastName
              ? `${form.lastName} ${form.firstName}`
              : "Физлицо"}
        </Typography>
        <IconButton onClick={onClose} size="small">
          <CloseIcon />
        </IconButton>
      </DialogTitle>

      <DialogContent dividers sx={{ minHeight: 380 }}>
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
              <Tab label="Личные данные" data-cy="cpty-person-tab-personal" />
              <Tab label="Паспорт" data-cy="cpty-person-tab-passport" />
              <Tab label="Связи" data-cy="cpty-person-tab-relations" />
            </Tabs>

            {/* ── Tab 0: Личные данные ── */}
            <TabPanel value={tabIndex} index={0}>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, sm: 4 }}>
                  <TextField
                    fullWidth
                    label="Фамилия *"
                    value={form.lastName}
                    onChange={(e) => setField("lastName", e.target.value)}
                    error={!!errors.lastName}
                    helperText={errors.lastName}
                    data-cy="cpty-person-last-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 4 }}>
                  <TextField
                    fullWidth
                    label="Имя *"
                    value={form.firstName}
                    onChange={(e) => setField("firstName", e.target.value)}
                    error={!!errors.firstName}
                    helperText={errors.firstName}
                    data-cy="cpty-person-first-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 4 }}>
                  <TextField
                    fullWidth
                    label="Отчество"
                    value={form.middleName}
                    onChange={(e) => setField("middleName", e.target.value)}
                    data-cy="cpty-person-middle-name-input"
                  />
                </Grid>

                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Вариант отчества"
                    value={form.patronymicVariant}
                    onChange={(e) => setField("patronymicVariant", e.target.value)}
                    data-cy="cpty-person-patronymic-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Дата рождения *"
                    type="date"
                    value={form.birthDate}
                    onChange={(e) => setField("birthDate", e.target.value)}
                    error={!!errors.birthDate}
                    helperText={errors.birthDate}
                    slotProps={{ inputLabel: { shrink: true } }}
                    data-cy="cpty-person-birth-date-picker"
                  />
                </Grid>

                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="ИНН *"
                    value={form.inn}
                    onChange={(e) => setField("inn", e.target.value)}
                    error={!!errors.inn}
                    helperText={errors.inn}
                    data-cy="cpty-person-inn-input"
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
                    placeholder="+996 700 00-00-00"
                    data-cy="cpty-person-phone-input"
                  />
                </Grid>

                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Email"
                    type="email"
                    value={form.email}
                    onChange={(e) => setField("email", e.target.value)}
                    error={!!errors.email}
                    helperText={errors.email}
                    data-cy="cpty-person-email-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    multiline
                    rows={2}
                    label="Адрес"
                    value={form.address}
                    onChange={(e) => setField("address", e.target.value)}
                    data-cy="cpty-person-address-input"
                  />
                </Grid>
              </Grid>
            </TabPanel>

            {/* ── Tab 1: Паспорт ── */}
            <TabPanel value={tabIndex} index={1}>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Номер паспорта *"
                    value={form.passportId}
                    onChange={(e) => setField("passportId", e.target.value)}
                    error={!!errors.passportId}
                    helperText={errors.passportId}
                    data-cy="cpty-person-passport-id-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, sm: 6 }}>
                  <TextField
                    fullWidth
                    label="Дата выдачи *"
                    type="date"
                    value={form.passportIssuedDate}
                    onChange={(e) => setField("passportIssuedDate", e.target.value)}
                    error={!!errors.passportIssuedDate}
                    helperText={errors.passportIssuedDate}
                    slotProps={{ inputLabel: { shrink: true } }}
                    data-cy="cpty-person-passport-date-picker"
                  />
                </Grid>
                <Grid size={{ xs: 12 }}>
                  <TextField
                    fullWidth
                    multiline
                    rows={3}
                    label="Кем выдан *"
                    value={form.passportIssuedBy}
                    onChange={(e) => setField("passportIssuedBy", e.target.value)}
                    error={!!errors.passportIssuedBy}
                    helperText={errors.passportIssuedBy}
                    data-cy="cpty-person-passport-issued-input"
                  />
                </Grid>
              </Grid>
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
        <Button onClick={onClose} data-cy="cpty-person-cancel-btn">
          Отмена
        </Button>
        <Button
          variant="contained"
          startIcon={<SaveIcon />}
          onClick={handleSave}
          disabled={saving || loading}
          data-cy="cpty-person-save-btn"
        >
          {saving ? "Сохранение..." : isNew ? "Создать" : "Сохранить"}
        </Button>
      </DialogActions>
    </Dialog>
  );
}
