import { useEffect, useState, useMemo } from "react";
import { useForm, Controller } from "react-hook-form";
import { useTranslation } from "react-i18next";
import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import DialogActions from "@mui/material/DialogActions";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import FormControlLabel from "@mui/material/FormControlLabel";
import Switch from "@mui/material/Switch";
import Chip from "@mui/material/Chip";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import Autocomplete from "@mui/material/Autocomplete";
import Divider from "@mui/material/Divider";
import Alert from "@mui/material/Alert";
import { PersonAdd as PersonAddIcon } from "@mui/icons-material";
import { Ava } from "@/components/common/Ava";
import { EmployeeModal } from "@/pages/organization/EmployeeModal";
import { axiosInstance } from "@/providers/axiosInstance";
// IEmployeeFull type used by EmployeeModal

const ROLE_COLORS: Record<string, string> = {
  admin: "#ef4444",
  manager: "#f59e0b",
  architect: "#4f8cff",
  office: "#22c55e",
  sales: "#7c5cfc",
};

const ROLE_CODES = ["admin", "manager", "architect", "office", "sales"] as const;

const ROLE_LABEL_KEYS: Record<string, string> = {
  admin: "roles.admin",
  manager: "roles.manager",
  architect: "roles.architect",
  office: "roles.office",
  sales: "roles.sales",
};

const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const LOGIN_RE = /^[a-zA-Z0-9._-]{3,30}$/;

interface UserFormValues {
  login: string;
  email: string;
  roles: string[];
  employeeId: number | null;
  isActive: boolean;
  password: string;
  confirmPassword: string;
}

export interface UserData {
  id?: number;
  login: string;
  email: string;
  roles: string[];
  employeeId: number | null;
  employeeName?: string;
  isActive: boolean;
}

/** Slim option for employee Autocomplete */
interface EmployeeOption {
  id: number;
  label: string;
  position?: string;
}

interface UserModalProps {
  open: boolean;
  onClose: () => void;
  onSaved: () => void;
  user: UserData | null; // null = create mode
}

