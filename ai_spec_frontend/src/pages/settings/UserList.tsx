import { useState, useEffect, useCallback, useMemo } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Chip from "@mui/material/Chip";
import Card from "@mui/material/Card";
import Switch from "@mui/material/Switch";
import Breadcrumbs from "@mui/material/Breadcrumbs";
import Link from "@mui/material/Link";
import InputAdornment from "@mui/material/InputAdornment";
import MenuItem from "@mui/material/MenuItem";
import { DataGrid, type GridColDef } from "@mui/x-data-grid";
import { Plus, Search } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { axiosInstance } from "@/providers/axiosInstance";
import { UserModal, type UserData } from "./UserModal";

const ROLE_COLORS: Record<string, string> = {
  admin: "#ef4444",
  manager: "#f59e0b",
  architect: "#4f8cff",
  office: "#22c55e",
  sales: "#7c5cfc",
};

const ROLE_KEYS: Record<string, string> = {
  admin: "roles.admin",
  manager: "roles.manager",
  architect: "roles.architect",
  office: "roles.office",
  sales: "roles.sales",
};

interface UserRow {
  id: number;
  login: string;
  email: string;
  roles: string[];
  employeeId: number | null;
  employeeName: string;
  isActive: boolean;
}

interface Stats {
  total: number;
  active: number;
  byRole: Record<string, number>;
}

function StatCard({
  label,
  value,
  color,
}: {
  label: string;
  value: number;
  color?: string;
}) {
  return (
    <Card sx={{ p: 2, flex: 1, minWidth: 120 }}>
      <Typography variant="caption" color="text.secondary">
        {label}
      </Typography>
      <Typography
        variant="h5"
        sx={{ fontWeight: 700, color: color || "text.primary" }}
      >
        {value}
      </Typography>
    </Card>
  );
}

