/**
 * M4.F01 — Реестр шаблонов услуг (Template Registry)
 * DataGrid: Название (link), Код, Тип контракта, Групп/Подэтапов/Документов/Строк графика, Активен
 */
import { useMemo, useCallback } from "react";
import { useTranslation } from "react-i18next";
import { useNavigate } from "react-router-dom";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import Button from "@mui/material/Button";
import Chip from "@mui/material/Chip";
import Switch from "@mui/material/Switch";
import IconButton from "@mui/material/IconButton";
import Tooltip from "@mui/material/Tooltip";
import {
  DataGrid,
  type GridColDef,
  type GridRenderCellParams,
} from "@mui/x-data-grid";
import { Plus, Trash2 } from "lucide-react";
import { useList, useDelete } from "@refinedev/core";
import type { ITemplateListDto } from "@/types/models/template";

const RESOURCE = "templates";

export function TemplateList() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const { result, query } = useList<ITemplateListDto>({
    resource: RESOURCE,
    pagination: { mode: "server", currentPage: 1, pageSize: 50 },
    queryOptions: { retry: false },
    errorNotification: false,
  });
  const { mutate: deleteTemplate } = useDelete();

  const handleDelete = useCallback((id: number, name: string) => {
    if (!window.confirm(`Деактивировать шаблон "${name}"?`)) return;
    deleteTemplate({
      resource: RESOURCE,
      id,
      successNotification: { message: "Шаблон деактивирован", type: "success" },
      errorNotification: { message: "Ошибка деактивации шаблона", type: "error" },
    }, {
      onSuccess: () => query.refetch(),
    });
  }, [deleteTemplate, query]);

  const items = result?.data ?? [];
  const total = result?.total ?? 0;

  const columns: GridColDef[] = useMemo(
    () => [
      {
        field: "name",
        headerName: t("templates.colName"),
        flex: 1,
        minWidth: 200,
        renderCell: (params: GridRenderCellParams<ITemplateListDto>) => (
          <Box
            component="span"
            sx={{
              color: "primary.main",
              cursor: "pointer",
              textDecoration: "underline",
              "&:hover": { textDecoration: "underline" },
            }}
            onClick={() => navigate(`/settings/templates/${params.row.id}`)}
            data-cy="template-list-name-link"
          >
            {params.row.name}
          </Box>
        ),
      },
      {
        field: "code",
        headerName: t("templates.colCode"),
        width: 120,
      },
      {
        field: "contractTypeName",
        headerName: t("templates.colContractType"),
        width: 160,
        renderCell: (params: GridRenderCellParams<ITemplateListDto>) => (
          <Chip
            label={params.row.contractTypeName}
            size="small"
            variant="outlined"
            color="primary"
          />
        ),
      },
      {
        field: "groupCount",
        headerName: t("templates.colGroups"),
        width: 90,
        type: "number",
        align: "center",
        headerAlign: "center",
      },
      {
        field: "itemCount",
        headerName: t("templates.colItems"),
        width: 100,
        type: "number",
        align: "center",
        headerAlign: "center",
      },
      {
        field: "docCount",
        headerName: t("templates.colDocs"),
        width: 90,
        type: "number",
        align: "center",
        headerAlign: "center",
      },
      {
        field: "paymentScheduleCount",
        headerName: t("templates.colPayments"),
        width: 110,
        type: "number",
        align: "center",
        headerAlign: "center",
      },
      {
        field: "isActive",
        headerName: t("templates.colActive"),
        width: 90,
        type: "boolean",
        renderCell: (params: GridRenderCellParams<ITemplateListDto>) => (
          <Switch
            checked={params.row.isActive}
            size="small"
            disabled
            data-cy="template-list-active-switch"
          />
        ),
      },
      {
        field: "actions",
        headerName: "",
        width: 60,
        sortable: false,
        filterable: false,
        renderCell: (params: GridRenderCellParams<ITemplateListDto>) => (
          <Tooltip title={t("common.delete")}>
            <IconButton
              size="small"
              color="error"
              onClick={() => handleDelete(params.row.id, params.row.name)}
              data-cy="template-list-delete-btn"
            >
              <Trash2 size={16} />
            </IconButton>
          </Tooltip>
        ),
      },
    ],
    [t, navigate, handleDelete]
  );

  return (
    <Box sx={{ p: 2 }}>
      <Box
        sx={{
          display: "flex",
          justifyContent: "space-between",
          alignItems: "center",
          mb: 2,
        }}
      >
        <Typography variant="h5" fontWeight={600}>
          {t("templates.title")}
        </Typography>
        <Button
          variant="contained"
          startIcon={<Plus />}
          onClick={() => navigate("/settings/templates/new")}
          data-cy="template-list-create-btn"
        >
          {t("templates.createBtn")}
        </Button>
      </Box>

      <Card>
        <CardContent sx={{ p: 0, "&:last-child": { pb: 0 } }}>
          <DataGrid
            rows={items}
            columns={columns}
            loading={query.isLoading}
            rowCount={total}
            paginationMode="server"
            paginationModel={{ page: 0, pageSize: 20 }}
            pageSizeOptions={[20, 50, 100]}
            disableRowSelectionOnClick
            autoHeight
            sx={{
              border: "none",
              "& .MuiDataGrid-cell": { borderBottom: 1, borderColor: "divider" },
              "& .MuiDataGrid-columnHeaders": {
                bgcolor: "action.hover",
                borderBottom: 2,
                borderColor: "divider",
              },
            }}
            localeText={{
              noRowsLabel: t("common.noRecords"),
            }}
          />
        </CardContent>
      </Card>
    </Box>
  );
}
