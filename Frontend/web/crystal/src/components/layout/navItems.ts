import {
  Building2,
  CalendarCheck,
  CircleCheck,
  Clock,
  FolderKanban,
  LayoutDashboard,
  ShieldCheck,
  Users,
  type LucideIcon,
} from 'lucide-react'

export type AppRoutePath =
  | '/dashboard'
  | '/employees'
  | '/departments'
  | '/projects'
  | '/tasks'
  | '/attendance'
  | '/leaves'
  | '/roles'

export interface NavItem {
  label: string
  to: AppRoutePath
  icon: LucideIcon
  /** Module key in the permission map; items without one are always visible. */
  permission?: string
}

export interface NavSection {
  label: string
  items: NavItem[]
}

/**
 * Navigation mirrors the modules registered in the backend `PermissionCatalog`,
 * so each row can be checked against the caller's `GET /permissions/my` map.
 */
export const NAV_SECTIONS: NavSection[] = [
  {
    label: 'Main',
    items: [
      { label: 'Dashboard', to: '/dashboard', icon: LayoutDashboard, permission: 'dashboard' },
      { label: 'Employees', to: '/employees', icon: Users, permission: 'employees' },
      { label: 'Departments', to: '/departments', icon: Building2, permission: 'departments' },
      { label: 'Projects', to: '/projects', icon: FolderKanban, permission: 'projects' },
      { label: 'Tasks', to: '/tasks', icon: CircleCheck, permission: 'projects' },
    ],
  },
  {
    label: 'People & time',
    items: [
      { label: 'Attendance', to: '/attendance', icon: Clock, permission: 'attendance' },
      { label: 'Leaves', to: '/leaves', icon: CalendarCheck, permission: 'leave' },
    ],
  },
  {
    label: 'Administration',
    items: [{ label: 'Roles & permissions', to: '/roles', icon: ShieldCheck, permission: 'roles' }],
  },
]
