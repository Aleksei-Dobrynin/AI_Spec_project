import { useLocation, useNavigate } from "react-router-dom";
import { observer } from "mobx-react-lite";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import List from "@mui/material/List";
import ListItemButton from "@mui/material/ListItemButton";
import ListItemIcon from "@mui/material/ListItemIcon";
import ListItemText from "@mui/material/ListItemText";
import Typography from "@mui/material/Typography";
import Tooltip from "@mui/material/Tooltip";
import IconButton from "@mui/material/IconButton";
import { ArchiLogo } from "@/components/common/ArchiLogo";
import { Ava } from "@/components/common/Ava";
import { NAV_GROUPS } from "@/config/navigation";
import { useAuthStore, useUIStore } from "@/stores";
import {
  SIDEBAR_WIDTH,
  SIDEBAR_COLLAPSED_WIDTH,
} from "@/config/constants";

function ToggleIcon({ collapsed }: { collapsed: boolean }) {
  return (
    <svg width="18" height="18" viewBox="0 0 18 18" fill="currentColor">
      <rect y="3" width="18" height="2" rx="1" />
      <rect y="8" width={collapsed ? "18" : "12"} height="2" rx="1" />
      <rect y="13" width="18" height="2" rx="1" />
    </svg>
  );
}

export const Sidebar = observer(function Sidebar() {
  const { t } = useTranslation();
  const location = useLocation();
  const navigate = useNavigate();
  const uiStore = useUIStore();
  const authStore = useAuthStore();
  const collapsed = uiStore.sidebarCollapsed;
  const width = collapsed ? SIDEBAR_COLLAPSED_WIDTH : SIDEBAR_WIDTH;

  return (
    <Box
      component="nav"
      sx={{
        width,
        minWidth: width,
        height: "100vh",
        display: "flex",
        flexDirection: "column",
        bgcolor: "background.paper",
        borderRight: 1,
        borderColor: "divider",
        transition: "width 0.2s ease, min-width 0.2s ease",
        overflow: "hidden",
      }}
    >
      {/* Logo + Toggle */}
      <Box
        sx={{
          display: "flex",
          alignItems: "center",
          justifyContent: collapsed ? "center" : "space-between",
          px: collapsed ? 1 : 2,
          py: 1.5,
          minHeight: 56,
        }}
      >
        {!collapsed && <ArchiLogo size={32} />}
        <IconButton
          onClick={() => uiStore.toggleSidebar()}
          size="small"
          data-cy="sidebar-toggle-btn"
          sx={{
            width: 30,
            height: 30,
            border: 1,
            borderColor: "divider",
            borderRadius: 1,
          }}
        >
          <ToggleIcon collapsed={collapsed} />
        </IconButton>
      </Box>

      {/* Navigation */}
      <Box sx={{ flex: 1, overflowY: "auto", overflowX: "hidden", py: 1 }}>
        {NAV_GROUPS.map((group) => (
          <Box key={group.label} sx={{ mb: 1 }}>
            {!collapsed && (
              <Typography
                variant="overline"
                sx={{
                  px: 2,
                  py: 0.5,
                  display: "block",
                  color: "text.secondary",
                  fontSize: "0.65rem",
                  fontWeight: 700,
                  letterSpacing: "0.08em",
                }}
              >
                {t(group.label)}
              </Typography>
            )}
            <List dense disablePadding>
              {group.items.map((item) => {
                const active =
                  item.path === "/"
                    ? location.pathname === "/"
                    : location.pathname.startsWith(item.path);
                const Icon = item.icon;

                const button = (
                  <ListItemButton
                    key={item.key}
                    selected={active}
                    onClick={() => {
                      navigate(item.path);
                      uiStore.setMobileMenuOpen(false);
                    }}
                    sx={{
                      mx: 1,
                      borderRadius: 1,
                      minHeight: 40,
                      justifyContent: collapsed ? "center" : "flex-start",
                      px: collapsed ? 1 : 2,
                      ...(active && {
                        borderLeft: 3,
                        borderColor: "primary.main",
                        bgcolor: "action.selected",
                      }),
                    }}
                  >
                    <ListItemIcon
                      sx={{
                        minWidth: collapsed ? 0 : 36,
                        color: active ? "primary.main" : "text.secondary",
                      }}
                    >
                      <Icon size={20} />
                    </ListItemIcon>
                    {!collapsed && (
                      <ListItemText
                        primary={t(item.label)}
                        primaryTypographyProps={{
                          fontSize: "0.85rem",
                          fontWeight: active ? 600 : 400,
                        }}
                      />
                    )}
                  </ListItemButton>
                );

                return collapsed ? (
                  <Tooltip key={item.key} title={t(item.label)} placement="right" arrow>
                    {button}
                  </Tooltip>
                ) : (
                  button
                );
              })}
            </List>
          </Box>
        ))}
      </Box>

      {/* Footer — user info */}
      <Box
        sx={{
          borderTop: 1,
          borderColor: "divider",
          p: collapsed ? 1 : 2,
          display: "flex",
          alignItems: "center",
          gap: 1.5,
          cursor: "pointer",
          justifyContent: collapsed ? "center" : "flex-start",
          "&:hover": { bgcolor: "action.hover" },
        }}
        onClick={() => navigate("/profile")}
      >
        <Ava employee={authStore.currentEmployee} size={32} />
        {!collapsed && (
          <Box sx={{ overflow: "hidden" }}>
            <Typography variant="body2" noWrap sx={{ fontWeight: 500 }}>
              {authStore.shortName}
            </Typography>
            <Typography variant="caption" color="text.secondary" noWrap>
              {authStore.currentEmployee?.position ?? ""}
            </Typography>
          </Box>
        )}
      </Box>
    </Box>
  );
});
