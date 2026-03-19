import { Refine, Authenticated } from "@refinedev/core";
import {
  BrowserRouter,
  Routes,
  Route,
  Navigate,
} from "react-router-dom";
import CssBaseline from "@mui/material/CssBaseline";
import CircularProgress from "@mui/material/CircularProgress";
import Box from "@mui/material/Box";
import { ThemeProvider } from "@mui/material/styles";
import Snackbar from "@mui/material/Snackbar";
import MuiAlert from "@mui/material/Alert";
import { observer } from "mobx-react-lite";
import { useState, useEffect, useCallback } from "react";
import { useTranslation } from "react-i18next";

import { getTheme } from "@/styles/theme";
import { useUIStore } from "@/stores";
import { authProvider } from "@/providers/authProvider";
import { dataProvider } from "@/providers/dataProvider";
import { accessControlProvider } from "@/providers/accessControlProvider";
import { notificationProvider } from "@/providers/notificationProvider";
import { i18nProvider } from "@/providers/i18nProvider";

import { AppLayout } from "@/components/layout/AppLayout";
import { LoginPage } from "@/pages/auth/LoginPage";
import { RolesMatrix } from "@/pages/settings/RolesMatrix";
import { UserList } from "@/pages/settings/UserList";
import { ReferenceList } from "@/pages/settings/ReferenceList";
import { TemplateList } from "@/pages/templates/TemplateList";
import { TemplateEdit } from "@/pages/templates/TemplateEdit";
import { CompanyCard } from "@/pages/organization/CompanyCard";
import { DepartmentTree } from "@/pages/organization/DepartmentTree";
import { EmployeeList } from "@/pages/organization/EmployeeList";
import { CounterpartyList } from "@/pages/counterparties/CounterpartyList";

function DashboardPlaceholder() {
  const { t } = useTranslation();
  return (
    <div>
      <h2>{t("dashboard.title")}</h2>
      <p>{t("dashboard.comingSoon")}</p>
    </div>
  );
}

function PlaceholderRoute({ tKey }: { tKey: string }) {
  const { t } = useTranslation();
  return <div>{t(tKey)}</div>;
}

const AppContent = observer(function AppContent() {
  const { t } = useTranslation();
  const uiStore = useUIStore();
  const theme = getTheme(uiStore.darkMode ? "dark" : "light");

  // Notification snackbar
  const [snack, setSnack] = useState<{
    open: boolean;
    message: string;
    type: "success" | "error" | "info" | "warning";
  }>({ open: false, message: "", type: "info" });

  const handleNotification = useCallback((e: Event) => {
    const detail = (e as CustomEvent).detail;
    setSnack({
      open: true,
      message: detail.message || detail.description || "",
      type: detail.type || "info",
    });
  }, []);

  useEffect(() => {
    window.addEventListener("refine-notification", handleNotification);
    return () =>
      window.removeEventListener("refine-notification", handleNotification);
  }, [handleNotification]);

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <Refine
        authProvider={authProvider}
        dataProvider={dataProvider}
        accessControlProvider={accessControlProvider}
        notificationProvider={notificationProvider}
        i18nProvider={i18nProvider}
        options={{ syncWithLocation: true, disableTelemetry: true }}
        resources={[
          {
            name: "objects",
            list: "/objects",
            show: "/objects/:id",
            create: "/objects/new",
            meta: { label: t("nav.items.objects") },
          },
          {
            name: "contracts",
            list: "/contracts",
            show: "/contracts/:id",
            create: "/contracts/new",
            meta: { label: t("nav.items.contracts") },
          },
          {
            name: "counterparties",
            list: "/counterparties",
            meta: { label: t("nav.items.counterparties") },
          },
          {
            name: "tasks",
            list: "/tasks",
            meta: { label: t("nav.items.tasks") },
          },
          {
            name: "users",
            list: "/settings/users",
            meta: { label: t("nav.items.users") },
          },
          {
            name: "roles",
            list: "/settings/roles",
            meta: { label: t("nav.items.roles") },
          },
          {
            name: "company",
            list: "/organization/company",
            meta: { label: t("nav.items.company") },
          },
          {
            name: "departments",
            list: "/organization/departments",
            meta: { label: t("nav.items.departments") },
          },
          {
            name: "employees",
            list: "/organization/employees",
            meta: { label: t("nav.items.employees") },
          },
          {
            name: "references",
            list: "/settings/references",
            meta: { label: t("nav.items.references") },
          },
          {
            name: "templates",
            list: "/settings/templates",
            create: "/settings/templates/new",
            edit: "/settings/templates/:id",
            meta: { label: t("nav.items.templates") },
          },
        ]}
      >
        <Routes>
          <Route path="/login" element={<LoginPage />} />

          <Route
            element={
              <Authenticated
                key="auth"
                fallback={<Navigate to="/login" />}
                loading={
                  <Box sx={{ display: "flex", justifyContent: "center", alignItems: "center", minHeight: "100vh" }}>
                    <CircularProgress />
                  </Box>
                }
              >
                <AppLayout />
              </Authenticated>
            }
          >
            <Route index element={<DashboardPlaceholder />} />
            <Route path="/settings/roles" element={<RolesMatrix />} />
            <Route path="/settings/users" element={<UserList />} />
            <Route path="/profile" element={<PlaceholderRoute tKey="placeholder.profile" />} />
            {/* Placeholder routes for nav items */}
            <Route path="/objects/*" element={<PlaceholderRoute tKey="placeholder.objects" />} />
            <Route path="/contracts/*" element={<PlaceholderRoute tKey="placeholder.contracts" />} />
            <Route path="/counterparties" element={<CounterpartyList />} />
            <Route path="/counterparties/*" element={<CounterpartyList />} />
            <Route path="/stages/*" element={<PlaceholderRoute tKey="placeholder.stages" />} />
            <Route path="/documents/*" element={<PlaceholderRoute tKey="placeholder.documents" />} />
            <Route path="/tasks/*" element={<PlaceholderRoute tKey="placeholder.tasks" />} />
            <Route path="/meetings/*" element={<PlaceholderRoute tKey="placeholder.meetings" />} />
            <Route path="/finance/*" element={<PlaceholderRoute tKey="placeholder.finance" />} />
            <Route path="/organization/company" element={<CompanyCard />} />
            <Route path="/organization/departments" element={<DepartmentTree />} />
            <Route path="/organization/employees" element={<EmployeeList />} />
            <Route path="/settings/references" element={<ReferenceList />} />
            <Route path="/settings/templates" element={<TemplateList />} />
            <Route path="/settings/templates/new" element={<TemplateEdit />} />
            <Route path="/settings/templates/:id" element={<TemplateEdit />} />
            <Route path="/settings/notifications" element={<PlaceholderRoute tKey="placeholder.notifications" />} />
            <Route path="/settings/audit" element={<PlaceholderRoute tKey="placeholder.audit" />} />
            <Route path="*" element={<Navigate to="/" />} />
          </Route>
        </Routes>
      </Refine>

      <Snackbar
        open={snack.open}
        autoHideDuration={4000}
        onClose={() => setSnack((s) => ({ ...s, open: false }))}
        anchorOrigin={{ vertical: "bottom", horizontal: "right" }}
      >
        <MuiAlert
          onClose={() => setSnack((s) => ({ ...s, open: false }))}
          severity={snack.type}
          elevation={6}
          variant="filled"
        >
          {snack.message}
        </MuiAlert>
      </Snackbar>
    </ThemeProvider>
  );
});

export default function App() {
  return (
    <BrowserRouter>
      <AppContent />
    </BrowserRouter>
  );
}
