/**
 * M8.F04 — Department Tree (Оргструктура)
 * Expandable tree of departments with head employee info and employee count badges.
 */
import { useState, useEffect, useCallback } from "react";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import Typography from "@mui/material/Typography";
import IconButton from "@mui/material/IconButton";
import Chip from "@mui/material/Chip";
import Collapse from "@mui/material/Collapse";
import Button from "@mui/material/Button";
import TextField from "@mui/material/TextField";
import Dialog from "@mui/material/Dialog";
import DialogTitle from "@mui/material/DialogTitle";
import DialogContent from "@mui/material/DialogContent";
import DialogActions from "@mui/material/DialogActions";
import Tooltip from "@mui/material/Tooltip";
import Alert from "@mui/material/Alert";
import CircularProgress from "@mui/material/CircularProgress";
import {
  ExpandMore as ExpandMoreIcon,
  ChevronRight as ChevronRightIcon,
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  AccountTree as TreeIcon,
  Person as PersonIcon,
} from "@mui/icons-material";
import { Ava } from "@/components/common/Ava";
import type { IDepartmentNode } from "@/types/models/organization";
import { axiosInstance } from "@/providers/axiosInstance";

interface DepartmentNodeProps {
  node: IDepartmentNode;
  level: number;
  expanded: Set<number>;
  onToggle: (id: number) => void;
  onEdit: (node: IDepartmentNode) => void;
  onAdd: (parentId: number) => void;
  onDelete: (node: IDepartmentNode) => void;
}

function DepartmentNode({
  node,
  level,
  expanded,
  onToggle,
  onEdit,
  onAdd,
  onDelete,
}: DepartmentNodeProps) {
  const { t } = useTranslation();
  const isExpanded = expanded.has(node.id);
  const hasChildren = node.children.length > 0;

  return (
    <Box data-cy={`dept-node-${node.id}`}>
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          py: 1,
          px: 1.5,
          ml: level * 3,
          borderRadius: 1,
          "&:hover": { bgcolor: "action.hover" },
          "&:hover .dept-actions": { opacity: 1 },
        }}
      >
        {/* Expand/collapse toggle */}
        <IconButton
          size="small"
          onClick={() => onToggle(node.id)}
          sx={{ visibility: hasChildren ? "visible" : "hidden", mr: 0.5 }}
          data-cy={`dept-toggle-${node.id}`}
        >
          {isExpanded ? (
            <ExpandMoreIcon fontSize="small" />
          ) : (
            <ChevronRightIcon fontSize="small" />
          )}
        </IconButton>

        {/* Department name */}
        <Typography
          variant="body1"
          sx={{ fontWeight: level === 0 ? 600 : 400, flex: 1, mr: 1 }}
        >
          {node.name}
        </Typography>

        {/* Head employee */}
        {node.headEmployeeName && (
          <Box sx={{ display: "flex", alignItems: "center", gap: 0.5, mr: 2 }}>
            <Ava name={node.headEmployeeName} size={24} />
            <Typography variant="caption" color="text.secondary">
              {node.headEmployeeName}
            </Typography>
          </Box>
        )}

        {/* Employee count badge */}
        <Chip
          icon={<PersonIcon sx={{ fontSize: 14 }} />}
          label={node.employeeCount}
          size="small"
          variant="outlined"
          sx={{ mr: 1, minWidth: 56 }}
        />

        {/* Actions (visible on hover) */}
        <Box
          className="dept-actions"
          sx={{
            display: "flex",
            gap: 0.25,
            opacity: 0,
            transition: "opacity 0.15s",
          }}
        >
          <Tooltip title={t("departments.tooltipAdd")}>
            <IconButton
              size="small"
              onClick={() => onAdd(node.id)}
              data-cy={`dept-add-child-${node.id}`}
            >
              <AddIcon fontSize="small" />
            </IconButton>
          </Tooltip>
          <Tooltip title={t("departments.tooltipEdit")}>
            <IconButton
              size="small"
              onClick={() => onEdit(node)}
              data-cy={`dept-edit-${node.id}`}
            >
              <EditIcon fontSize="small" />
            </IconButton>
          </Tooltip>
          {node.children.length === 0 && (
            <Tooltip title={t("departments.tooltipDelete")}>
              <IconButton
                size="small"
                color="error"
                onClick={() => onDelete(node)}
                data-cy={`dept-delete-${node.id}`}
              >
                <DeleteIcon fontSize="small" />
              </IconButton>
            </Tooltip>
          )}
        </Box>
      </Box>

      {/* Children */}
      {hasChildren && (
        <Collapse in={isExpanded}>
          {node.children.map((child) => (
            <DepartmentNode
              key={child.id}
              node={child}
              level={level + 1}
              expanded={expanded}
              onToggle={onToggle}
              onEdit={onEdit}
              onAdd={onAdd}
              onDelete={onDelete}
            />
          ))}
        </Collapse>
      )}
    </Box>
  );
}

// Helper: collect all node IDs for "expand all"
function collectIds(nodes: IDepartmentNode[]): number[] {
  const ids: number[] = [];
  for (const n of nodes) {
    ids.push(n.id);
    if (n.children.length > 0) {
      ids.push(...collectIds(n.children));
    }
  }
  return ids;
}

