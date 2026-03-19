/**
 * M8.F03 — Company Card (Карточка компании)
 * View/edit toggle, inline bank accounts table.
 */
import { useState, useEffect, type FormEvent } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import IconButton from "@mui/material/IconButton";
import Divider from "@mui/material/Divider";
import Grid from "@mui/material/Grid";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Radio from "@mui/material/Radio";
import Select from "@mui/material/Select";
import MenuItem from "@mui/material/MenuItem";
import Chip from "@mui/material/Chip";
import Alert from "@mui/material/Alert";
import Autocomplete from "@mui/material/Autocomplete";
import CircularProgress from "@mui/material/CircularProgress";
import {
  Edit as EditIcon,
  Save as SaveIcon,
  Close as CloseIcon,
  Add as AddIcon,
  Delete as DeleteIcon,
  Business as BusinessIcon,
} from "@mui/icons-material";
import type { ICompany, IBankAccount, IEmployeeLookup } from "@/types/models/organization";
import { axiosInstance } from "@/providers/axiosInstance";

interface CurrencyOption {
  id: number;
  code: string;
  name: string;
}

export function CompanyCard() {
  const { t } = useTranslation();
  const [editing, setEditing] = useState(false);
  const [saving, setSaving] = useState(false);
  const [success, setSuccess] = useState(false);

  // Loading / error state
  const [isLoading, setIsLoading] = useState(true);
  const [isError, setIsError] = useState(false);

  // Company form state
  const [company, setCompany] = useState<ICompany | null>(null);
  const [draft, setDraft] = useState<ICompany | null>(null);

  // Bank accounts state
  const [accounts, setAccounts] = useState<IBankAccount[]>([]);
  const [draftAccounts, setDraftAccounts] = useState<IBankAccount[]>([]);

  // Employee lookup for head of org
  const [employeeLookup, setEmployeeLookup] = useState<IEmployeeLookup[]>([]);

  // Currency options from API
  const [currencyOptions, setCurrencyOptions] = useState<CurrencyOption[]>([]);

  // Fetch company data + lookups on mount
  useEffect(() => {
    const fetchData = async () => {
      setIsLoading(true);
      setIsError(false);
      try {
        const [companyRes, lookupRes, currencyRes] = await Promise.all([
          axiosInstance.get("/company"),
          axiosInstance.get("/employees/lookup"),
          axiosInstance.get("/refs/fin_ref_currency"),
        ]);

        const companyData = companyRes.data;
        setCompany(companyData);
        setDraft({ ...companyData });
        setAccounts(companyData.bankAccounts ?? []);
        setDraftAccounts((companyData.bankAccounts ?? []).map((a: IBankAccount) => ({ ...a })));

        setEmployeeLookup(lookupRes.data ?? []);
        setCurrencyOptions(currencyRes.data ?? []);
      } catch {
        setIsError(true);
      } finally {
        setIsLoading(false);
      }
    };
    fetchData();
  }, []);

  const startEditing = () => {
    if (!company) return;
    setDraft({ ...company });
    setDraftAccounts(accounts.map((a) => ({ ...a })));
    setEditing(true);
    setSuccess(false);
  };

  const cancelEditing = () => {
    setEditing(false);
  };

  const handleSave = async (e: FormEvent) => {
    e.preventDefault();
    if (!draft) return;
    setSaving(true);
    try {
      const payload = {
        ...draft,
        bankAccounts: draftAccounts,
      };
      const { data } = await axiosInstance.put("/company", payload);
      const updatedCompany = data;
      setCompany(updatedCompany);
      setAccounts(updatedCompany.bankAccounts ?? draftAccounts);
      setDraft({ ...updatedCompany });
      setEditing(false);
      setSuccess(true);
      setTimeout(() => setSuccess(false), 3000);
    } catch {
      // Could add error handling here
    } finally {
      setSaving(false);
    }
  };

  const updateDraft = (field: keyof ICompany, value: string) => {
    setDraft((prev) => prev ? ({ ...prev, [field]: value }) : prev);
  };

  // Bank account operations
  const addAccount = () => {
    const newId = Math.max(0, ...draftAccounts.map((a) => a.id)) + 1;
    setDraftAccounts((prev) => [
      ...prev,
      {
        id: newId,
        bankName: "",
        bankAccount: "",
        bik: "",
        currencyId: currencyOptions.length > 0 ? currencyOptions[0]!.id : 1,
        currencyCode: currencyOptions.length > 0 ? currencyOptions[0]!.code : "KGS",
        isPrimary: prev.length === 0,
        isActive: true,
      },
    ]);
  };

  const removeAccount = (id: number) => {
    setDraftAccounts((prev) => {
      const filtered = prev.filter((a) => a.id !== id);
      // If removed was primary, make first one primary
      if (filtered.length > 0 && !filtered.some((a) => a.isPrimary)) {
        filtered[0]!.isPrimary = true;
      }
      return filtered;
    });
  };

  const updateAccount = (id: number, field: keyof IBankAccount, value: string | boolean | number | null) => {
    setDraftAccounts((prev) =>
      prev.map((a) => (a.id === id ? { ...a, [field]: value } : a))
    );
  };

  const setPrimaryAccount = (id: number) => {
    setDraftAccounts((prev) =>
      prev.map((a) => ({ ...a, isPrimary: a.id === id }))
    );
  };

  // Read-only field row
  const InfoRow = ({ label, value }: { label: string; value: string }) => (
    <Box sx={{ mb: 2 }}>
      <Typography variant="caption" color="text.secondary">
        {label}
      </Typography>
      <Typography variant="body1">{value || "\u2014"}</Typography>
    </Box>
  );

  if (isLoading) {
    return (
      <Box sx={{ p: 3, display: "flex", justifyContent: "center" }}>
        <CircularProgress />
      </Box>
    );
  }

  if (isError || !company || !draft) {
    return (
      <Box sx={{ p: 3 }}>
        <Alert severity="error">{t("common.loadError", "\u041E\u0448\u0438\u0431\u043A\u0430 \u0437\u0430\u0433\u0440\u0443\u0437\u043A\u0438")}</Alert>
      </Box>
    );
  }

  const currentAccounts = editing ? draftAccounts : accounts;
  const currentCompany = editing ? draft : company;

  const selectedHead = employeeLookup.find((e) => e.id === draft.headOfOrgId) ?? null;

  return (
    <Box sx={{ p: 3, maxWidth: 1200 }}>
      {/* Page header */}
      <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", mb: 3 }}>
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <BusinessIcon color="primary" />
          <Typography variant="h5" fontWeight={600}>
            {t("company.title")}
          </Typography>
        </Box>
        {!editing ? (
          <Button
            variant="outlined"
            startIcon={<EditIcon />}
            onClick={startEditing}
            data-cy="company-edit-btn"
          >
            {t("company.editBtn")}
          </Button>
        ) : (
          <Box sx={{ display: "flex", gap: 1 }}>
            <Button
              variant="contained"
              startIcon={<SaveIcon />}
              onClick={handleSave}
              disabled={saving}
              data-cy="company-save-btn"
            >
              {saving ? t("common.saving") : t("company.saveBtn")}
            </Button>
            <Button
              variant="outlined"
              startIcon={<CloseIcon />}
              onClick={cancelEditing}
              data-cy="company-cancel-btn"
            >
              {t("company.cancelBtn")}
            </Button>
          </Box>
        )}
      </Box>

      {success && (
        <Alert severity="success" sx={{ mb: 2 }} data-cy="company-success-alert">
          {t("company.successAlert")}
        </Alert>
      )}

      {/* Company info card */}
      <Card sx={{ mb: 3 }}>
        <CardContent sx={{ p: 3 }}>
          <Typography variant="h6" sx={{ mb: 2 }}>
            {t("company.sectionMain")}
          </Typography>

          {editing ? (
            <Box component="form" onSubmit={handleSave}>
              <Grid container spacing={2}>
                <Grid size={{ xs: 12, md: 8 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldName")}
                    value={draft.name}
                    onChange={(e) => updateDraft("name", e.target.value)}
                    required
                    data-cy="company-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldShortName")}
                    value={draft.shortName}
                    onChange={(e) => updateDraft("shortName", e.target.value)}
                    data-cy="company-short-name-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldLegalForm")}
                    value={draft.legalFormName}
                    onChange={(e) => updateDraft("legalFormName", e.target.value)}
                    data-cy="company-legal-form-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldInn")}
                    value={draft.inn}
                    onChange={(e) => updateDraft("inn", e.target.value)}
                    inputProps={{ maxLength: 14 }}
                    helperText={t("company.innHelper")}
                    data-cy="company-inn-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldOkpo")}
                    value={draft.okpo}
                    onChange={(e) => updateDraft("okpo", e.target.value)}
                    data-cy="company-okpo-input"
                  />
                </Grid>
                <Grid size={{ xs: 12 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldAddress")}
                    value={draft.address}
                    onChange={(e) => updateDraft("address", e.target.value)}
                    data-cy="company-address-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <Autocomplete
                    options={employeeLookup}
                    getOptionLabel={(o) => o.label}
                    value={selectedHead}
                    onChange={(_e, val) =>
                      setDraft((prev) => prev ? ({
                        ...prev,
                        headOfOrgId: val?.id ?? null,
                        headOfOrgName: val?.label ?? "",
                      }) : prev)
                    }
                    renderInput={(params) => (
                      <TextField
                        {...params}
                        label={t("company.fieldHeadOfOrg")}
                        data-cy="company-head-input"
                      />
                    )}
                    renderOption={(props, option) => (
                      <li {...props} key={option.id}>
                        <Box>
                          <Typography variant="body2">{option.label}</Typography>
                          {option.position && (
                            <Typography variant="caption" color="text.secondary">
                              {option.position}
                            </Typography>
                          )}
                        </Box>
                      </li>
                    )}
                    isOptionEqualToValue={(opt, val) => opt.id === val.id}
                    noOptionsText={t("users.employeeNotFound")}
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldPhone")}
                    value={draft.phone}
                    onChange={(e) => updateDraft("phone", e.target.value)}
                    data-cy="company-phone-input"
                  />
                </Grid>
                <Grid size={{ xs: 12, md: 4 }}>
                  <TextField
                    fullWidth
                    label={t("company.fieldEmail")}
                    type="email"
                    value={draft.email}
                    onChange={(e) => updateDraft("email", e.target.value)}
                    data-cy="company-email-input"
                  />
                </Grid>
              </Grid>
            </Box>
          ) : (
            <Grid container spacing={2}>
              <Grid size={{ xs: 12, md: 8 }}>
                <InfoRow label={t("company.fieldName")} value={currentCompany.name} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldShortName")} value={currentCompany.shortName} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldLegalForm")} value={currentCompany.legalFormName} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldInn")} value={currentCompany.inn} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldOkpo")} value={currentCompany.okpo} />
              </Grid>
              <Grid size={{ xs: 12 }}>
                <InfoRow label={t("company.fieldAddress")} value={currentCompany.address} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldHeadOfOrg")} value={currentCompany.headOfOrgName} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldPhone")} value={currentCompany.phone} />
              </Grid>
              <Grid size={{ xs: 12, md: 4 }}>
                <InfoRow label={t("company.fieldEmail")} value={currentCompany.email} />
              </Grid>
            </Grid>
          )}
        </CardContent>
      </Card>

      {/* Bank accounts */}
      <Card>
        <CardContent sx={{ p: 3 }}>
          <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", mb: 2 }}>
            <Typography variant="h6">{t("company.sectionBank")}</Typography>
            {editing && (
              <Button
                size="small"
                startIcon={<AddIcon />}
                onClick={addAccount}
                data-cy="company-add-account-btn"
              >
                {t("company.addAccount")}
              </Button>
            )}
          </Box>

          <Divider sx={{ mb: 2 }} />

          {currentAccounts.length === 0 ? (
            <Typography color="text.secondary" sx={{ py: 2, textAlign: "center" }}>
              {t("company.noAccounts")}
            </Typography>
          ) : (
            <TableContainer>
              <Table size="small">
                <TableHead>
                  <TableRow>
                    <TableCell>{t("company.colPrimary")}</TableCell>
                    <TableCell>{t("company.colBank")}</TableCell>
                    <TableCell>{t("company.colAccountNumber")}</TableCell>
                    <TableCell>{t("company.colBic")}</TableCell>
                    <TableCell>{t("company.colCurrency")}</TableCell>
                    {editing && <TableCell width={48} />}
                  </TableRow>
                </TableHead>
                <TableBody>
                  {currentAccounts.map((acc) => (
                    <TableRow key={acc.id} data-cy={`company-account-row-${acc.id}`}>
                      <TableCell>
                        <Radio
                          checked={acc.isPrimary}
                          onChange={() => editing && setPrimaryAccount(acc.id)}
                          disabled={!editing}
                          size="small"
                          data-cy={`company-account-primary-${acc.id}`}
                        />
                      </TableCell>
                      <TableCell>
                        {editing ? (
                          <TextField
                            size="small"
                            value={acc.bankName}
                            onChange={(e) => updateAccount(acc.id, "bankName", e.target.value)}
                            placeholder={t("company.bankPlaceholder")}
                            data-cy={`company-account-bank-${acc.id}`}
                          />
                        ) : (
                          acc.bankName
                        )}
                      </TableCell>
                      <TableCell>
                        {editing ? (
                          <TextField
                            size="small"
                            value={acc.bankAccount}
                            onChange={(e) => updateAccount(acc.id, "bankAccount", e.target.value)}
                            placeholder={t("company.accountPlaceholder")}
                            data-cy={`company-account-number-${acc.id}`}
                          />
                        ) : (
                          <Typography sx={{ fontFamily: "monospace" }}>
                            {acc.bankAccount}
                          </Typography>
                        )}
                      </TableCell>
                      <TableCell>
                        {editing ? (
                          <TextField
                            size="small"
                            value={acc.bik}
                            onChange={(e) => updateAccount(acc.id, "bik", e.target.value)}
                            placeholder={t("company.bicPlaceholder")}
                            sx={{ width: 100 }}
                            data-cy={`company-account-bic-${acc.id}`}
                          />
                        ) : (
                          acc.bik
                        )}
                      </TableCell>
                      <TableCell>
                        {editing ? (
                          <Select
                            size="small"
                            value={acc.currencyCode}
                            onChange={(e) => {
                              const opt = currencyOptions.find((o) => o.code === e.target.value);
                              if (opt) {
                                setDraftAccounts((prev) =>
                                  prev.map((a) =>
                                    a.id === acc.id
                                      ? { ...a, currencyCode: opt.code, currencyId: opt.id }
                                      : a
                                  )
                                );
                              }
                            }}
                            sx={{ minWidth: 120 }}
                            data-cy={`company-account-currency-${acc.id}`}
                          >
                            {currencyOptions.map((opt) => (
                              <MenuItem key={opt.id} value={opt.code}>
                                {opt.code} ({opt.name})
                              </MenuItem>
                            ))}
                          </Select>
                        ) : (
                          <Chip label={acc.currencyCode} size="small" variant="outlined" />
                        )}
                      </TableCell>
                      {editing && (
                        <TableCell>
                          <IconButton
                            size="small"
                            color="error"
                            onClick={() => removeAccount(acc.id)}
                            data-cy={`company-account-delete-${acc.id}`}
                          >
                            <DeleteIcon fontSize="small" />
                          </IconButton>
                        </TableCell>
                      )}
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          )}
        </CardContent>
      </Card>
    </Box>
  );
}
