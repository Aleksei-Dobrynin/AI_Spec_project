import Box from "@mui/material/Box";
import Typography from "@mui/material/Typography";

interface ArchiLogoProps {
  showText?: boolean;
  size?: number;
}

export function ArchiLogo({ showText = true, size = 40 }: ArchiLogoProps) {
  return (
    <Box sx={{ display: "flex", alignItems: "center", gap: 1.5 }}>
      <svg
        width={size}
        height={size}
        viewBox="0 0 40 40"
        fill="none"
        xmlns="http://www.w3.org/2000/svg"
      >
        <rect width="40" height="40" rx="8" fill="url(#logo-gradient)" />
        <path
          d="M20 8L10 32H15L17 27H23L25 32H30L20 8ZM18.5 23L20 18L21.5 23H18.5Z"
          fill="white"
        />
        <defs>
          <linearGradient
            id="logo-gradient"
            x1="0"
            y1="0"
            x2="40"
            y2="40"
            gradientUnits="userSpaceOnUse"
          >
            <stop stopColor="#4f8cff" />
            <stop offset="1" stopColor="#7c5cfc" />
          </linearGradient>
        </defs>
      </svg>
      {showText && (
        <Typography
          variant="h6"
          sx={{ fontWeight: 700, letterSpacing: "-0.02em" }}
        >
          ArchiCRM
        </Typography>
      )}
    </Box>
  );
}
