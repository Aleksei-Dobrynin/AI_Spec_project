/**
 * M8.F01 — Employee Registry (Реестр сотрудников)
 * DataGrid with search, department filter, active toggle, stat cards.
 */
import { useState, useEffect, useMemo, useCallback } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import Chip from "@mui/material/Chip";
import FormControl from "@mui/material/FormControl";
import InputLabel from "@mui/material/InputLabel";
import Select from "@mui/material/Select";
import MenuItem from "@mui/material/MenuItem";
import InputAdornment from "@mui/material/InputAdornment";
import Switch from "@mui/material/Switch";
import FormControlLabel from "@mui/material/FormControlLabel";
import CircularProgress from "@mui/material/CircularProgress";
import Alert from "@mui/material/Alert";
import {
  DataGrid,
  type GridColDef,
  type GridRenderCellParams,
} from "@mui/x-data-grid";
import {
  Search as SearchIcon,
  PersonAdd as PersonAddIcon,
  People as PeopleIcon,
  CheckCircle as ActiveIcon,
  Cancel as InactiveIcon,
} from "@mui/icons-material";
import { Ava } from "@/components/common/Ava";
import { EmployeeModal } from "./EmployeeModal";
import { useDebounce } from "@/hooks/useDebounce";
import { formatDate } from "@/utils/formatDate";
import type { IEmployeeFull } from "@/types/models/organization";
import { axiosInstance } from "@/providers/axiosInstance";

interface DeptFlat {
  id: number;
  name: string;
}

// ─── Stat card component ───
function StatCard({
  label,
  value,
  color = "primary.main",
  icon,
}: {
  label: string;
  value: number;
  color?: string;
  icon: React.ReactNode;
}) {
  return (
    <Card sx={{ flex: 1, minWidth: 160 }}>
      <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
        <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
          <Box>
            <Typography variant="caption" color="text.secondary">
              {label}
            </Typography>
            <Typography variant="h5" fontWeight={700} color={color}>
              {value}
            </Typography>
          </Box>
          <Box sx={{ color, opacity: 0.7 }}>{icon}</Box>
        </Box>
      </CardContent>
    </Card>
  );
}

