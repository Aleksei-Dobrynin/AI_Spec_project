/**
 * M8.F02 — Employee Create/Edit Modal (Карточка сотрудника)
 * Two tabs: Data (основные данные) + Specializations (специализации с сертификатами).
 * Position — Autocomplete с возможностью создать новую должность.
 * Department — Autocomplete с возможностью создать новое подразделение.
 */
import { useState, useEffect } from "react";
import { useTranslation } from "react-i18next";
import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import DialogActions from "@mui/material/DialogActions";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Grid from "@mui/material/Grid";
import Box from "@mui/material/Box";
import Tab from "@mui/material/Tab";
import Tabs from "@mui/material/Tabs";
import Autocomplete, { createFilterOptions } from "@mui/material/Autocomplete";
import FormControl from "@mui/material/FormControl";
import InputLabel from "@mui/material/InputLabel";
import Select from "@mui/material/Select";
import MenuItem from "@mui/material/MenuItem";
import Switch from "@mui/material/Switch";
import FormControlLabel from "@mui/material/FormControlLabel";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import IconButton from "@mui/material/IconButton";
import Divider from "@mui/material/Divider";
import Chip from "@mui/material/Chip";
import {
  Add as AddIcon,
  Delete as DeleteIcon,
  Save as SaveIcon,
  Close as CloseIcon,
} from "@mui/icons-material";
import type {
  IEmployeeFull,
  IEmployeeSpecialization,
} from "@/types/models/organization";
import { axiosInstance } from "@/providers/axiosInstance";

// ─── Types for "creatable" autocomplete options ───

interface DeptOption {
  id: number;
  name: string;
  isNew?: boolean;
}

interface PositionOption {
  label: string;
  isNew?: boolean;
}

const deptFilter = createFilterOptions<DeptOption>();
const posFilter = createFilterOptions<PositionOption>();

interface RefItem {
  id: number;
  name: string;
}

interface EmployeeModalProps {
  open: boolean;
  employee: IEmployeeFull | null;
  onClose: () => void;
  onSave: () => void;
}

function emptyEmployee(): IEmployeeFull {
  return {
    id: 0,
    firstName: "",
    lastName: "",
    middleName: "",
    position: "",
    email: "",
    phone: "",
    departmentId: undefined,
    departmentName: "",
    hireDate: new Date().toISOString().slice(0, 10),
    isActive: true,
    specializations: [],
  };
}

interface TabPanelProps {
  children?: React.ReactNode;
  index: number;
  value: number;
}

function TabPanel({ children, value, index }: TabPanelProps) {
  return (
    <Box role="tabpanel" hidden={value !== index} sx={{ py: 2 }}>
      {value === index && children}
    </Box>
  );
}

