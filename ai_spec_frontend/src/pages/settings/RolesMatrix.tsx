import { useState, useEffect, useCallback, useMemo } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import Chip from "@mui/material/Chip";
import Table from "@mui/material/Table";
import TableBody from "@mui/material/TableBody";
import TableCell from "@mui/material/TableCell";
import TableContainer from "@mui/material/TableContainer";
import TableHead from "@mui/material/TableHead";
import TableRow from "@mui/material/TableRow";
import Checkbox from "@mui/material/Checkbox";
import Paper from "@mui/material/Paper";
import Breadcrumbs from "@mui/material/Breadcrumbs";
import Link from "@mui/material/Link";
import CircularProgress from "@mui/material/CircularProgress";
import { Save } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { axiosInstance } from "@/providers/axiosInstance";

interface Role {
  id: number;
  name: string;
  code: string;
}

interface Permission {
  id: number;
  name: string;
  code: string;
  group: string;
}

interface MatrixData {
  roles: Role[];
  permissions: Permission[];
  assignments: Record<string, boolean>; // "roleId:permId" -> true/false
}

const ROLE_LABEL_KEYS: Record<string, string> = {
  admin: "roles.admin",
  manager: "roles.manager",
  architect: "roles.architect",
  office: "roles.office",
  sales: "roles.sales",
};

interface PermGroupDef {
  group: string;
  labelKey: string;
  permissions: { code: string; labelKey: string }[];
}

const PERMISSION_GROUPS_DEF: PermGroupDef[] = [
  {
    group: "objects",
    labelKey: "roles.permGroup.objects",
    permissions: [
      { code: "objects.view", labelKey: "roles.perm.view" },
      { code: "objects.create", labelKey: "roles.perm.create" },
      { code: "objects.edit", labelKey: "roles.perm.edit" },
      { code: "objects.delete", labelKey: "roles.perm.delete" },
    ],
  },
  {
    group: "contracts",
    labelKey: "roles.permGroup.contracts",
    permissions: [
      { code: "contracts.view", labelKey: "roles.perm.view" },
      { code: "contracts.create", labelKey: "roles.perm.create" },
      { code: "contracts.edit", labelKey: "roles.perm.edit" },
      { code: "contracts.delete", labelKey: "roles.perm.delete" },
    ],
  },
  {
    group: "counterparties",
    labelKey: "roles.permGroup.counterparties",
    permissions: [
      { code: "counterparties.view", labelKey: "roles.perm.view" },
      { code: "counterparties.create", labelKey: "roles.perm.create" },
      { code: "counterparties.edit", labelKey: "roles.perm.edit" },
    ],
  },
  {
    group: "tasks",
    labelKey: "roles.permGroup.tasks",
    permissions: [
      { code: "tasks.view", labelKey: "roles.perm.view" },
      { code: "tasks.create", labelKey: "roles.perm.create" },
      { code: "tasks.edit", labelKey: "roles.perm.edit" },
    ],
  },
  {
    group: "finance",
    labelKey: "roles.permGroup.finance",
    permissions: [
      { code: "finance.view", labelKey: "roles.perm.view" },
      { code: "finance.create", labelKey: "roles.perm.create" },
      { code: "finance.edit", labelKey: "roles.perm.edit" },
    ],
  },
  {
    group: "employees",
    labelKey: "roles.permGroup.employees",
    permissions: [
      { code: "employees.view", labelKey: "roles.perm.view" },
      { code: "employees.create", labelKey: "roles.perm.create" },
      { code: "employees.edit", labelKey: "roles.perm.edit" },
    ],
  },
  {
    group: "system",
    labelKey: "roles.permGroup.system",
    permissions: [
      { code: "system.settings", labelKey: "roles.perm.settings" },
      { code: "system.audit", labelKey: "roles.perm.audit" },
    ],
  },
];

const ROLES_ORDER = ["admin", "manager", "architect", "office", "sales"];

// Admin always has system permissions and they can't be unchecked
const ADMIN_LOCKED_PERMISSIONS = ["system.settings", "system.audit"];

