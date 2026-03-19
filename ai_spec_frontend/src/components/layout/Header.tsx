import { observer } from "mobx-react-lite";
import { useTranslation } from "react-i18next";
import AppBar from "@mui/material/AppBar";
import Toolbar from "@mui/material/Toolbar";
import IconButton from "@mui/material/IconButton";
import Badge from "@mui/material/Badge";
import Box from "@mui/material/Box";
import InputBase from "@mui/material/InputBase";
import { styled, alpha } from "@mui/material/styles";
import { Menu, Search, Sun, Moon, Bell } from "lucide-react";
import { Ava } from "@/components/common/Ava";
import { LanguageSwitcher } from "@/components/common/LanguageSwitcher";
import { useAuthStore, useUIStore, useNotificationStore } from "@/stores";
import { useNavigate } from "react-router-dom";

const SearchWrapper = styled("div")(({ theme }) => ({
  position: "relative",
  borderRadius: theme.shape.borderRadius,
  backgroundColor: alpha(theme.palette.common.white, 0.08),
  "&:hover": {
    backgroundColor: alpha(theme.palette.common.white, 0.12),
  },
  width: "100%",
  maxWidth: 320,
  display: "flex",
  alignItems: "center",
  paddingLeft: theme.spacing(1.5),
  gap: theme.spacing(1),
}));

export const Header = observer(function Header() {
  const { t } = useTranslation();
  const uiStore = useUIStore();
  const authStore = useAuthStore();
  const notifStore = useNotificationStore();
  const navigate = useNavigate();

  return (
    <AppBar
      position="sticky"
      elevation={0}
      sx={{
        bgcolor: "background.paper",
        borderBottom: 1,
        borderColor: "divider",
        color: "text.primary",
      }}
    >
      <Toolbar sx={{ gap: 1 }}>
        {/* Hamburger — mobile only */}
        <IconButton
          onClick={() => uiStore.setMobileMenuOpen(true)}
          sx={{ display: { xs: "flex", md: "none" } }}
          data-cy="header-hamburger-btn"
        >
          <Menu size={22} />
        </IconButton>

        {/* Search */}
        <SearchWrapper>
          <Search size={18} style={{ opacity: 0.5 }} />
          <InputBase
            placeholder={t("header.search")}
            sx={{ flex: 1, fontSize: "0.875rem", py: 0.75, color: "inherit" }}
            data-cy="header-search-input"
          />
        </SearchWrapper>

        <Box sx={{ flex: 1 }} />

        {/* Theme toggle */}
        <IconButton
          onClick={() => uiStore.toggleTheme()}
          data-cy="header-theme-toggle"
        >
          {uiStore.darkMode ? <Sun size={20} /> : <Moon size={20} />}
        </IconButton>

        {/* Language switcher */}
        <LanguageSwitcher />

        {/* Bell */}
        <IconButton
          onClick={() => notifStore.togglePanel()}
          data-cy="header-bell-btn"
        >
          <Badge badgeContent={notifStore.unreadCount} color="error">
            <Bell size={20} />
          </Badge>
        </IconButton>

        {/* Avatar */}
        <IconButton
          onClick={() => navigate("/profile")}
          sx={{ p: 0.5 }}
          data-cy="header-avatar-btn"
        >
          <Ava employee={authStore.currentEmployee} size={32} />
        </IconButton>
      </Toolbar>
    </AppBar>
  );
});
