/**
 * M2.F01 — Counterparty Registry (Реестр контрагентов)
 * Tabs: Все / Организации / Физлица. Two DataGrids with search + delete.
 */
import { useState, useEffect, useCallback, useMemo } from "react";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import Tabs from "@mui/material/Tabs";
import Tab from "@mui/material/Tab";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import IconButton from "@mui/material/IconButton";
import Chip from "@mui/material/Chip";
import CircularProgress from "@mui/material/CircularProgress";
import Alert from "@mui/material/Alert";
import InputAdornment from "@mui/material/InputAdornment";
import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import DialogActions from "@mui/material/DialogActions";
import {
  DataGrid,
  type GridColDef,
  type GridRenderCellParams,
} from "@mui/x-data-grid";
import {
  Search as SearchIcon,
  Add as AddIcon,
  Delete as DeleteIcon,
  Business as BusinessIcon,
  Person as PersonIcon,
  PeopleAlt as PeopleAltIcon,
  AccountTree as AccountTreeIcon,
} from "@mui/icons-material";
import { OrgModal } from "./OrgModal";
import { PersonModal } from "./PersonModal";
import { useDebounce } from "@/hooks/useDebounce";
import { formatDate } from "@/utils/formatDate";
import { axiosInstance } from "@/providers/axiosInstance";
import type { ICptyOrgListDto, ICptyPersonListDto } from "@/types/models/counterparty";

// ── Stat card ────────────────────────────────────────────────────────────────

function StatCard({
  label,
  value,
  color = "primary.main",
  icon,
  dataCy,
}: {
  label: string;
  value: number;
  color?: string;
  icon: React.ReactNode;
  dataCy: string;
}) {
  return (
    <Card sx={{ flex: 1, minWidth: 150 }} data-cy={dataCy}>
      <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
        <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between" }}>
          <Box>
            <Typography variant="caption" color="text.secondary">{label}</Typography>
            <Typography variant="h5" fontWeight={700} color={color}>{value}</Typography>
          </Box>
          <Box sx={{ color, opacity: 0.7 }}>{icon}</Box>
        </Box>
      </CardContent>
    </Card>
  );
}

// ── TabPanel ─────────────────────────────────────────────────────────────────

function TabPanel({ children, value, index }: { children: React.ReactNode; value: number; index: number }) {
  return (
    <Box role="tabpanel" hidden={value !== index}>
      {value === index && children}
    </Box>
  );
}

// ── Main component ───────────────────────────────────────────────────────────

