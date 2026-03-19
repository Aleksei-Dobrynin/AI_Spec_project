import useMediaQuery from "@mui/material/useMediaQuery";
import { useTheme } from "@mui/material/styles";

/**
 * Returns responsive breakpoint flags for layout decisions.
 */
export function useBreakpoint() {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down("md")); // <900px
  const isTablet = useMediaQuery(theme.breakpoints.between("md", "lg")); // 900-1199px
  const isDesktop = useMediaQuery(theme.breakpoints.up("lg")); // 1200+

  return { isMobile, isTablet, isDesktop };
}
