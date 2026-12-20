import {
  Building2,
  CalendarCheck,
  CircleCheck,
  Clock,
  Database,
  FolderKanban,
  LayoutDashboard,
  Paintbrush,
  ShieldCheck,
  Users,
  UsersRound,
  type LucideIcon,
} from 'lucide-react'

export type AppRoutePath =
  | '/dashboard'
  | '/employees'
  | '/employees/dashboard'
  | '/departments'
  | '/projects'
  | '/tasks'
  | '/attendance'
  | '/leaves'
  | '/roles'
  | '/setup-data'
  | '/design-system'

export interface NavItem {
  type: 'link'
  label: string
  to: AppRoutePath
  icon: LucideIcon
  /** Module key in the permission map; items without one are always visible. */
  permission?: string
  permissionAnyOf?: string[]
}

export interface NavGroup {
  type: 'group'
  label: string
  icon: LucideIcon
  items: NavItem[]
}

export type NavEntry = NavItem | NavGroup

export interface NavSection {
  label: string
  items: NavEntry[]
}

/**
 * Navigation mirrors the modules registered in the backend `PermissionCatalog`,
 * so each row can be checked against the caller's `GET /permissions/my` map.
 */
export const NAV_SECTIONS: NavSection[] = [
  {
    label: 'Main',
    items: [
      { type: 'link', label: 'Dashboard', to: '/dashboard', icon: LayoutDashboard, permission: 'dashboard' },
      {
        type: 'link',
        label: 'Workforce',
        to: '/employees/dashboard',
        icon: UsersRound,
        permission: 'employees',
      },
      { type: 'link', label: 'Projects', to: '/projects', icon: FolderKanban, permission: 'projects' },
      { type: 'link', label: 'Tasks', to: '/tasks', icon: CircleCheck, permission: 'projects' },
    ],
  },
  {
    label: 'People & time',
    items: [
      { type: 'link', label: 'Attendance', to: '/attendance', icon: Clock, permission: 'attendance' },
      { type: 'link', label: 'Leaves', to: '/leaves', icon: CalendarCheck, permission: 'leave' },
    ],
  },
  {
    label: 'Administration',
    items: [
      {
        type: 'group',
        label: 'Administration',
        icon: ShieldCheck,
        items: [
          { type: 'link', label: 'Employees', to: '/employees', icon: Users, permission: 'employees' },
          { type: 'link', label: 'Departments', to: '/departments', icon: Building2, permission: 'departments' },
          { type: 'link', label: 'Roles & permissions', to: '/roles', icon: ShieldCheck, permission: 'roles' },
          {
            type: 'link',
            label: 'Setup Data',
            to: '/setup-data',
            icon: Database,
            permissionAnyOf: ['leave', 'projects'],
          },
          { type: 'link', label: 'Design System', to: '/design-system', icon: Paintbrush },
        ],
      },
    ],
  },
]