export function RolesMatrix() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [matrix, setMatrix] = useState<Record<string, boolean>>({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [dirty, setDirty] = useState(false);

  const permissionGroups = useMemo(
    () =>
      PERMISSION_GROUPS_DEF.map((g) => ({
        group: g.group,
        label: t(g.labelKey),
        permissions: g.permissions.map((p) => ({
          code: p.code,
          label: t(p.labelKey),
        })),
      })),
    [t]
  );

  const loadMatrix = useCallback(async () => {
    try {
      setLoading(true);
      const { data } = await axiosInstance.get<MatrixData>(
        "/roles/matrix"
      );
      setMatrix(data.assignments);
    } catch {
      // Fallback: initialize with default admin-has-all
      const defaults: Record<string, boolean> = {};
      PERMISSION_GROUPS_DEF.forEach((g) =>
        g.permissions.forEach((p) =>
          ROLES_ORDER.forEach((r) => {
            const key = `${r}:${p.code}`;
            defaults[key] = r === "admin";
          })
        )
      );
      setMatrix(defaults);
    } finally {
      setLoading(false);
    }
  }, []);

  useEffect(() => {
    loadMatrix();
  }, [loadMatrix]);

  const toggle = (roleCode: string, permCode: string) => {
    // Admin system permissions are locked
    if (
      roleCode === "admin" &&
      ADMIN_LOCKED_PERMISSIONS.includes(permCode)
    ) {
      return;
    }
    const key = `${roleCode}:${permCode}`;
    setMatrix((prev) => ({ ...prev, [key]: !prev[key] }));
    setDirty(true);
  };

  const handleSave = async () => {
    try {
      setSaving(true);
      await axiosInstance.put("/roles/matrix", { assignments: matrix });
      setDirty(false);
      window.dispatchEvent(
        new CustomEvent("refine-notification", {
          detail: { message: t("roles.notifySaved"), type: "success" },
        })
      );
    } catch {
      window.dispatchEvent(
        new CustomEvent("refine-notification", {
          detail: { message: t("roles.notifyError"), type: "error" },
        })
      );
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return (
      <Box sx={{ display: "flex", justifyContent: "center", mt: 8 }}>
        <CircularProgress />
      </Box>
    );
  }

  return (
    <Box>
      {/* Breadcrumb */}
      <Breadcrumbs sx={{ mb: 2 }}>
        <Link
          underline="hover"
          color="inherit"
          sx={{ cursor: "pointer" }}
          onClick={() => navigate("/settings/roles")}
        >
          {t("common.settings")}
        </Link>
        <Typography color="text.primary">{t("roles.breadcrumb")}</Typography>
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
            {t("roles.title")}
          </Typography>
          <Chip
            label={`M10.F03 · ${t("common.phase")} 0`}
            size="small"
            variant="outlined"
            color="primary"
          />
        </Box>
        <Button
          variant="contained"
          startIcon={<Save size={18} />}
          onClick={handleSave}
          disabled={!dirty || saving}
          data-cy="roles-matrix-save-btn"
        >
          {saving ? t("common.saving") : t("common.save")}
        </Button>
      </Box>

      {/* Matrix Table */}
      <TableContainer component={Paper} sx={{ maxHeight: "calc(100vh - 200px)" }}>
        <Table stickyHeader size="small">
          <TableHead>
            <TableRow>
              <TableCell
                sx={{
                  fontWeight: 700,
                  minWidth: 200,
                  position: "sticky",
                  left: 0,
                  zIndex: 3,
                  bgcolor: "background.paper",
                }}
              >
                {t("roles.colPermission")}
              </TableCell>
              {ROLES_ORDER.map((roleCode) => (
                <TableCell
                  key={roleCode}
                  align="center"
                  sx={{ fontWeight: 700, minWidth: 130 }}
                >
                  {t(ROLE_LABEL_KEYS[roleCode]!)}
                </TableCell>
              ))}
            </TableRow>
          </TableHead>
          <TableBody>
            {permissionGroups.map((group) => (
              <>
                {/* Group header */}
                <TableRow key={`group-${group.group}`}>
                  <TableCell
                    colSpan={ROLES_ORDER.length + 1}
                    sx={{
                      fontWeight: 700,
                      bgcolor: "action.hover",
                      position: "sticky",
                      left: 0,
                    }}
                  >
                    {group.label}
                  </TableCell>
                </TableRow>
                {/* Permission rows */}
                {group.permissions.map((perm) => (
                  <TableRow key={perm.code} hover>
                    <TableCell
                      sx={{
                        pl: 4,
                        position: "sticky",
                        left: 0,
                        bgcolor: "background.paper",
                        zIndex: 1,
                      }}
                    >
                      {perm.label}
                    </TableCell>
                    {ROLES_ORDER.map((roleCode) => {
                      const key = `${roleCode}:${perm.code}`;
                      const checked = !!matrix[key];
                      const locked =
                        roleCode === "admin" &&
                        ADMIN_LOCKED_PERMISSIONS.includes(perm.code);

                      return (
                        <TableCell key={key} align="center">
                          <Checkbox
                            checked={locked || checked}
                            disabled={locked}
                            onChange={() => toggle(roleCode, perm.code)}
                            size="small"
                            data-cy={`roles-matrix-${roleCode}-${perm.code}`}
                          />
                        </TableCell>
                      );
                    })}
                  </TableRow>
                ))}
              </>
            ))}
          </TableBody>
        </Table>
      </TableContainer>
    </Box>
  );
}
