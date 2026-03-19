import { useState, type FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { useTranslation } from "react-i18next";
import Box from "@mui/material/Box";
import Card from "@mui/material/Card";
import CardContent from "@mui/material/CardContent";
import TextField from "@mui/material/TextField";
import Button from "@mui/material/Button";
import Alert from "@mui/material/Alert";
import Typography from "@mui/material/Typography";
import Divider from "@mui/material/Divider";
import { ArchiLogo } from "@/components/common/ArchiLogo";
import { LanguageSwitcher } from "@/components/common/LanguageSwitcher";
import { authProvider } from "@/providers/authProvider";

export function LoginPage() {
  const { t } = useTranslation();
  const navigate = useNavigate();
  const [login, setLogin] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async (e: FormEvent) => {
    e.preventDefault();
    setError("");

    if (!login.trim() || !password.trim()) {
      setError(t("login.fillAllFields"));
      return;
    }

    setLoading(true);
    try {
      const result = await authProvider.login({ login: login.trim(), password });
      if (result.success) {
        navigate(result.redirectTo || "/", { replace: true });
      } else {
        setError(result.error?.message || t("login.loginError"));
      }
    } catch {
      setError(t("login.serverUnavailable"));
    } finally {
      setLoading(false);
    }
  };

  return (
    <Box
      sx={{
        minHeight: "100vh",
        display: "flex",
        alignItems: "center",
        justifyContent: "center",
        bgcolor: "background.default",
        p: 2,
        position: "relative",
      }}
    >
      {/* Language switcher — top right corner */}
      <Box sx={{ position: "absolute", top: 16, right: 16 }}>
        <LanguageSwitcher />
      </Box>

      <Box sx={{ width: "100%", maxWidth: 400 }}>
        <Box sx={{ textAlign: "center", mb: 4 }}>
          <Box
            sx={{
              display: "flex",
              justifyContent: "center",
              mb: 2,
            }}
          >
            <ArchiLogo size={56} />
          </Box>
          <Typography variant="body2" color="text.secondary">
            {t("login.subtitle")}
          </Typography>
        </Box>

        <Card>
          <CardContent sx={{ p: 3 }}>
            <Typography variant="h6" sx={{ mb: 3, textAlign: "center" }}>
              {t("login.title")}
            </Typography>

            {error && (
              <Alert severity="error" sx={{ mb: 2 }} data-cy="login-error">
                {error}
              </Alert>
            )}

            <Box component="form" onSubmit={handleSubmit}>
              <TextField
                fullWidth
                label={t("login.loginLabel")}
                value={login}
                onChange={(e) => setLogin(e.target.value)}
                autoFocus
                sx={{ mb: 2 }}
                data-cy="login-username-input"
                inputProps={{ "data-cy": "login-username-field" }}
              />
              <TextField
                fullWidth
                label={t("login.passwordLabel")}
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                sx={{ mb: 3 }}
                data-cy="login-password-input"
                inputProps={{ "data-cy": "login-password-field" }}
              />
              <Button
                type="submit"
                variant="contained"
                fullWidth
                size="large"
                disabled={loading}
                data-cy="login-submit-btn"
              >
                {loading ? t("login.submitting") : t("login.submit")}
              </Button>
            </Box>

            <Divider sx={{ my: 3 }} />

            <Box>
              <Typography
                variant="caption"
                color="text.secondary"
                display="block"
                sx={{ mb: 1 }}
              >
                {t("login.testAccounts")}
              </Typography>
              <Typography variant="caption" component="div" sx={{ fontFamily: "monospace" }}>
                admin / admin123
                <br />
                a.ivanov / pass123
                <br />
                p.petrov / pass123
              </Typography>
            </Box>
          </CardContent>
        </Card>
      </Box>
    </Box>
  );
}