export function CounterpartyList() {
  const [tabIndex, setTabIndex] = useState(0);
  const [search, setSearch] = useState("");
  const debouncedSearch = useDebounce(search, 300);

  // Orgs state
  const [orgs, setOrgs] = useState<ICptyOrgListDto[]>([]);
  const [orgsTotal, setOrgsTotal] = useState(0);
  const [orgsLoading, setOrgsLoading] = useState(true);
  const [orgsError, setOrgsError] = useState(false);

  // Persons state
  const [persons, setPersons] = useState<ICptyPersonListDto[]>([]);
  const [personsTotal, setPersonsTotal] = useState(0);
  const [personsLoading, setPersonsLoading] = useState(true);
  const [personsError, setPersonsError] = useState(false);

  // Modal state
  const [orgModalOpen, setOrgModalOpen] = useState(false);
  const [editOrgId, setEditOrgId] = useState<number | undefined>(undefined);
  const [personModalOpen, setPersonModalOpen] = useState(false);
  const [editPersonId, setEditPersonId] = useState<number | undefined>(undefined);

  // Delete confirm state
  const [deleteConfirm, setDeleteConfirm] = useState<{
    open: boolean;
    type: "org" | "person";
    id: number;
    name: string;
  }>({ open: false, type: "org", id: 0, name: "" });
  const [deleting, setDeleting] = useState(false);

  // ── Fetch orgs ──────────────────────────────────────────────────────────────

  const fetchOrgs = useCallback(async (searchTerm: string) => {
    setOrgsLoading(true);
    setOrgsError(false);
    try {
      const params: Record<string, unknown> = { page: 1, pageSize: 200 };
      if (searchTerm) params["filter.search"] = searchTerm;
      const res = await axiosInstance.get("/counterparties/orgs", { params });
      const data = res.data;
      setOrgs(data.items ?? []);
      setOrgsTotal(data.total ?? 0);
    } catch {
      setOrgsError(true);
    } finally {
      setOrgsLoading(false);
    }
  }, []);

  // ── Fetch persons ───────────────────────────────────────────────────────────

  const fetchPersons = useCallback(async (searchTerm: string) => {
    setPersonsLoading(true);
    setPersonsError(false);
    try {
      const params: Record<string, unknown> = { page: 1, pageSize: 200 };
      if (searchTerm) params["filter.search"] = searchTerm;
      const res = await axiosInstance.get("/counterparties/persons", { params });
      const data = res.data;
      setPersons(data.items ?? []);
      setPersonsTotal(data.total ?? 0);
    } catch {
      setPersonsError(true);
    } finally {
      setPersonsLoading(false);
    }
  }, []);

  useEffect(() => { fetchOrgs(debouncedSearch); }, [fetchOrgs, debouncedSearch]);
  useEffect(() => { fetchPersons(debouncedSearch); }, [fetchPersons, debouncedSearch]);

  // ── Stats ────────────────────────────────────────────────────────────────────

  const withObjects = useMemo(
    () =>
      orgs.filter((o) => o.objectCount > 0).length +
      persons.filter((p) => p.objectCount > 0).length,
    [orgs, persons]
  );

  // ── Delete ───────────────────────────────────────────────────────────────────

  const handleDeleteConfirm = async () => {
    setDeleting(true);
    try {
      if (deleteConfirm.type === "org") {
        await axiosInstance.delete(`/counterparties/orgs/${deleteConfirm.id}`);
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Организация удалена", type: "success" },
        }));
        await fetchOrgs(debouncedSearch);
      } else {
        await axiosInstance.delete(`/counterparties/persons/${deleteConfirm.id}`);
        window.dispatchEvent(new CustomEvent("refine-notification", {
          detail: { message: "Физлицо удалено", type: "success" },
        }));
        await fetchPersons(debouncedSearch);
      }
    } catch {
      window.dispatchEvent(new CustomEvent("refine-notification", {
        detail: { message: "Ошибка удаления", type: "error" },
      }));
    } finally {
      setDeleting(false);
      setDeleteConfirm((s) => ({ ...s, open: false }));
    }
  };

  // ── Org columns ──────────────────────────────────────────────────────────────

  const orgColumns: GridColDef[] = useMemo(
    () => [
      {
        field: "name",
        headerName: "Наименование",
        flex: 1.5,
        minWidth: 200,
        renderCell: (params: GridRenderCellParams<ICptyOrgListDto>) => (
          <Box
            component="span"
            sx={{ color: "primary.main", cursor: "pointer", fontWeight: 500 }}
            onClick={() => { setEditOrgId(params.row.id); setOrgModalOpen(true); }}
          >
            {params.row.name}
          </Box>
        ),
      },
      { field: "shortName", headerName: "Краткое", flex: 1, minWidth: 120 },
      { field: "legalFormName", headerName: "ОПФ", width: 90 },
      { field: "inn", headerName: "ИНН", width: 150 },
      { field: "directorName", headerName: "Директор", flex: 1, minWidth: 160 },
      { field: "phone", headerName: "Телефон", width: 160 },
      { field: "email", headerName: "Email", width: 200 },
      {
        field: "objectCount",
        headerName: "Объектов",
        width: 100,
        renderCell: (params: GridRenderCellParams<ICptyOrgListDto>) => (
          <Chip
            label={params.row.objectCount}
            size="small"
            color={params.row.objectCount > 0 ? "primary" : "default"}
          />
        ),
      },
      {
        field: "actions",
        headerName: "",
        width: 60,
        sortable: false,
        renderCell: (params: GridRenderCellParams<ICptyOrgListDto>) => (
          <IconButton
            size="small"
            color="error"
            onClick={(e) => {
              e.stopPropagation();
              setDeleteConfirm({ open: true, type: "org", id: params.row.id, name: params.row.name });
            }}
          >
            <DeleteIcon fontSize="small" />
          </IconButton>
        ),
      },
    ],
    []
  );

  // ── Person columns ───────────────────────────────────────────────────────────

  const personColumns: GridColDef[] = useMemo(
    () => [
      {
        field: "fullName",
        headerName: "ФИО",
        flex: 1.5,
        minWidth: 200,
        valueGetter: (_: unknown, row: ICptyPersonListDto) =>
          `${row.lastName} ${row.firstName}${row.middleName ? ` ${row.middleName}` : ""}`,
        renderCell: (params: GridRenderCellParams<ICptyPersonListDto>) => (
          <Box
            component="span"
            sx={{ color: "primary.main", cursor: "pointer", fontWeight: 500 }}
            onClick={() => { setEditPersonId(params.row.id); setPersonModalOpen(true); }}
          >
            {`${params.row.lastName} ${params.row.firstName}${params.row.middleName ? ` ${params.row.middleName}` : ""}`}
          </Box>
        ),
      },
      { field: "inn", headerName: "ИНН", width: 150 },
      { field: "phone", headerName: "Телефон", width: 160 },
      { field: "email", headerName: "Email", width: 200 },
      {
        field: "birthDate",
        headerName: "Дата рождения",
        width: 140,
        renderCell: (params: GridRenderCellParams<ICptyPersonListDto>) =>
          formatDate(params.row.birthDate),
      },
      {
        field: "objectCount",
        headerName: "Объектов",
        width: 100,
        renderCell: (params: GridRenderCellParams<ICptyPersonListDto>) => (
          <Chip
            label={params.row.objectCount}
            size="small"
            color={params.row.objectCount > 0 ? "primary" : "default"}
          />
        ),
      },
      {
        field: "actions",
        headerName: "",
        width: 60,
        sortable: false,
        renderCell: (params: GridRenderCellParams<ICptyPersonListDto>) => (
          <IconButton
            size="small"
            color="error"
            onClick={(e) => {
              e.stopPropagation();
              setDeleteConfirm({
                open: true, type: "person", id: params.row.id,
                name: `${params.row.lastName} ${params.row.firstName}`,
              });
            }}
          >
            <DeleteIcon fontSize="small" />
          </IconButton>
        ),
      },
    ],
    []
  );

  // ── Org table section ────────────────────────────────────────────────────────

  const OrgTable = (
    <Box>
      {orgsLoading ? (
        <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
          <CircularProgress />
        </Box>
      ) : orgsError ? (
        <Alert severity="error">Ошибка загрузки данных организаций</Alert>
      ) : orgs.length === 0 ? (
        <Box sx={{ py: 4, textAlign: "center" }}>
          <Typography color="text.secondary">Нет данных</Typography>
        </Box>
      ) : (
        <Card>
          <DataGrid
            rows={orgs}
            columns={orgColumns}
            autoHeight
            disableRowSelectionOnClick
            pageSizeOptions={[20, 50, 100]}
            initialState={{ pagination: { paginationModel: { pageSize: 20 } } }}
            sx={{
              border: 0,
              "& .MuiDataGrid-cell:focus": { outline: "none" },
            }}
            localeText={{ noRowsLabel: "Нет данных" }}
            data-cy="cpty-list-org-table"
          />
        </Card>
      )}
    </Box>
  );

  // ── Person table section ─────────────────────────────────────────────────────

  const PersonTable = (
    <Box>
      {personsLoading ? (
        <Box sx={{ display: "flex", justifyContent: "center", py: 4 }}>
          <CircularProgress />
        </Box>
      ) : personsError ? (
        <Alert severity="error">Ошибка загрузки данных физлиц</Alert>
      ) : persons.length === 0 ? (
        <Box sx={{ py: 4, textAlign: "center" }}>
          <Typography color="text.secondary">Нет данных</Typography>
        </Box>
      ) : (
        <Card>
          <DataGrid
            rows={persons}
            columns={personColumns}
            autoHeight
            disableRowSelectionOnClick
            pageSizeOptions={[20, 50, 100]}
            initialState={{ pagination: { paginationModel: { pageSize: 20 } } }}
            sx={{
              border: 0,
              "& .MuiDataGrid-cell:focus": { outline: "none" },
            }}
            localeText={{ noRowsLabel: "Нет данных" }}
            data-cy="cpty-list-person-table"
          />
        </Card>
      )}
    </Box>
  );

  // ── Render ───────────────────────────────────────────────────────────────────

  return (
    <Box sx={{ p: 3 }}>
      {/* Header */}
      <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", mb: 3, flexWrap: "wrap", gap: 2 }}>
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <PeopleAltIcon color="primary" />
          <Typography variant="h5" fontWeight={600}>Контрагенты</Typography>
        </Box>
        <Box sx={{ display: "flex", gap: 1 }}>
          <Button
            variant="outlined"
            startIcon={<AddIcon />}
            onClick={() => { setEditOrgId(undefined); setOrgModalOpen(true); }}
            data-cy="cpty-list-create-org-btn"
          >
            + Организация
          </Button>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={() => { setEditPersonId(undefined); setPersonModalOpen(true); }}
            data-cy="cpty-list-create-person-btn"
          >
            + Физлицо
          </Button>
        </Box>
      </Box>

      {/* Stat cards */}
      <Box sx={{ display: "flex", gap: 2, mb: 3, flexWrap: "wrap" }}>
        <StatCard
          label="Всего"
          value={orgsTotal + personsTotal}
          icon={<PeopleAltIcon sx={{ fontSize: 32 }} />}
          dataCy="cpty-list-stat-total"
        />
        <StatCard
          label="Организации"
          value={orgsTotal}
          color="primary.main"
          icon={<BusinessIcon sx={{ fontSize: 32 }} />}
          dataCy="cpty-list-stat-orgs"
        />
        <StatCard
          label="Физлица"
          value={personsTotal}
          color="secondary.main"
          icon={<PersonIcon sx={{ fontSize: 32 }} />}
          dataCy="cpty-list-stat-persons"
        />
        <StatCard
          label="С объектами"
          value={withObjects}
          color="success.main"
          icon={<AccountTreeIcon sx={{ fontSize: 32 }} />}
          dataCy="cpty-list-stat-with-objects"
        />
      </Box>

      {/* Search */}
      <Card sx={{ mb: 3 }}>
        <CardContent sx={{ p: 2, "&:last-child": { pb: 2 } }}>
          <TextField
            placeholder="Поиск по наименованию, ИНН..."
            value={search}
            onChange={(e) => setSearch(e.target.value)}
            fullWidth
            slotProps={{
              input: {
                startAdornment: (
                  <InputAdornment position="start">
                    <SearchIcon color="action" />
                  </InputAdornment>
                ),
              },
            }}
            data-cy="cpty-list-search-input"
          />
        </CardContent>
      </Card>

      {/* Tabs */}
      <Tabs
        value={tabIndex}
        onChange={(_e, v: number) => setTabIndex(v)}
        sx={{ mb: 2 }}
      >
        <Tab label="Все" data-cy="cpty-list-tab-all" />
        <Tab
          label={
            <Box sx={{ display: "flex", alignItems: "center", gap: 0.5 }}>
              Организации
              {orgsTotal > 0 && <Chip label={orgsTotal} size="small" />}
            </Box>
          }
          data-cy="cpty-list-tab-orgs"
        />
        <Tab
          label={
            <Box sx={{ display: "flex", alignItems: "center", gap: 0.5 }}>
              Физлица
              {personsTotal > 0 && <Chip label={personsTotal} size="small" />}
            </Box>
          }
          data-cy="cpty-list-tab-persons"
        />
      </Tabs>

      {/* Tab: Все */}
      <TabPanel value={tabIndex} index={0}>
        <Typography variant="subtitle2" color="text.secondary" sx={{ mb: 1 }}>
          Организации ({orgsTotal})
        </Typography>
        {OrgTable}
        <Typography variant="subtitle2" color="text.secondary" sx={{ mt: 3, mb: 1 }}>
          Физлица ({personsTotal})
        </Typography>
        {PersonTable}
      </TabPanel>

      {/* Tab: Организации */}
      <TabPanel value={tabIndex} index={1}>
        {OrgTable}
      </TabPanel>

      {/* Tab: Физлица */}
      <TabPanel value={tabIndex} index={2}>
        {PersonTable}
      </TabPanel>

      {/* Org Modal */}
      <OrgModal
        open={orgModalOpen}
        orgId={editOrgId}
        onClose={() => setOrgModalOpen(false)}
        onSaved={() => {
          setOrgModalOpen(false);
          fetchOrgs(debouncedSearch);
        }}
      />

      {/* Person Modal */}
      <PersonModal
        open={personModalOpen}
        personId={editPersonId}
        onClose={() => setPersonModalOpen(false)}
        onSaved={() => {
          setPersonModalOpen(false);
          fetchPersons(debouncedSearch);
        }}
      />

      {/* Delete confirmation dialog */}
      <Dialog
        open={deleteConfirm.open}
        onClose={() => setDeleteConfirm((s) => ({ ...s, open: false }))}
        maxWidth="xs"
        fullWidth
      >
        <DialogTitle>Подтверждение удаления</DialogTitle>
        <DialogContent>
          <Typography>
            Удалить{" "}
            {deleteConfirm.type === "org" ? "организацию" : "физлицо"}{" "}
            <strong>«{deleteConfirm.name}»</strong>?
          </Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteConfirm((s) => ({ ...s, open: false }))}>
            Отмена
          </Button>
          <Button
            variant="contained"
            color="error"
            onClick={handleDeleteConfirm}
            disabled={deleting}
          >
            {deleting ? "Удаление..." : "Удалить"}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
