import Avatar from "@mui/material/Avatar";
import type { SxProps, Theme } from "@mui/material/styles";
import type { IEmployee } from "@/stores/AuthStore";

interface AvaProps {
  employee?: IEmployee | null;
  name?: string;
  avatarUrl?: string;
  size?: number;
  sx?: SxProps<Theme>;
}

function getInitials(name: string): string {
  const parts = name.trim().split(/\s+/);
  if (parts.length >= 2) {
    return `${parts[0]![0]}${parts[1]![0]}`.toUpperCase();
  }
  return (parts[0]?.[0] ?? "?").toUpperCase();
}

function stringToColor(str: string): string {
  let hash = 0;
  for (let i = 0; i < str.length; i++) {
    hash = str.charCodeAt(i) + ((hash << 5) - hash);
  }
  const gradients = [
    "linear-gradient(135deg, #4f8cff, #7c5cfc)",
    "linear-gradient(135deg, #22c55e, #16a34a)",
    "linear-gradient(135deg, #f59e0b, #d97706)",
    "linear-gradient(135deg, #ef4444, #dc2626)",
    "linear-gradient(135deg, #8b5cf6, #6d28d9)",
    "linear-gradient(135deg, #06b6d4, #0891b2)",
  ];
  return gradients[Math.abs(hash) % gradients.length]!;
}

export function Ava({ employee, name, avatarUrl, size = 36, sx }: AvaProps) {
  const displayName =
    name ??
    (employee ? `${employee.lastName} ${employee.firstName}` : "");
  const url = avatarUrl ?? employee?.avatarUrl;

  if (url) {
    return (
      <Avatar
        src={url}
        alt={displayName}
        sx={{ width: size, height: size, ...sx }}
      />
    );
  }

  return (
    <Avatar
      sx={{
        width: size,
        height: size,
        background: stringToColor(displayName),
        fontSize: size * 0.4,
        fontWeight: 600,
        ...sx,
      }}
    >
      {getInitials(displayName)}
    </Avatar>
  );
}
