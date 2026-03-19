import Button from "@mui/material/Button";
import Tooltip from "@mui/material/Tooltip";
import { useTranslation } from "react-i18next";
import { Languages } from "lucide-react";

export function LanguageSwitcher() {
  const { i18n } = useTranslation();
  const isRu = i18n.language.startsWith("ru");

  const toggle = () => {
    i18n.changeLanguage(isRu ? "en" : "ru");
  };

  return (
    <Tooltip title={isRu ? "Switch to English" : "Переключить на русский"}>
      <Button
        onClick={toggle}
        data-cy="header-lang-toggle"
        size="small"
        variant="outlined"
        startIcon={<Languages size={16} />}
        sx={{
          minWidth: 0,
          px: 1.5,
          py: 0.5,
          fontSize: "0.75rem",
          fontWeight: 600,
          textTransform: "uppercase",
          borderColor: "divider",
          color: "text.secondary",
        }}
      >
        {isRu ? "RU" : "EN"}
      </Button>
    </Tooltip>
  );
}