export function DepartmentTree() {
  const { t } = useTranslation();

  // Loading / error state
  const [isLoading, setIsLoading] = useState(true);
  const [isError, setIsError] = useState(false);

  const [departments, setDepartments] = useState<IDepartmentNode[]>([]);
  const allIds = collectIds(departments);
  const [expanded, setExpanded] = useState<Set<number>>(new Set());

  // Dialog state
  const [dialogOpen, setDialogOpen] = useState(false);
  const [dialogMode, setDialogMode] = useState<"add" | "edit">("add");
  const [dialogParentId, setDialogParentId] = useState<number | null>(null);
  const [dialogNode, setDialogNode] = useState<IDepartmentNode | null>(null);
  const [dialogName, setDialogName] = useState("");
  const [dialogSaving, setDialogSaving] = useState(false);

  // Fetch department tree from API
  const fetchTree = useCallback(async () => {
    setIsLoading(true);
    setIsError(false);
    try {
      const { data } = await axiosInstance.get("/departments/tree");
      const tree: IDepartmentNode[] = data ?? [];
      setDepartments(tree);
      setExpanded(new Set(collectIds(tree)));
    } catch {
      setIsError(true);
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchTree();
  }, [fetchTree]);

  const toggleNode = useCallback((id: number) => {
    setExpanded((prev) => {
      const next = new Set(prev);
      if (next.has(id)) next.delete(id);
      else next.add(id);
      return next;
    });
  }, []);

  const expandAll = () => setExpanded(new Set(allIds));
  const collapseAll = () => setExpanded(new Set());

  // CRUD handlers
  const handleAdd = (parentId: number) => {
    setDialogMode("add");
    setDialogParentId(parentId);
    setDialogName("");
    setDialogOpen(true);
  };

  const handleEdit = (node: IDepartmentNode) => {
    setDialogMode("edit");
    setDialogNode(node);
    setDialogName(node.name);
    setDialogOpen(true);
  };

  const handleDelete = async (node: IDepartmentNode) => {
    try {
      await axiosInstance.delete(`/departments/${node.id}`);
      await fetchTree();
    } catch {
      // Could add error notification
    }
  };

  const handleDialogSave = async () => {
    if (!dialogName.trim()) return;

    setDialogSaving(true);
    try {
      if (dialogMode === "add" && dialogParentId !== null) {
        await axiosInstance.post("/departments", {
          name: dialogName.trim(),
          parentId: dialogParentId,
        });
      } else if (dialogMode === "edit" && dialogNode) {
        await axiosInstance.put(`/departments/${dialogNode.id}`, {
          name: dialogName.trim(),
          parentId: dialogNode.parentId,
        });
      }

      setDialogOpen(false);
      await fetchTree();
    } catch {
      // Could add error notification
    } finally {
      setDialogSaving(false);
    }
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
        <Alert severity="error">{t("common.loadError", "\u041E\u0448\u0438\u0431\u043A\u0430 \u0437\u0430\u0433\u0440\u0443\u0437\u043A\u0438")}</Alert>
      </Box>
    );
  }

  return (
    <Box sx={{ p: 3, maxWidth: 1000 }}>
      {/* Header */}
      <Box sx={{ display: "flex", alignItems: "center", justifyContent: "space-between", mb: 3 }}>
        <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
          <TreeIcon color="primary" />
          <Typography variant="h5" fontWeight={600}>
            {t("departments.title")}
          </Typography>
        </Box>
        <Box sx={{ display: "flex", gap: 1 }}>
          <Button size="small" onClick={expandAll} data-cy="dept-expand-all">
            {t("departments.expandAll")}
          </Button>
          <Button size="small" onClick={collapseAll} data-cy="dept-collapse-all">
            {t("departments.collapseAll")}
          </Button>
        </Box>
      </Box>

      <Card>
        <CardContent sx={{ p: 2 }}>
          {departments.length === 0 ? (
            <Typography color="text.secondary" sx={{ py: 4, textAlign: "center" }}>
              {t("departments.empty")}
            </Typography>
          ) : (
            departments.map((dept) => (
              <DepartmentNode
                key={dept.id}
                node={dept}
                level={0}
                expanded={expanded}
                onToggle={toggleNode}
                onEdit={handleEdit}
                onAdd={handleAdd}
                onDelete={handleDelete}
              />
            ))
          )}
        </CardContent>
      </Card>

      {/* Add / Edit dialog */}
      <Dialog
        open={dialogOpen}
        onClose={() => setDialogOpen(false)}
        maxWidth="xs"
        fullWidth
        data-cy="dept-dialog"
      >
        <DialogTitle>
          {dialogMode === "add" ? t("departments.dialogTitleAdd") : t("departments.dialogTitleEdit")}
        </DialogTitle>
        <DialogContent>
          <TextField
            autoFocus
            fullWidth
            label={t("departments.dialogFieldName")}
            value={dialogName}
            onChange={(e) => setDialogName(e.target.value)}
            sx={{ mt: 1 }}
            data-cy="dept-dialog-name-input"
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDialogOpen(false)} data-cy="dept-dialog-cancel">
            {t("departments.dialogCancel")}
          </Button>
          <Button
            variant="contained"
            onClick={handleDialogSave}
            disabled={!dialogName.trim() || dialogSaving}
            data-cy="dept-dialog-save"
          >
            {dialogMode === "add" ? t("departments.dialogCreate") : t("departments.dialogSave")}
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  );
}
