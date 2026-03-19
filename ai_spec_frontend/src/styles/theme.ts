import { createTheme, type Theme } from "@mui/material/styles";

export const getTheme = (mode: "light" | "dark"): Theme =>
  createTheme({
    palette: {
      mode,
      primary: { main: "#4f8cff" },
      secondary: { main: "#7c5cfc" },
      success: { main: "#22c55e" },
      warning: { main: "#f59e0b" },
      error: { main: "#ef4444" },
      background: {
        default: mode === "dark" ? "#0f1117" : "#f8f9fc",
        paper: mode === "dark" ? "#181a20" : "#ffffff",
      },
    },
    typography: {
      fontFamily: '"Inter", "Segoe UI", sans-serif',
      fontWeightMedium: 500,
    },
    shape: { borderRadius: 8 },
    components: {
      MuiButton: {
        defaultProps: { disableElevation: true },
        styleOverrides: {
          root: { textTransform: "none", fontWeight: 600 },
        },
      },
      MuiCard: {
        defaultProps: { elevation: 0 },
        styleOverrides: {
          root: {
            border: "1px solid",
            borderColor: mode === "dark" ? "#2a2d35" : "#e5e7eb",
          },
        },
      },
      MuiTextField: {
        defaultProps: { size: "small" },
      },
    },
  });