export function EmployeeModal({ open, employee, onClose, onSave }: EmployeeModalProps) {
  const { t } = useTranslation();
  const isNew = !employee;
  const [tabIndex, setTabIndex] = useState(0);
  const [form, setForm] = useState<IEmployeeFull>(emptyEmployee());
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [saving, setSaving] = useState(false);

  // ─── Department options (loaded from API) ───
  const [deptOptions, setDeptOptions] = useState<DeptOption[]>([]);
  const [selectedDept, setSelectedDept] = useState<DeptOption | null>(null);

  // ─── Position options (loaded from API) ───
  const [posOptions, setPosOptions] = useState<PositionOption[]>([]);
  const [selectedPos, setSelectedPos] = useState<PositionOption | null>(null);

  // ─── Specialization reference (loaded from API) ───
  const [specializationRefs, setSpecializationRefs] = useState<RefItem[]>([]);

  // ─── Inline department creation dialog ───
  const [deptDialogOpen, setDeptDialogOpen] = useState(false);
  const [newDeptName, setNewDeptName] = useState("");

  // ─── Inline position creation dialog ───
  const [posDialogOpen, setPosDialogOpen] = useState(false);
  const [newPosName, setNewPosName] = useState("");

  // Reset form when modal opens + load reference data from API
  useEffect(() => {
    if (open) {
      const emp = employee
        ? { ...employee, specializations: employee.specializations.map((s) => ({ ...s })) }
        : emptyEmployee();
      setForm(emp);
      setTabIndex(0);
      setErrors({});

      // Load departments, positions, specializations from API
      Promise.all([
        axiosInstance.get("/departments"),
        axiosInstance.get("/refs/org_ref_employee_position"),
        axiosInstance.get("/refs/org_ref_specialization"),
      ]).then(([deptRes, posRes, specRes]) => {
        // Departments
        const deptData = deptRes.data.items ?? deptRes.data ?? [];
        const depts: DeptOption[] = deptData.map((d: { id: number; name: string }) => ({
          id: d.id,
          name: d.name,
        }));
        setDeptOptions(depts);
        setSelectedDept(
          emp.departmentId ? depts.find((d) => d.id === emp.departmentId) ?? null : null
        );

        // Positions
        const posData = posRes.data ?? [];
        const positions: PositionOption[] = posData.map((p: { id: number; name: string }) => ({ label: p.name }));
        setPosOptions(positions);
        setSelectedPos(emp.position ? { label: emp.position } : null);

        // Specializations
        setSpecializationRefs(specRes.data ?? []);
      }).catch(() => {
        // Fallback: keep empty arrays
      });
    }
  }, [open, employee]);

  const updateField = (field: keyof IEmployeeFull, value: unknown) => {
    setForm((prev) => ({ ...prev, [field]: value }));
    setErrors((prev) => {
      const next = { ...prev };
      delete next[field];
      return next;
    });
  };

  // ─── Department inline creation ───
  const handleDeptDialogSave = async () => {
    const trimmed = newDeptName.trim();
    if (!trimmed) return;

    try {
      const { data } = await axiosInstance.post("/departments", {
        name: trimmed,
        parentId: null,
      });
      const newOpt: DeptOption = { id: data.id, name: data.name ?? trimmed };
      setDeptOptions((prev) => [...prev, newOpt]);
      setSelectedDept(newOpt);
      updateField("departmentId", newOpt.id);

      window.dispatchEvent(
        new CustomEvent("refine-notification", {
          detail: { message: t("employees.notifyDeptCreated", { name: trimmed }), type: "success" },
        })
      );
    } catch {
      // Could add error handling
    }

    setDeptDialogOpen(false);
    setNewDeptName("");
  };

  // ─── Position inline creation (via dialog, same as department) ───
  const handlePositionChange = (_e: unknown, newValue: PositionOption | string | null) => {
    if (typeof newValue === "string") {
      const trimmed = newValue.trim();
      if (trimmed && !posOptions.some((p) => p.label === trimmed)) {
        setNewPosName(trimmed);
        setPosDialogOpen(true);
      } else {
        const opt = { label: trimmed };
        setSelectedPos(opt);
        updateField("position", trimmed);
      }
    } else if (newValue && (newValue as PositionOption).isNew) {
      const label = (newValue as PositionOption).label.replace(/^Добавить:\s*"(.+)"$/, "$1");
      setNewPosName(label);
      setPosDialogOpen(true);
    } else if (newValue) {
      setSelectedPos(newValue as PositionOption);
      updateField("position", (newValue as PositionOption).label);
    } else {
      setSelectedPos(null);
      updateField("position", "");
    }
  };

  const handlePosDialogSave = async () => {
    const trimmed = newPosName.trim();
    if (!trimmed) return;

    try {
      await axiosInstance.post(`/refs/org_ref_employee_position`, { name: trimmed });
    } catch {
      // Position might already exist, that's fine
    }

    const newOpt: PositionOption = { label: trimmed };
    setPosOptions((prev) => {
      if (prev.some((p) => p.label === trimmed)) return prev;
      return [...prev, newOpt];
    });
    setSelectedPos(newOpt);
    updateField("position", trimmed);

    setPosDialogOpen(false);
    setNewPosName("");

    window.dispatchEvent(
      new CustomEvent("refine-notification", {
        detail: { message: t("employees.notifyPosAdded", { name: trimmed }), type: "success" },
      })
    );
  };

  // ─── Specializations ───
  const addSpecialization = () => {
    const newSpec: IEmployeeSpecialization = {
      id: Date.now(),
      name: "",
      certificateNumber: "",
      certificateIssued: "",
      certificateExpires: "",
    };
    setForm((prev) => ({
      ...prev,
      specializations: [...prev.specializations, newSpec],
    }));
  };

  const updateSpecialization = (
    id: number,
    field: keyof IEmployeeSpecialization,
    value: string
  ) => {
    setForm((prev) => ({
      ...prev,
      specializations: prev.specializations.map((s) =>
        s.id === id ? { ...s, [field]: value } : s
      ),
    }));
  };

  const removeSpecialization = (id: number) => {
    setForm((prev) => ({
      ...prev,
      specializations: prev.specializations.filter((s) => s.id !== id),
    }));
  };

  // ─── Validation ───
  const validate = (): boolean => {
    const errs: Record<string, string> = {};
    if (!form.lastName.trim()) errs.lastName = t("employees.validationLastName");
    if (!form.firstName.trim()) errs.firstName = t("employees.validationFirstName");
    if (form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email)) {
      errs.email = t("employees.validationEmail");
    }
    setErrors(errs);
    return Object.keys(errs).length === 0;
  };

  const handleSave = async () => {
    if (!validate()) {
      setTabIndex(0);
      return;
    }
    setSaving(true);
    try {
      const payload = {
        firstName: form.firstName,
        lastName: form.lastName,
        middleName: form.middleName || null,
        position: form.position || null,
        email: form.email || null,
        phone: form.phone || null,
        departmentId: form.departmentId || null,
        hireDate: form.hireDate || null,
        dismissDate: form.dismissDate || null,
        isActive: form.isActive,
        specializations: form.specializations.map((s) => ({
          specializationId: s.id,
          name: s.name,
          certificateNumber: s.certificateNumber || null,
          certificateIssued: s.certificateIssued || null,
          certificateExpires: s.certificateExpires || null,
        })),
      };

      if (isNew) {
        await axiosInstance.post("/employees", payload);
      } else {
        await axiosInstance.put(`/employees/${form.id}`, payload);
      }
      onSave();
    } catch {
      // Could add error handling
    } finally {
      setSaving(false);
    }
  };

  return (
    <>
      <Dialog
        open={open}
        onClose={onClose}
        maxWidth="md"
        fullWidth
        data-cy="employee-modal"
      >
        <DialogTitle sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
          <Typography variant="h6">
            {isNew ? t("employees.modalTitleCreate") : `${form.lastName} ${form.firstName}`}
          </Typography>
          <IconButton onClick={onClose} size="small">
            <CloseIcon />
          </IconButton>
        </DialogTitle>

        <DialogContent dividers>
          <Tabs
            value={tabIndex}
            onChange={(_e, v: number) => setTabIndex(v)}
            sx={{ mb: 1 }}
            data-cy="employee-modal-tabs"
          >
            <Tab label={t("employees.tabData")} data-cy="employee-tab-data" />
            <Tab
              label={
                <Box sx={{ display: "flex", alignItems: "center", gap: 0.5 }}>
                  {t("employees.tabSpecializations")}
                  {form.specializations.length > 0 && (
                    <Chip label={form.specializations.length} size="small" />
                  )}
                </Box>
              }
              data-cy="employee-tab-specs"
            />
          </Tabs>

          {/* ─── Tab 1: Data ─── */}
          <TabPanel value={tabIndex} index={0}>
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, sm: 4 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldLastName")}
                  value={form.lastName}
                  onChange={(e) => updateField("lastName", e.target.value)}
                  error={!!errors.lastName}
                  helperText={errors.lastName}
                  data-cy="employee-lastname-input"
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 4 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldFirstName")}
                  value={form.firstName}
                  onChange={(e) => updateField("firstName", e.target.value)}
                  error={!!errors.firstName}
                  helperText={errors.firstName}
                  data-cy="employee-firstname-input"
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 4 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldMiddleName")}
                  value={form.middleName ?? ""}
                  onChange={(e) => updateField("middleName", e.target.value)}
                  data-cy="employee-middlename-input"
                />
              </Grid>

              {/* Department — Autocomplete with inline creation */}
              <Grid size={{ xs: 12, sm: 6 }}>
                <Autocomplete
                  options={deptOptions}
                  getOptionLabel={(opt) => opt.name}
                  value={selectedDept}
                  onChange={(_e, newValue) => {
                    if (newValue && newValue.isNew) {
                      // Open creation dialog
                      setNewDeptName(newValue.name.replace(/^Создать:\s*"(.+)"$/, "$1"));
                      setDeptDialogOpen(true);
                    } else {
                      setSelectedDept(newValue);
                      updateField("departmentId", newValue?.id ?? undefined);
                    }
                  }}
                  filterOptions={(options, params) => {
                    const filtered = deptFilter(options, params);
                    const inputValue = params.inputValue.trim();
                    if (inputValue && !options.some((o) => o.name.toLowerCase() === inputValue.toLowerCase())) {
                      filtered.push({
                        id: -1,
                        name: `Создать: "${inputValue}"`,
                        isNew: true,
                      });
                    }
                    return filtered;
                  }}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  renderOption={(props, option) => {
                    const { key, ...rest } = props as React.HTMLAttributes<HTMLLIElement> & { key: string };
                    return (
                      <li key={key} {...rest}>
                        {option.isNew ? (
                          <Typography color="primary" sx={{ fontWeight: 500 }}>
                            + {option.name}
                          </Typography>
                        ) : (
                          option.name
                        )}
                      </li>
                    );
                  }}
                  noOptionsText={t("employees.deptNotFound")}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      label={t("employees.fieldDepartment")}
                      placeholder={t("employees.fieldDepartmentPlaceholder")}
                      data-cy="employee-dept-autocomplete"
                    />
                  )}
                  data-cy="employee-dept-select"
                />
              </Grid>

              {/* Position — freeSolo Autocomplete with inline creation */}
              <Grid size={{ xs: 12, sm: 6 }}>
                <Autocomplete
                  freeSolo
                  options={posOptions}
                  getOptionLabel={(opt) => (typeof opt === "string" ? opt : opt.label)}
                  value={selectedPos}
                  onChange={handlePositionChange}
                  filterOptions={(options, params) => {
                    const filtered = posFilter(options, params);
                    const inputValue = params.inputValue.trim();
                    if (inputValue && !options.some((o) => o.label.toLowerCase() === inputValue.toLowerCase())) {
                      filtered.push({
                        label: `Добавить: "${inputValue}"`,
                        isNew: true,
                      });
                    }
                    return filtered;
                  }}
                  isOptionEqualToValue={(option, value) => {
                    if (typeof option === "string" || typeof value === "string") return false;
                    return option.label === value.label;
                  }}
                  renderOption={(props, option) => {
                    const { key, ...rest } = props as React.HTMLAttributes<HTMLLIElement> & { key: string };
                    const opt = option as PositionOption;
                    return (
                      <li key={key} {...rest}>
                        {opt.isNew ? (
                          <Typography color="primary" sx={{ fontWeight: 500 }}>
                            + {opt.label}
                          </Typography>
                        ) : (
                          opt.label
                        )}
                      </li>
                    );
                  }}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      label={t("employees.fieldPosition")}
                      placeholder={t("employees.fieldPositionPlaceholder")}
                      data-cy="employee-position-input"
                    />
                  )}
                  data-cy="employee-position-autocomplete"
                />
              </Grid>

              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldPhone")}
                  value={form.phone ?? ""}
                  onChange={(e) => updateField("phone", e.target.value)}
                  placeholder="+996 ..."
                  data-cy="employee-phone-input"
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 6 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldEmail")}
                  type="email"
                  value={form.email ?? ""}
                  onChange={(e) => updateField("email", e.target.value)}
                  error={!!errors.email}
                  helperText={errors.email}
                  data-cy="employee-email-input"
                />
              </Grid>

              <Grid size={{ xs: 12, sm: 4 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldHireDate")}
                  type="date"
                  value={form.hireDate ?? ""}
                  onChange={(e) => updateField("hireDate", e.target.value)}
                  slotProps={{ inputLabel: { shrink: true } }}
                  data-cy="employee-hire-date-input"
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 4 }}>
                <TextField
                  fullWidth
                  label={t("employees.fieldFireDate")}
                  type="date"
                  value={form.dismissDate ?? ""}
                  onChange={(e) => updateField("dismissDate", e.target.value)}
                  slotProps={{ inputLabel: { shrink: true } }}
                  data-cy="employee-fire-date-input"
                />
              </Grid>
              <Grid size={{ xs: 12, sm: 4 }}>
                <Box sx={{ display: "flex", alignItems: "center", height: "100%" }}>
                  <FormControlLabel
                    control={
                      <Switch
                        checked={form.isActive}
                        onChange={(e) => updateField("isActive", e.target.checked)}
                        data-cy="employee-active-switch"
                      />
                    }
                    label={t("employees.fieldActive")}
                  />
                </Box>
              </Grid>
            </Grid>
          </TabPanel>

          {/* ─── Tab 2: Specializations ─── */}
          <TabPanel value={tabIndex} index={1}>
            <Box sx={{ display: "flex", justifyContent: "space-between", alignItems: "center", mb: 2 }}>
              <Typography variant="subtitle2" color="text.secondary">
                {t("employees.specTitle")}
              </Typography>
              <Button
                size="small"
                startIcon={<AddIcon />}
                onClick={addSpecialization}
                data-cy="employee-add-spec-btn"
              >
                {t("employees.specAddBtn")}
              </Button>
            </Box>

            {form.specializations.length === 0 ? (
              <Box sx={{ textAlign: "center", py: 4 }}>
                <Typography color="text.secondary">
                  {t("employees.specEmpty")}
                </Typography>
              </Box>
            ) : (
              <Box sx={{ display: "flex", flexDirection: "column", gap: 2 }}>
                {form.specializations.map((spec, index) => (
                  <Card key={spec.id} variant="outlined" data-cy={`employee-spec-card-${index}`}>
                    <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
                      <Box sx={{ display: "flex", justifyContent: "space-between", mb: 1.5 }}>
                        <Typography variant="subtitle2">
                          {t("employees.specLabel", { index: index + 1 })}
                        </Typography>
                        <IconButton
                          size="small"
                          color="error"
                          onClick={() => removeSpecialization(spec.id)}
                          data-cy={`employee-spec-delete-${index}`}
                        >
                          <DeleteIcon fontSize="small" />
                        </IconButton>
                      </Box>
                      <Divider sx={{ mb: 2 }} />
                      <Grid container spacing={2}>
                        <Grid size={{ xs: 12 }}>
                          <FormControl fullWidth size="small">
                            <InputLabel>{t("employees.specFieldName")}</InputLabel>
                            <Select
                              value={spec.name}
                              onChange={(e) =>
                                updateSpecialization(spec.id, "name", e.target.value)
                              }
                              label={t("employees.specFieldName")}
                              data-cy={`employee-spec-name-${index}`}
                            >
                              {specializationRefs.map((s) => (
                                <MenuItem key={s.id} value={s.name}>
                                  {s.name}
                                </MenuItem>
                              ))}
                            </Select>
                          </FormControl>
                        </Grid>
                        <Grid size={{ xs: 12, sm: 4 }}>
                          <TextField
                            fullWidth
                            size="small"
                            label={t("employees.specFieldCertNumber")}
                            value={spec.certificateNumber ?? ""}
                            onChange={(e) =>
                              updateSpecialization(spec.id, "certificateNumber", e.target.value)
                            }
                            data-cy={`employee-spec-cert-number-${index}`}
                          />
                        </Grid>
                        <Grid size={{ xs: 12, sm: 4 }}>
                          <TextField
                            fullWidth
                            size="small"
                            label={t("employees.specFieldCertDate")}
                            type="date"
                            value={spec.certificateIssued ?? ""}
                            onChange={(e) =>
                              updateSpecialization(spec.id, "certificateIssued", e.target.value)
                            }
                            slotProps={{ inputLabel: { shrink: true } }}
                            data-cy={`employee-spec-cert-date-${index}`}
                          />
                        </Grid>
                        <Grid size={{ xs: 12, sm: 4 }}>
                          <TextField
                            fullWidth
                            size="small"
                            label={t("employees.specFieldCertExpiry")}
                            type="date"
                            value={spec.certificateExpires ?? ""}
                            onChange={(e) =>
                              updateSpecialization(spec.id, "certificateExpires", e.target.value)
                            }
                            slotProps={{ inputLabel: { shrink: true } }}
                            data-cy={`employee-spec-cert-expiry-${index}`}
                          />
                        </Grid>
                      </Grid>
                    </CardContent>
                  </Card>
                ))}
              </Box>
            )}
          </TabPanel>
        </DialogContent>

        <DialogActions sx={{ px: 3, py: 2 }}>
          <Button onClick={onClose} data-cy="employee-modal-cancel">
            {t("common.cancel")}
          </Button>
          <Button
            variant="contained"
            startIcon={<SaveIcon />}
            onClick={handleSave}
            disabled={saving}
            data-cy="employee-modal-save"
          >
            {saving ? t("common.saving") : isNew ? t("common.create") : t("common.save")}
          </Button>
        </DialogActions>
      </Dialog>

      {/* ─── Inline department creation dialog ─── */}
      <Dialog
        open={deptDialogOpen}
        onClose={() => setDeptDialogOpen(false)}
        maxWidth="xs"
        fullWidth
        data-cy="dept-inline-dialog"
      >
        <DialogTitle>{t("departments.newDeptDialog")}</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            fullWidth
            label={t("departments.newDeptFieldName")}
            value={newDeptName}
            onChange={(e) => setNewDeptName(e.target.value)}
            sx={{ mt: 1 }}
            data-cy="dept-inline-name-input"
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeptDialogOpen(false)}>{t("common.cancel")}</Button>
          <Button
            variant="contained"
            onClick={handleDeptDialogSave}
            disabled={!newDeptName.trim()}
            data-cy="dept-inline-save-btn"
          >
            {t("common.create")}
          </Button>
        </DialogActions>
      </Dialog>

      {/* ─── Inline position creation dialog ─── */}
      <Dialog
        open={posDialogOpen}
        onClose={() => setPosDialogOpen(false)}
        maxWidth="xs"
        fullWidth
        data-cy="pos-inline-dialog"
      >
        <DialogTitle>{t("departments.newPosDialog")}</DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            fullWidth
            label={t("departments.newPosFieldName")}
            value={newPosName}
            onChange={(e) => setNewPosName(e.target.value)}
            sx={{ mt: 1 }}
            data-cy="pos-inline-name-input"
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setPosDialogOpen(false)}>{t("common.cancel")}</Button>
          <Button
            variant="contained"
            onClick={handlePosDialogSave}
            disabled={!newPosName.trim()}
            data-cy="pos-inline-save-btn"
          >
            {t("departments.newPosAddBtn")}
          </Button>
        </DialogActions>
      </Dialog>
    </>
  );
}
