import { Fragment, useState } from 'react'
import { Link, useRouterState } from '@tanstack/react-router'
import {
  ChevronLeft,
  ChevronRight,
  ChevronDown,
  Gem,
  X,
} from 'lucide-react'
import { cn } from '@/lib/utils'
import { usePermissions } from '@/core/context/PermissionContext'
import { NAV_SECTIONS, type NavEntry, type NavSection } from './navItems'

interface SidebarProps {
  isMobileOpen?: boolean
  onCloseMobile?: () => void
  isCollapsed?: boolean
  onCollapseToggle?: () => void
}

export function Sidebar({
  isMobileOpen = false,
  onCloseMobile,
  isCollapsed: controlledCollapsed,
  onCollapseToggle,
}: SidebarProps) {
  const [isCollapsed, setIsCollapsed] = useState(false)
  const collapsed = controlledCollapsed ?? isCollapsed

  const { permissions, isLoading: permissionsLoading, can } = usePermissions()
  const pathname = useRouterState({ select: (state) => state.location.pathname })
  const [expandedGroups, setExpandedGroups] = useState<Record<string, boolean>>({})

  const canSee = (module?: string, permissionAnyOf?: string[]) =>
    (!module && !permissionAnyOf) ||
    permissionsLoading ||
    !permissions ||
    Boolean(module && can(module, 'view')) ||
    Boolean(permissionAnyOf?.some((permission) => can(permission, 'view')))

  const visibleSections: NavSection[] = NAV_SECTIONS.map((section) => ({
    ...section,
    items: section.items.flatMap<NavEntry>((item) => {
      if (item.type === 'link') {
        return canSee(item.permission, item.permissionAnyOf) ? [item] : []
      }

      const children = item.items.filter((child) => canSee(child.permission, child.permissionAnyOf))
      return children.length > 0 ? [{ ...item, items: children }] : []
    }),
  })).filter((section) => section.items.length > 0)

  const handleCollapseToggle = () => {
    if (onCollapseToggle) {
      onCollapseToggle()
    } else {
      setIsCollapsed((prev) => !prev)
    }
  }

  return (
    <aside
      aria-label="Main navigation"
      className={cn(
        'z-50 flex h-full shrink-0 flex-col bg-bg-card shadow-sm transition-all duration-300',
        collapsed ? 'w-[64px]' : 'w-[228px]',
        'max-md:fixed max-md:inset-y-0 max-md:left-0 max-md:w-72 max-md:rounded-none max-md:border-y-0 max-md:border-l-0 max-md:shadow-2xl',
        isMobileOpen ? 'max-md:flex' : 'max-md:hidden'
      )}
    >
      <div className="flex h-16 items-center justify-between px-3 max-md:justify-between max-md:px-4">
        <Link
          to="/dashboard"
          onClick={onCloseMobile}
          aria-label="Crystal home"
          title="Crystal"
          className={cn(
            'flex items-center gap-3 rounded-lg outline-none focus-visible:ring-2 focus-visible:ring-ring transition-colors',
            'hover:bg-bg-card-hover',
            collapsed ? 'justify-center' : 'justify-start'
          )}
        >
          <span className="grid size-10 shrink-0 place-items-center rounded-xl bg-text-strong text-bg-base shadow-sm">
            <Gem className="size-5" />
          </span>
          {!collapsed && (
            <span className="text-[0.96rem] font-semibold text-text-strong max-md:inline">
              Crystal
            </span>
          )}
        </Link>

        {!isMobileOpen && (
          <button
            type="button"
            onClick={handleCollapseToggle}
            aria-label={collapsed ? 'Expand navigation' : 'Collapse navigation'}
            className="size-8 rounded-lg text-text-soft transition-colors hover:bg-bg-card-hover hover:text-text-strong"
          >
            {collapsed ? <ChevronRight className="size-4" /> : <ChevronLeft className="size-4" />}
          </button>
        )}

        {isMobileOpen && (
          <button
            type="button"
            onClick={onCloseMobile}
            aria-label="Close navigation"
            className="grid size-9 place-items-center rounded-xl text-text-sub transition-colors hover:bg-bg-card-hover hover:text-text-strong md:hidden"
          >
            <X className="size-4" />
          </button>
        )}
      </div>

      <nav className="flex-1 overflow-y-auto px-3 py-2 max-md:px-3 max-md:py-2">
        <ul className="space-y-0">
          {visibleSections.map((section) => (
            <Fragment key={section.label}>
              {section.items.map((item) => {
                const Icon = item.icon
                if (item.type === 'group') {
                  const isActive = item.items.some(
                    (child) => pathname === child.to || pathname.startsWith(`${child.to}/`)
                  )
                  const isExpanded = expandedGroups[item.label] ?? isActive
                  return (
                    <li key={item.label}>
                      <button
                        type="button"
                        title={item.label}
                        aria-label={item.label}
                        aria-expanded={isExpanded}
                        onClick={() =>
                          setExpandedGroups((current) => ({
                            ...current,
                            [item.label]: !isExpanded,
                          }))
                        }
                        className={cn(
                          'flex w-full items-center gap-3 rounded-full px-3 py-2 text-text-sub outline-none transition-colors',
                          'hover:bg-bg-card-hover hover:text-text-strong focus-visible:ring-2 focus-visible:ring-ring',
                          isActive && 'bg-primary-light text-primary',
                          collapsed ? 'justify-center px-2' : 'justify-start px-3',
                          'max-md:mx-0 max-md:h-9 max-md:w-full max-md:justify-start max-md:gap-3 max-md:px-3'
                        )}
                      >
                        <Icon className="size-[18px] shrink-0" />
                        {!collapsed && (
                          <>
                            <span className="flex-1 text-left text-[0.83rem] font-normal max-md:inline">
                              {item.label}
                            </span>
                            <ChevronDown
                              className={cn(
                                'size-4 shrink-0 transition-transform',
                                isExpanded && 'rotate-180'
                              )}
                            />
                          </>
                        )}
                      </button>
                      {isExpanded && (
                        <ul
                          className={cn(
                            'mt-0.5 space-y-0',
                            !collapsed && 'ml-3 border-l border-border pl-2'
                          )}
                        >
                          {item.items.map((child) => {
                            const ChildIcon = child.icon
                            return (
                              <li key={child.to}>
                                <Link
                                  to={child.to}
                                  onClick={onCloseMobile}
                                  title={child.label}
                                  aria-label={child.label}
                                  className={cn(
                                    'flex w-full items-center gap-3 rounded-full px-3 py-1.5 text-text-sub outline-none transition-colors',
                                    'hover:bg-bg-card-hover hover:text-text-strong focus-visible:ring-2 focus-visible:ring-ring',
                                    'data-[status=active]:bg-primary-light data-[status=active]:text-primary',
                                    'data-[status=active]:hover:bg-primary-light',
                                    collapsed ? 'justify-center px-2' : 'justify-start px-3',
                                    'max-md:mx-0 max-md:h-9 max-md:w-full max-md:justify-start max-md:gap-3 max-md:px-3'
                                  )}
                                >
                                  <ChildIcon className="size-[18px] shrink-0" />
                                  {!collapsed && (
                                    <span className="text-[0.83rem] font-normal max-md:inline">
                                      {child.label}
                                    </span>
                                  )}
                                </Link>
                              </li>
                            )
                          })}
                        </ul>
                      )}
                    </li>
                  )
                }

                return (
                  <li key={item.to}>
                    <Link
                      to={item.to}
                      onClick={onCloseMobile}
                      title={item.label}
                      aria-label={item.label}
                      className={cn(
                        'flex w-full items-center gap-3 px-3 py-2 rounded-full text-text-sub outline-none transition-colors',
                        'hover:bg-bg-card-hover hover:text-text-strong focus-visible:ring-2 focus-visible:ring-ring',
                        'data-[status=active]:bg-primary-light data-[status=active]:text-primary',
                        'data-[status=active]:hover:bg-primary-light',
                        collapsed ? 'justify-center px-2' : 'justify-start px-3',
                        'max-md:mx-0 max-md:h-9 max-md:w-full max-md:justify-start max-md:gap-3 max-md:px-3'
                      )}
                    >
                      <Icon className="size-[18px] shrink-0" />
                      {!collapsed && (
                        <span className="text-[0.83rem] font-normal max-md:inline">
                          {item.label}
                        </span>
                      )}
                    </Link>
                  </li>
                )
              })}
            </Fragment>
          ))}
        </ul>
      </nav>
    </aside>
  )
}