export function EmployeeList() {
  const { t } = useTranslation();
  const [employees, setEmployees] = useState<IEmployeeFull[]>([]);
  const [departments, setDepartments] = useState<DeptFlat[]>([]);
  const [isLoading, setIsLoading] = useState(true);
  const [isError, setIsError] = useState(false);
  const [search, setSearch] = useState("");
  const [departmentFilter, setDepartmentFilter] = useState<number | "">("");
  const [showActive, setShowActive] = useState(true);
  const debouncedSearch = useDebounce(search, 300);

  // Modal state
  const [modalOpen, setModalOpen] = useState(false);
  const [editingEmployee, setEditingEmployee] = useState<IEmployeeFull | null>(null);

  // Fetch employees from API
  const fetchEmployees = useCallback(async () => {
    setIsLoading(true);
    setIsError(false);
    try {
      const [empRes, deptRes] = await Promise.all([
        axiosInstance.get("/employees", { params: { page: 1, pageSize: 500 } }),
        axiosInstance.get("/departments"),
      ]);
      setEmployees(empRes.data.items ?? empRes.data ?? []);
      setDepartments(deptRes.data.items ?? deptRes.data ?? []);
    } catch {
      setIsError(true);
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchEmployees();
  }, [fetchEmployees]);

  // ─── Columns (with t()) ───
  const columns: GridColDef[] = useMemo(
    () => [
      {
        field: "avatar",
        headerName: "",
        width: 56,
        sortable: false,
        filterable: false,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) => (
          <Box sx={{ display: "flex", alignItems: "center", height: "100%" }}>
            <Ava
              name={`${params.row.lastName} ${params.row.firstName}`}
              avatarUrl={params.row.avatarUrl}
              size={32}
            />
          </Box>
        ),
      },
      {
        field: "fullName",
        headerName: t("employees.colFullName"),
        flex: 1,
        minWidth: 200,
        valueGetter: (_value: unknown, row: IEmployeeFull) =>
          `${row.lastName} ${row.firstName}${row.middleName ? ` ${row.middleName}` : ""}`,
      },
      {
        field: "position",
        headerName: t("employees.colPosition"),
        flex: 1,
        minWidth: 180,
      },
      {
        field: "departmentName",
        headerName: t("employees.colDepartment"),
        flex: 1,
        minWidth: 160,
      },
      {
        field: "phone",
        headerName: t("employees.colPhone"),
        width: 160,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) =>
          params.row.phone || "—",
      },
      {
        field: "email",
        headerName: t("employees.colEmail"),
        width: 200,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) =>
          params.row.email || "—",
      },
      {
        field: "specializations",
        headerName: t("employees.colSpecializations"),
        width: 200,
        sortable: false,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) => (
          <Box sx={{ display: "flex", gap: 0.5, flexWrap: "wrap", alignItems: "center", height: "100%" }}>
            {params.row.specializations.length === 0 ? (
              <Typography variant="caption" color="text.secondary">—</Typography>
            ) : (
              params.row.specializations.map((s) => (
                <Chip key={s.id} label={s.name} size="small" variant="outlined" />
              ))
            )}
          </Box>
        ),
      },
      {
        field: "hireDate",
        headerName: t("employees.colHireDate"),
        width: 120,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) =>
          params.row.hireDate ? formatDate(params.row.hireDate) : "—",
      },
      {
        field: "isActive",
        headerName: t("employees.colStatus"),
        width: 100,
        renderCell: (params: GridRenderCellParams<IEmployeeFull>) =>
          params.row.isActive ? (
            <Chip label={t("employees.statusActive")} size="small" color="success" variant="outlined" />
          ) : (
            <Chip label={t("employees.statusFired")} size="small" color="error" variant="outlined" />
          ),
      },
    ],
    [t]
  );

  // Filter logic
  const filteredEmployees = useMemo(() => {
    let result = employees;

    // Active filter
    if (showActive) {
      result = result.filter((e) => e.isActive);
    }

    // Department filter
    if (departmentFilter !== "") {
      result = result.filter((e) => e.departmentId === departmentFilter);
    }

    // Search filter
    if (debouncedSearch.trim()) {
      const q = debouncedSearch.toLowerCase();
      result = result.filter(
        (e) =>
          `${e.lastName} ${e.firstName} ${e.middleName ?? ""}`
            .toLowerCase()
            .includes(q) ||
          (e.position ?? "").toLowerCase().includes(q) ||
          (e.email ?? "").toLowerCase().includes(q) ||
          (e.phone ?? "").includes(q)
      );
    }

    return result;
  }, [employees, debouncedSearch, departmentFilter, showActive]);

  // Stats
  const totalActive = employees.filter((e) => e.isActive).length;
  const totalInactive = employees.filter((e) => !e.isActive).length;

  const handleRowClick = (params: { row: IEmployeeFull }) => {
    setEditingEmployee(params.row);
    setModalOpen(true);
  };

  const handleCreate = () => {
    setEditingEmployee(null);
    setModalOpen(true);
  };

  const handleModalSave = async () => {
    setModalOpen(false);
    await fetchEmployees();
  };

  if (isLoading) {
    return (
      <Box sx={{ p: 3, display: "flex", justifyContent: "center" }}>
        <CircularProgress />
      </Box>
    );
  }

  if (isError) {
    return (
      <Box sx={{ p: 3 }}>
        <Alert severity="error">{t("common.loadError", "Ошибка загрузки")}</Alert>
      </Box>
    );
  }

  return (
    <Box sx={{ p: 3 }}>
      {/* Header */}
      <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", mb: 3 }}>
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <PeopleIcon color="primary" />
          <Typography variant="h5" fontWeight={600}>
            {t("employees.title")}
          </Typography>
        </Box>
        <Button
          variant="contained"
          startIcon={<PersonAddIcon />}
          onClick={handleCreate}
          data-cy="employee-create-btn"
        >
          {t("employees.createBtn")}
        </Button>
      </Box>

      {/* Stat cards */}
      <Box sx={{ display: "flex", gap: 2, mb: 3, flexWrap: "wrap" }}>
        <StatCard
          label={t("employees.statTotal")}
          value={employees.length}
          icon={<PeopleIcon sx={{ fontSize: 32 }} />}
        />
        <StatCard
          label={t("employees.statActive")}
          value={totalActive}
          color="success.main"
          icon={<ActiveIcon sx={{ fontSize: 32 }} />}
        />
        <StatCard
          label={t("employees.statInactive")}
          value={totalInactive}
          color="error.main"
          icon={<InactiveIcon sx={{ fontSize: 32 }} />}
        />
      </Box>

      {/* Filters */}
      <Card sx={{ mb: 3 }}>
        <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
          <Box sx={{ display: "flex", gap: 2, alignItems: "center", flexWrap: "wrap" }}>
            <TextField
              placeholder={t("employees.searchPlaceholder")}
              value={search}
              onChange={(e) => setSearch(e.target.value)}
              sx={{ flex: 1, minWidth: 250 }}
              slotProps={{
                input: {
                  startAdornment: (
                    <InputAdornment position="start">
                      <SearchIcon color="action" />
                    </InputAdornment>
                  ),
                },
              }}
              data-cy="employee-search-input"
            />
            <FormControl size="small" sx={{ minWidth: 200 }}>
              <InputLabel>{t("employees.deptFilter")}</InputLabel>
              <Select
                value={departmentFilter}
                onChange={(e) => setDepartmentFilter(e.target.value as number | "")}
                label={t("employees.deptFilter")}
                data-cy="employee-dept-filter"
              >
                <MenuItem value="">{t("employees.allDepts")}</MenuItem>
                {departments.map((d) => (
                  <MenuItem key={d.id} value={d.id}>
                    {d.name}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
            <FormControlLabel
              control={
                <Switch
                  checked={showActive}
                  onChange={(e) => setShowActive(e.target.checked)}
                  data-cy="employee-active-toggle"
                />
              }
              label={t("employees.onlyActive")}
            />
          </Box>
        </CardContent>
      </Card>

      {/* DataGrid */}
      <Card>
        <DataGrid
          rows={filteredEmployees}
          columns={columns}
          autoHeight
          disableRowSelectionOnClick
          onRowClick={handleRowClick}
          pageSizeOptions={[20, 50, 100]}
          initialState={{
            pagination: { paginationModel: { pageSize: 20 } },
          }}
          sx={{
            border: 0,
            "& .MuiDataGrid-row": { cursor: "pointer" },
            "& .MuiDataGrid-cell:focus": { outline: "none" },
          }}
          localeText={{
            noRowsLabel: t("employees.noRows"),
          }}
          data-cy="employee-data-grid"
        />
      </Card>

      {/* Employee Modal */}
      <EmployeeModal
        open={modalOpen}
        employee={editingEmployee}
        onClose={() => setModalOpen(false)}
        onSave={handleModalSave}
      />
    </Box>
  );
}
