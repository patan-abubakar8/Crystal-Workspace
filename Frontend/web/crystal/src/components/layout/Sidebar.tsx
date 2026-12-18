import { useState } from 'react'
import { Link, useNavigate } from '@tanstack/react-router'
import {
  LogOut,
  Moon,
  PanelLeftClose,
  PanelLeftOpen,
  Sun,
  X,
} from 'lucide-react'
import { Button } from '@/components/ui'
import { cn } from '@/lib/utils'
import { useAuth } from '@/modules/auth/context/AuthContext'
import { usePermissions } from '@/core/context/PermissionContext'
import { useTheme } from '@/core/context/ThemeContext'
import { NAV_SECTIONS } from './navItems'

const COLLAPSED_KEY = 'crystalspace_sidebar_collapsed'

const readCollapsed = (): boolean => {
  try {
    return localStorage.getItem(COLLAPSED_KEY) === 'true'
  } catch {
    return false
  }
}

interface SidebarProps {
  isMobileOpen?: boolean
  onCloseMobile?: () => void
}

export function Sidebar({ isMobileOpen = false, onCloseMobile }: SidebarProps) {
  const { user, logout } = useAuth()
  const { permissions, isLoading: permissionsLoading, can } = usePermissions()
  const { theme, toggleTheme } = useTheme()
  const navigate = useNavigate()

  const [isCollapsed, setIsCollapsed] = useState<boolean>(readCollapsed)

  const toggleCollapsed = () => {
    setIsCollapsed((previous) => {
      const next = !previous
      try {
        localStorage.setItem(COLLAPSED_KEY, String(next))
      } catch {
        // collapsing is a convenience; navigation works without storage
      }
      return next
    })
  }

  // The API enforces permissions on every request. Until the map arrives (or if
  // it is unavailable) show the full navigation instead of an empty shell.
  const canSee = (module?: string) =>
    !module || permissionsLoading || !permissions || can(module, 'view')

  const visibleSections = NAV_SECTIONS.map((section) => ({
    ...section,
    items: section.items.filter((item) => canSee(item.permission)),
  })).filter((section) => section.items.length > 0)

  const handleLogout = () => {
    logout()
    onCloseMobile?.()
    navigate({ to: '/login' })
  }

  const initial = (user?.fullName || user?.email || '?').charAt(0).toUpperCase()

  return (
    <aside
      aria-label="Main navigation"
      className={cn(
        'z-50 flex h-full shrink-0 flex-col border-r border-border bg-white rounded-lg shadow-md px-3 py-4 transition-[width] duration-200',
        isCollapsed ? 'w-[76px]' : 'w-64',
        'max-md:fixed max-md:inset-y-0 max-md:left-0 max-md:w-64 max-md:shadow-xl',
        isMobileOpen ? 'max-md:flex' : 'max-md:hidden'
      )}
    >
      <div className="flex items-center justify-between gap-2 px-1">
        <Link to="/dashboard" className="flex min-w-0 items-center gap-2 font-semibold">
          <span className="grid size-8 shrink-0 place-items-center rounded-lg bg-primary/15 text-primary">
            â—ˆ
          </span>
          {!isCollapsed && <span className="truncate">Crystal</span>}
        </Link>

        <Button
          variant="ghost"
          size="icon"
          className="size-8 max-md:hidden"
          onClick={toggleCollapsed}
          aria-label={isCollapsed ? 'Expand sidebar' : 'Collapse sidebar'}
        >
          {isCollapsed ? <PanelLeftOpen className="size-4" /> : <PanelLeftClose className="size-4" />}
        </Button>

        <Button
          variant="ghost"
          size="icon"
          className="size-8 md:hidden"
          onClick={onCloseMobile}
          aria-label="Close navigation"
        >
          <X className="size-4" />
        </Button>
      </div>

      <nav className="mt-4 flex-1 overflow-y-auto">
        {visibleSections.map((section) => (
          <div key={section.label} className="mb-4">
            {!isCollapsed && (
              <p className="px-2 pb-1 text-xs font-medium uppercase tracking-wide text-muted-foreground">
                {section.label}
              </p>
            )}
            <ul className="space-y-1">
              {section.items.map((item) => (
                <li key={item.to}>
                  <Link
                    to={item.to}
                    onClick={onCloseMobile}
                    title={isCollapsed ? item.label : undefined}
                    className={cn(
                      'flex items-center gap-3 rounded-md px-2 py-2 text-xs font-medium text-muted-foreground transition-colors hover:bg-accent hover:text-accent-foreground',
                      isCollapsed && 'justify-center'
                    )}
                    activeProps={{ className: 'bg-accent text-accent-foreground' }}
                  >
                    <item.icon className="size-4 shrink-0" />
                    {!isCollapsed && <span className="truncate">{item.label}</span>}
                  </Link>
                </li>
              ))}
            </ul>
          </div>
        ))}
      </nav>

      <div className="mt-auto space-y-2 border-t border-border pt-3">
        <div className={cn('flex items-center gap-2 px-1 py-1.5', isCollapsed && 'justify-center')}>
          <span className="grid size-8 shrink-0 place-items-center rounded-md bg-primary text-xs font-semibold text-primary-foreground">
            {initial}
          </span>
          {!isCollapsed && (
            <div className="min-w-0">
              <p className="truncate text-xs font-medium">{user?.fullName ?? user?.email ?? 'Signed in'}</p>
              <p className="truncate text-xs text-muted-foreground">{user?.roleName ?? ''}</p>
            </div>
          )}
        </div>

        <div className={cn('flex gap-1', isCollapsed ? 'flex-col' : 'flex-col')}>
          <Button
            variant="ghost"
            size="sm"
            onClick={toggleTheme}
            className={cn('justify-start gap-2 text-muted-foreground', isCollapsed && 'justify-center px-0')}
          >
            {theme === 'dark' ? <Sun className="size-4" /> : <Moon className="size-4" />}
            {!isCollapsed && (theme === 'dark' ? 'Light mode' : 'Dark mode')}
          </Button>
          <Button
            variant="ghost"
            size="sm"
            onClick={handleLogout}
            className={cn(
              'justify-start gap-2 text-muted-foreground hover:text-destructive',
              isCollapsed && 'justify-center px-0'
            )}
          >
            <LogOut className="size-4" />
            {!isCollapsed && 'Sign out'}
          </Button>
        </div>
      </div>
    </aside>
  )
}

