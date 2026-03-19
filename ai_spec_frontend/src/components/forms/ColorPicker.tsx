import { useState, useRef } from "react";
import Box from "@mui/material/Box";
import Popover from "@mui/material/Popover";
import IconButton from "@mui/material/IconButton";

const PRESET_COLORS = [
  "#ef4444", "#f97316", "#f59e0b",
  "#eab308", "#84cc16", "#22c55e",
  "#10b981", "#14b8a6", "#06b6d4",
  "#0ea5e9", "#3b82f6", "#4f8cff",
  "#6366f1", "#7c5cfc", "#8b5cf6",
  "#a855f7", "#d946ef", "#ec4899",
];

interface ColorPickerProps {
  value: string | null | undefined;
  onChange: (color: string) => void;
  disabled?: boolean;
}

export function ColorPicker({ value, onChange, disabled }: ColorPickerProps) {
  const [open, setOpen] = useState(false);
  const anchorRef = useRef<HTMLButtonElement>(null);

  return (
    <>
      <IconButton
        ref={anchorRef}
        onClick={() => !disabled && setOpen(true)}
        disabled={disabled}
        size="small"
        data-cy="ref-color-picker-btn"
        sx={{ p: 0.5 }}
      >
        <Box
          sx={{
            width: 24,
            height: 24,
            borderRadius: "50%",
            bgcolor: value || "#ccc",
            border: "2px solid",
            borderColor: "divider",
            cursor: disabled ? "default" : "pointer",
          }}
        />
      </IconButton>

      <Popover
        open={open}
        anchorEl={anchorRef.current}
        onClose={() => setOpen(false)}
        anchorOrigin={{ vertical: "bottom", horizontal: "left" }}
        transformOrigin={{ vertical: "top", horizontal: "left" }}
        slotProps={{ paper: { sx: { p: 1.5, borderRadius: 2 } } }}
      >
        <Box
          sx={{
            display: "grid",
            gridTemplateColumns: "repeat(6, 1fr)",
            gap: 0.75,
          }}
          data-cy="ref-color-picker-grid"
        >
          {PRESET_COLORS.map((color) => (
            <Box
              key={color}
              onClick={() => {
                onChange(color);
                setOpen(false);
              }}
              sx={{
                width: 28,
                height: 28,
                borderRadius: "50%",
                bgcolor: color,
                cursor: "pointer",
                border: value === color ? "3px solid" : "2px solid transparent",
                borderColor: value === color ? "primary.main" : "transparent",
                outline: value === color ? "2px solid" : "none",
                outlineColor: "primary.main",
                outlineOffset: 1,
                transition: "transform 0.15s",
                "&:hover": { transform: "scale(1.2)" },
              }}
            />
          ))}
        </Box>
      </Popover>
    </>
  );
}
