import { observer } from "mobx-react-lite";
import Drawer from "@mui/material/Drawer";
import { useUIStore } from "@/stores";
import { Sidebar } from "./Sidebar";

export const MobileDrawer = observer(function MobileDrawer() {
  const uiStore = useUIStore();

  return (
    <Drawer
      anchor="left"
      open={uiStore.mobileMenuOpen}
      onClose={() => uiStore.setMobileMenuOpen(false)}
      variant="temporary"
      sx={{
        display: { xs: "block", md: "none" },
        "& .MuiDrawer-paper": {
          width: 248,
          boxSizing: "border-box",
        },
      }}
    >
      <Sidebar />
    </Drawer>
  );
});