export function UserModal({ open, onClose, onSaved, user }: UserModalProps) {
  const { t } = useTranslation();
  const isEdit = !!user?.id;

  const roleOptions = useMemo(
    () =>
      ROLE_CODES.map((code) => ({
        code,
        label: t(ROLE_LABEL_KEYS[code]!),
        color: ROLE_COLORS[code]!,
      })),
    [t]
  );

  // ─── Employee list for autocomplete ───
  const [employeeOptions, setEmployeeOptions] = useState<EmployeeOption[]>([]);
  const [selectedEmployee, setSelectedEmployee] = useState<EmployeeOption | null>(null);

  // ─── Nested employee creation modal ───
  const [employeeModalOpen, setEmployeeModalOpen] = useState(false);

  // Load employee options from API
  useEffect(() => {
    if (open) {
      axiosInstance
        .get<{ id: number; label: string; position?: string }[]>("/employees/lookup")
        .then((res) => {
          setEmployeeOptions(
            res.data.map((e) => ({ id: e.id, label: e.label, position: e.position }))
          );
        })
        .catch(() => {
          setEmployeeOptions([]);
        });
    }
  }, [open]);

  const {
    control,
    handleSubmit,
    reset,
    setValue,
    setError,
    watch,
    formState: { errors, isSubmitting },
  } = useForm<UserFormValues>({
    defaultValues: {
      login: "",
      email: "",
      roles: [],
      employeeId: null,
      isActive: true,
      password: "",
      confirmPassword: "",
    },
  });

  // Watch password for strength indicator
  const watchPassword = watch("password");

  useEffect(() => {
    if (open) {
      reset({
        login: user?.login ?? "",
        email: user?.email ?? "",
        roles: user?.roles ?? [],
        employeeId: user?.employeeId ?? null,
        isActive: user?.isActive ?? true,
        password: "",
        confirmPassword: "",
      });

      // Restore selected employee option from loaded options
      if (user?.employeeId) {
        const found = employeeOptions.find((e) => e.id === user.employeeId);
        setSelectedEmployee(found ?? null);
      } else {
        setSelectedEmployee(null);
      }
    }
  }, [open, user, reset, employeeOptions]);

  // ─── Password strength ───
  function getPasswordStrength(pwd: string): { label: string; color: "error" | "warning" | "success" } {
    if (!pwd || pwd.length < 6) return { label: t("passwordStrength.tooShort"), color: "error" };
    const hasUpper = /[A-ZА-ЯЁ]/.test(pwd);
    const hasLower = /[a-zа-яё]/.test(pwd);
    const hasDigit = /\d/.test(pwd);
    const score = [hasUpper, hasLower, hasDigit, pwd.length >= 8].filter(Boolean).length;
    if (score <= 2) return { label: t("passwordStrength.weak"), color: "warning" };
    return { label: t("passwordStrength.strong"), color: "success" };
  }

  // ─── Inline employee creation callback ───
  const handleEmployeeCreated = () => {
    // Reload employee options after new employee created
    axiosInstance.get("/employees/lookup").then(({ data }) => {
      const options: EmployeeOption[] = (data ?? []).map(
        (e: { id: number; label: string; position?: string }) => ({
          id: e.id,
          label: e.label,
          position: e.position,
        })
      );
      setEmployeeOptions(options);
      // Select the last added employee (most recent)
      if (options.length > 0) {
        const lastOption = options[options.length - 1]!;
        setSelectedEmployee(lastOption);
        setValue("employeeId", lastOption.id);
      }
    }).catch(() => {});

    setEmployeeModalOpen(false);

    window.dispatchEvent(
      new CustomEvent("refine-notification", {
        detail: {
          message: t("users.notifyEmployeeCreated"),
          type: "success",
        },
      })
    );
  };

  // ─── Full validation ───
  const validate = async (values: UserFormValues): Promise<boolean> => {
    let valid = true;

    // Login: required, format, uniqueness
    if (!values.login.trim()) {
      setError("login", { message: t("validation.loginRequired") });
      valid = false;
    } else if (!LOGIN_RE.test(values.login.trim())) {
      setError("login", { message: t("validation.loginFormat") });
      valid = false;
    } else if (!isEdit) {
      // Check uniqueness via API
      try {
        const resp = await axiosInstance.get<{ exists: boolean }>(
          `/users/check-login?login=${encodeURIComponent(values.login.trim())}`
        );
        if (resp.data.exists) {
          setError("login", { message: t("validation.loginTaken") });
          valid = false;
        }
      } catch {
        // If check fails, allow submit and let server validate
      }
    }

    // Email: required, format
    if (!values.email.trim()) {
      setError("email", { message: t("validation.emailRequired") });
      valid = false;
    } else if (!EMAIL_RE.test(values.email.trim())) {
      setError("email", { message: t("validation.emailFormat") });
      valid = false;
    }

    // Password (only for create)
    if (!isEdit) {
      if (!values.password) {
        setError("password", { message: t("validation.passwordRequired") });
        valid = false;
      } else if (values.password.length < 6) {
        setError("password", { message: t("validation.passwordMinLength") });
        valid = false;
      } else if (!/\d/.test(values.password)) {
        setError("password", { message: t("validation.passwordNeedDigit") });
        valid = false;
      } else if (!/[a-zA-Zа-яА-ЯёЁ]/.test(values.password)) {
        setError("password", { message: t("validation.passwordNeedLetter") });
        valid = false;
      }

      if (values.password && values.password !== values.confirmPassword) {
        setError("confirmPassword", { message: t("validation.passwordMismatch") });
        valid = false;
      } else if (!values.confirmPassword) {
        setError("confirmPassword", { message: t("validation.confirmPasswordRequired") });
        valid = false;
      }
    }

    // Roles: at least one
    if (values.roles.length === 0) {
      setError("roles", { message: t("validation.rolesRequired") });
      valid = false;
    }

    return valid;
  };

  const onSubmit = async (values: UserFormValues) => {
    if (!(await validate(values))) return;

    try {
      if (isEdit) {
        await axiosInstance.put(`/users/${user!.id}`, {
          login: values.login.trim(),
          email: values.email.trim(),
          roles: values.roles,
          employeeId: values.employeeId,
          isActive: values.isActive,
        });
      } else {
        await axiosInstance.post("/users", {
          login: values.login.trim(),
          email: values.email.trim(),
          password: values.password,
          roles: values.roles,
          employeeId: values.employeeId,
          isActive: values.isActive,
        });
      }
      window.dispatchEvent(
        new CustomEvent("refine-notification", {
          detail: {
            message: isEdit ? t("users.notifyUpdated") : t("users.notifyCreated"),
            type: "success",
          },
        })
      );
      onSaved();
      onClose();
    } catch (err: unknown) {
      const msg =
        (err as { response?: { data?: { message?: string } } })?.response?.data
          ?.message ?? t("users.saveError");
      window.dispatchEvent(
        new CustomEvent("refine-notification", {
          detail: { message: msg, type: "error" },
        })
      );
    }
  };

  const pwStrength = watchPassword ? getPasswordStrength(watchPassword) : null;

  return (
    <>
      <Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
        <DialogTitle>
          {isEdit ? t("users.modalTitleEdit") : t("users.modalTitleCreate")}
        </DialogTitle>
        <DialogContent>
          <Box
            component="form"
            id="user-form"
            onSubmit={handleSubmit(onSubmit)}
            sx={{ display: "flex", flexDirection: "column", gap: 2, pt: 1 }}
          >
            <Controller
              name="login"
              control={control}
              render={({ field }) => (
                <TextField
                  {...field}
                  label={t("users.labelLogin")}
                  error={!!errors.login}
                  helperText={errors.login?.message ?? t("users.loginHelperText")}
                  fullWidth
                  autoComplete="off"
                  data-cy="user-modal-login"
                />
              )}
            />

            <Controller
              name="email"
              control={control}
              render={({ field }) => (
                <TextField
                  {...field}
                  label={t("users.labelEmail")}
                  type="email"
                  error={!!errors.email}
                  helperText={errors.email?.message}
                  fullWidth
                  data-cy="user-modal-email"
                />
              )}
            />

            {!isEdit && (
              <>
                <Controller
                  name="password"
                  control={control}
                  render={({ field }) => (
                    <TextField
                      {...field}
                      label={t("users.labelPassword")}
                      type="password"
                      error={!!errors.password}
                      helperText={errors.password?.message ?? t("users.passwordHelperText")}
                      fullWidth
                      data-cy="user-modal-password"
                    />
                  )}
                />
                {pwStrength && watchPassword.length > 0 && (
                  <Alert
                    severity={pwStrength.color}
                    sx={{ py: 0, mt: -1 }}
                    data-cy="user-modal-password-strength"
                  >
                    {t("passwordStrength.label")} {pwStrength.label}
                  </Alert>
                )}
                <Controller
                  name="confirmPassword"
                  control={control}
                  render={({ field }) => (
                    <TextField
                      {...field}
                      label={t("users.labelConfirmPassword")}
                      type="password"
                      error={!!errors.confirmPassword}
                      helperText={errors.confirmPassword?.message}
                      fullWidth
                      data-cy="user-modal-confirm-password"
                    />
                  )}
                />
              </>
            )}

            {/* ─── Employee binding ─── */}
            <Divider>
              <Typography variant="caption" color="text.secondary">
                {t("users.employeeBinding")}
              </Typography>
            </Divider>

            <Controller
              name="employeeId"
              control={control}
              render={({ field }) => (
                <Autocomplete
                  options={employeeOptions}
                  getOptionLabel={(opt) => opt.label}
                  value={selectedEmployee}
                  onChange={(_e, newValue) => {
                    setSelectedEmployee(newValue);
                    field.onChange(newValue?.id ?? null);
                  }}
                  isOptionEqualToValue={(option, value) => option.id === value.id}
                  renderOption={(props, option) => {
                    const { key, ...rest } = props as React.HTMLAttributes<HTMLLIElement> & { key: string };
                    return (
                      <li key={key} {...rest}>
                        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
                          <Ava name={option.label} size={28} />
                          <Box>
                            <Typography variant="body2">{option.label}</Typography>
                            {option.position && (
                              <Typography variant="caption" color="text.secondary">
                                {option.position}
                              </Typography>
                            )}
                          </Box>
                        </Box>
                      </li>
                    );
                  }}
                  noOptionsText={t("users.employeeNotFound")}
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      label={t("users.labelEmployee")}
                      placeholder={t("users.employeePlaceholder")}
                      helperText={
                        selectedEmployee
                          ? t("users.employeeBound", { position: selectedEmployee.position ?? "—" })
                          : t("users.employeeHelperDefault")
                      }
                      data-cy="user-modal-employee"
                    />
                  )}
                  data-cy="user-modal-employee-autocomplete"
                />
              )}
            />

            <Button
              variant="outlined"
              size="small"
              startIcon={<PersonAddIcon />}
              onClick={() => setEmployeeModalOpen(true)}
              sx={{ alignSelf: "flex-start" }}
              data-cy="user-modal-create-employee-btn"
            >
              {t("users.createEmployee")}
            </Button>

            <Divider />

            <Controller
              name="roles"
              control={control}
              render={({ field }) => (
                <Autocomplete
                  multiple
                  options={ROLE_CODES.map((r) => r as string)}
                  getOptionLabel={(opt) =>
                    roleOptions.find((r) => r.code === opt)?.label ?? opt
                  }
                  value={field.value}
                  onChange={(_, v) => field.onChange(v)}
                  renderTags={(value, getTagProps) =>
                    value.map((code, index) => {
                      const role = roleOptions.find((r) => r.code === code);
                      return (
                        <Chip
                          {...getTagProps({ index })}
                          key={code}
                          label={role?.label ?? code}
                          size="small"
                          sx={{
                            bgcolor: role?.color,
                            color: "#fff",
                            fontWeight: 500,
                          }}
                        />
                      );
                    })
                  }
                  renderInput={(params) => (
                    <TextField
                      {...params}
                      label={t("users.labelRoles")}
                      error={!!errors.roles}
                      helperText={errors.roles?.message ?? t("users.rolesHelperText")}
                      data-cy="user-modal-roles"
                    />
                  )}
                />
              )}
            />

            <Controller
              name="isActive"
              control={control}
              render={({ field }) => (
                <FormControlLabel
                  control={
                    <Switch
                      checked={field.value}
                      onChange={(e) => field.onChange(e.target.checked)}
                      data-cy="user-modal-active-toggle"
                    />
                  }
                  label={
                    <Typography variant="body2">
                      {field.value ? t("common.active") : t("common.inactive")}
                    </Typography>
                  }
                />
              )}
            />
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 2 }}>
          <Button onClick={onClose}>{t("common.cancel")}</Button>
          <Button
            type="submit"
            form="user-form"
            variant="contained"
            disabled={isSubmitting}
            data-cy="user-modal-save-btn"
          >
            {isSubmitting ? t("common.saving") : t("common.save")}
          </Button>
        </DialogActions>
      </Dialog>

      {/* Nested: create employee inline */}
      <EmployeeModal
        open={employeeModalOpen}
        employee={null}
        onClose={() => setEmployeeModalOpen(false)}
        onSave={handleEmployeeCreated}
      />
    </>
  );
}