export function UserList() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [rows, setRows] = useState<UserRow[]>([]);
  const [stats, setStats] = useState<Stats>({
    total: 0,
    active: 0,
    byRole: {},
  });
  const [loading, setLoading] = useState(true);
  const [search, setSearch] = useState("");
  const [roleFilter, setRoleFilter] = useState("");
  const [modalOpen, setModalOpen] = useState(false);
  const [editUser, setEditUser] = useState<UserData | null>(null);

  const loadUsers = useCallback(async () => {
    try {
      setLoading(true);
      const params: Record<string, string> = {};
      if (search) params["filter.search"] = search;
      if (roleFilter) params["filter.role"] = roleFilter;

      const { data } = await axiosInstance.get("/users", { params });
      const items: UserRow[] = data.items ?? data;
      setRows(items);

      // Compute stats
      const active = items.filter((u) => u.isActive).length;
      const byRole: Record<string, number> = {};
      items.forEach((u) =>
        u.roles.forEach((r) => {
          byRole[r] = (byRole[r] ?? 0) + 1;
        })
      );
      setStats({ total: items.length, active, byRole });
    } catch {
      // If API unavailable, show empty
      setRows([]);
    } finally {
      setLoading(false);
    }
  }, [search, roleFilter]);

  useEffect(() => {
    loadUsers();
  }, [loadUsers]);

  const handleCreate = () => {
    setEditUser(null);
    setModalOpen(true);
  };

  const handleEdit = (user: UserRow) => {
    setEditUser({
      id: user.id,
      login: user.login,
      email: user.email,
      roles: user.roles,
      employeeId: user.employeeId,
      isActive: user.isActive,
    });
    setModalOpen(true);
  };

  const columns: GridColDef<UserRow>[] = useMemo(
    () => [
      {
        field: "login",
        headerName: t("users.colLogin"),
        flex: 1,
        minWidth: 140,
      },
      {
        field: "email",
        headerName: t("users.colEmail"),
        flex: 1,
        minWidth: 180,
      },
      {
        field: "employeeName",
        headerName: t("users.colEmployee"),
        flex: 1,
        minWidth: 160,
      },
      {
        field: "roles",
        headerName: t("users.colRoles"),
        flex: 1.5,
        minWidth: 200,
        sortable: false,
        renderCell: (params) => (
          <Box sx={{ display: "flex", gap: 0.5, flexWrap: "wrap" }}>
            {params.value.map((role: string) => (
              <Chip
                key={role}
                label={t(ROLE_KEYS[role] ?? role)}
                size="small"
                sx={{
                  bgcolor: ROLE_COLORS[role] ?? "#888",
                  color: "#fff",
                  fontWeight: 500,
                  fontSize: "0.7rem",
                }}
              />
            ))}
          </Box>
        ),
      },
      {
        field: "isActive",
        headerName: t("users.colActive"),
        width: 100,
        renderCell: (params) => (
          <Switch checked={params.value} size="small" disabled />
        ),
      },
      {
        field: "actions",
        headerName: "",
        width: 100,
        sortable: false,
        renderCell: (params) => (
          <Button
            size="small"
            onClick={() => handleEdit(params.row)}
            data-cy={`user-list-edit-${params.row.id}`}
          >
            {t("users.editBtn")}
          </Button>
        ),
      },
    ],
    // eslint-disable-next-line react-hooks/exhaustive-deps
    [t]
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
        <Typography color="text.primary">{t("users.breadcrumb")}</Typography>
      </Breadcrumbs>

      {/* Header */}
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          justifyContent: "space-between",
          mb: 3,
          flexWrap: "wrap",
          gap: 1,
        }}
      >
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <Typography variant="h5" sx={{ fontWeight: 600 }}>
            {t("users.title")}
          </Typography>
          <Chip
            label={`M10.F01 · ${t("common.phase")} 0`}
            size="small"
            variant="outlined"
            color="primary"
          />
        </Box>
        <Button
          variant="contained"
          startIcon={<Plus size={18} />}
          onClick={handleCreate}
          data-cy="user-list-create-btn"
        >
          {t("users.createBtn")}
        </Button>
      </Box>

      {/* Stat cards */}
      <Box sx={{ display: "flex", gap: 2, mb: 3, flexWrap: "wrap" }}>
        <StatCard label={t("users.statTotal")} value={stats.total} />
        <StatCard label={t("users.statActive")} value={stats.active} color="#22c55e" />
        {Object.entries(stats.byRole).map(([role, count]) => (
          <StatCard
            key={role}
            label={t(ROLE_KEYS[role] ?? role)}
            value={count}
            color={ROLE_COLORS[role]}
          />
        ))}
      </Box>

      {/* Filters */}
      <Box sx={{ display: "flex", gap: 2, mb: 2, flexWrap: "wrap" }}>
        <TextField
          placeholder={t("users.searchPlaceholder")}
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={{ minWidth: 260 }}
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <Search size={18} />
              </InputAdornment>
            ),
          }}
          data-cy="user-list-search"
        />
        <TextField
          select
          label={t("users.roleFilter")}
          value={roleFilter}
          onChange={(e) => setRoleFilter(e.target.value)}
          sx={{ minWidth: 180 }}
          data-cy="user-list-role-filter"
        >
          <MenuItem value="">{t("common.allRoles")}</MenuItem>
          {Object.entries(ROLE_KEYS).map(([code, key]) => (
            <MenuItem key={code} value={code}>
              {t(key)}
            </MenuItem>
          ))}
        </TextField>
      </Box>

      {/* Table */}
      <Card>
        <DataGrid
          rows={rows}
          columns={columns}
          loading={loading}
          autoHeight
          pageSizeOptions={[20, 50, 100]}
          initialState={{
            pagination: { paginationModel: { pageSize: 20 } },
          }}
          disableRowSelectionOnClick
          sx={{
            border: "none",
            "& .MuiDataGrid-cell": { py: 1 },
          }}
          data-cy="user-list-table"
        />
      </Card>

      <UserModal
        open={modalOpen}
        onClose={() => setModalOpen(false)}
        onSaved={loadUsers}
        user={editUser}
      />
    </Box>
  );
}
