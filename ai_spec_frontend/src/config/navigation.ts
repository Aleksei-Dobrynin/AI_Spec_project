import {
  LayoutDashboard,
  Building2,
  FileText,
  Users,
  Layers,
  FolderOpen,
  CheckSquare,
  Calendar,
  DollarSign,
  Building,
  GitBranch,
  UserCog,
  ShieldCheck,
  UserPlus,
  BookOpen,
  Wrench,
  Bell,
  ScrollText,
} from "lucide-react";
import type { LucideIcon } from "lucide-react";

export interface NavItem {
  key: string;
  label: string;
  icon: LucideIcon;
  path: string;
}

export interface NavGroup {
  label: string;
  items: NavItem[];
}

export const NAV_GROUPS: NavGroup[] = [
  {
    label: "nav.groups.main",
    items: [
      { key: "dashboard", label: "nav.items.dashboard", icon: LayoutDashboard, path: "/" },
    ],
  },
  {
    label: "nav.groups.core",
    items: [
      { key: "objects", label: "nav.items.objects", icon: Building2, path: "/objects" },
      { key: "contracts", label: "nav.items.contracts", icon: FileText, path: "/contracts" },
      { key: "counterparties", label: "nav.items.counterparties", icon: Users, path: "/counterparties" },
      { key: "stages", label: "nav.items.stages", icon: Layers, path: "/stages" },
      { key: "documents", label: "nav.items.documents", icon: FolderOpen, path: "/documents" },
      { key: "tasks", label: "nav.items.tasks", icon: CheckSquare, path: "/tasks" },
      { key: "meetings", label: "nav.items.meetings", icon: Calendar, path: "/meetings" },
      { key: "finance", label: "nav.items.finance", icon: DollarSign, path: "/finance" },
    ],
  },
  {
    label: "nav.groups.organization",
    items: [
      { key: "company", label: "nav.items.company", icon: Building, path: "/organization/company" },
      { key: "departments", label: "nav.items.departments", icon: GitBranch, path: "/organization/departments" },
      { key: "employees", label: "nav.items.employees", icon: UserCog, path: "/organization/employees" },
    ],
  },
  {
    label: "nav.groups.settings",
    items: [
      { key: "roles", label: "nav.items.roles", icon: ShieldCheck, path: "/settings/roles" },
      { key: "users", label: "nav.items.users", icon: UserPlus, path: "/settings/users" },
      { key: "references", label: "nav.items.references", icon: BookOpen, path: "/settings/references" },
      { key: "templates", label: "nav.items.templates", icon: Wrench, path: "/settings/templates" },
      { key: "notifications", label: "nav.items.notifications", icon: Bell, path: "/settings/notifications" },
      { key: "audit", label: "nav.items.audit", icon: ScrollText, path: "/settings/audit" },
    ],
  },
];
