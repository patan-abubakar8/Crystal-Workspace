import { useCallback, useState } from 'react'
import { Outlet, useNavigate, useRouterState } from '@tanstack/react-router'
import { Bell, Menu, Search } from 'lucide-react'
import { Avatar, AvatarFallback, Button, Input } from '@/components/ui'
import { Sidebar } from './Sidebar'
import { PageHeaderContext } from './PageHeaderContext'
import { useAuth } from '@/modules/auth/context/AuthContext'

export function AppLayout() {
  const [isMobileOpen, setIsMobileOpen] = useState(false)
  const [pageHeadingHost, setPageHeadingHost] = useState<HTMLDivElement | null>(null)
  const [pageTabsHost, setPageTabsHost] = useState<HTMLDivElement | null>(null)
  const [pageActionsHost, setPageActionsHost] = useState<HTMLDivElement | null>(null)
  const { user, logout } = useAuth()
  const navigate = useNavigate()
  const pathname = useRouterState({ select: (state) => state.location.pathname })
  const isDirectoryPage = pathname === '/employees' || pathname === '/departments'
  const isSetupDataPage = pathname === '/setup-data'
  const isCustomPageHeader = isDirectoryPage || isSetupDataPage
  const isEmployeeProfilePage = pathname.startsWith('/employees/') && pathname !== '/employees/new'
  const pageName = pathname.split('/').filter(Boolean).pop()
  const pageTitle = pageName
    ? pageName.replace(/-/g, ' ').replace(/\b\w/g, (char) => char.toUpperCase())
    : 'Workspace'
  const setPageHeadingRef = useCallback((element: HTMLDivElement | null) => {
    setPageHeadingHost(element)
  }, [])
  const setPageTabsRef = useCallback((element: HTMLDivElement | null) => {
    setPageTabsHost(element)
  }, [])
  const setPageActionsRef = useCallback((element: HTMLDivElement | null) => {
    setPageActionsHost(element)
  }, [])
  const initial = (user?.fullName || user?.email || '?').charAt(0).toUpperCase()
  const headerActions = (
    <div
      className={
        isCustomPageHeader
          ? 'absolute right-4 top-3 z-10 flex items-center gap-2 md:right-6'
          : 'flex items-center gap-2'
      }
    >
      <button
        type="button"
        className="relative grid size-8 place-items-center rounded-full border border-black text-black hover:bg-neutral-100"
        aria-label="Notifications"
      >
        <Bell className="size-4" />
      </button>
      <details className="relative">
        <summary className="list-none cursor-pointer">
          <Avatar className="size-8">
            <AvatarFallback className="bg-black text-white">{initial}</AvatarFallback>
          </Avatar>
        </summary>
        <div className="absolute right-0 top-11 w-56 rounded-lg border border-border-default bg-bg-card p-2 shadow-[var(--shadow-dropdown)]">
          <div className="px-2 py-2">
            <p className="truncate text-xs font-medium text-text-strong">{user?.fullName || user?.email}</p>
            <p className="truncate text-[11px] text-text-soft">{user?.roleName}</p>
          </div>
          <button type="button" onClick={() => { logout(); navigate({ to: '/login' }) }} className="w-full rounded-md px-2 py-2 text-left text-xs text-destructive hover:bg-destructive/10">
            Sign out
          </button>
        </div>
      </details>
    </div>
  )

  return (
    <div className="flex h-screen overflow-hidden bg-background text-foreground">
      <Sidebar isMobileOpen={isMobileOpen} onCloseMobile={() => setIsMobileOpen(false)} />

      {isMobileOpen && (
        <button
          type="button"
          aria-label="Close navigation"
          className="fixed inset-0 z-40 bg-black/60 md:hidden"
          onClick={() => setIsMobileOpen(false)}
        />
      )}

      <div className="relative flex min-w-0 flex-1 flex-col overflow-hidden bg-bg-base">
        <PageHeaderContext.Provider
          value={{ heading: pageHeadingHost, tabs: pageTabsHost, actions: pageActionsHost }}
        >
          <header
            className={
              isEmployeeProfilePage
                ? 'relative z-20 flex shrink-0 flex-col border-b border-border-default bg-bg-topbar'
                : isSetupDataPage
                  ? 'relative z-20 flex shrink-0 flex-col border-b border-border-default bg-bg-topbar'
                : isCustomPageHeader
                  ? 'relative z-20 flex shrink-0 items-start gap-3 border-b border-border-default bg-bg-topbar px-4 py-3 md:px-6'
                  : 'relative z-20 flex h-16 shrink-0 items-center gap-3 border-b border-border-default bg-bg-topbar px-4 md:px-6'
            }
          >
            {isEmployeeProfilePage ? (
              <>
                <div className="flex h-16 min-w-0 items-center gap-3 px-4 md:px-6">
                  <Button variant="ghost" size="icon" className="md:hidden" onClick={() => setIsMobileOpen(true)} aria-label="Open navigation">
                    <Menu className="size-5" />
                  </Button>
                  <div ref={setPageHeadingRef} className="min-w-0 flex-1" />
                  <div ref={setPageActionsRef} className="flex shrink-0 items-center gap-2" />
                  {headerActions}
                </div>
                <div ref={setPageTabsRef} className="min-w-0 px-4 pb-2 md:px-6" />
              </>
            ) : isSetupDataPage ? (
              <>
                <div className="relative flex h-16 min-w-0 items-center gap-3 px-4 md:px-6">
                  <Button variant="ghost" size="icon" className="md:hidden" onClick={() => setIsMobileOpen(true)} aria-label="Open navigation">
                    <Menu className="size-5" />
                  </Button>
                  <div ref={setPageHeadingRef} className="min-w-0 flex-1" />
                  {headerActions}
                </div>
                <div ref={setPageTabsRef} className="min-w-0 px-4 pb-2 md:px-6" />
              </>
            ) : (
              <>
                <Button variant="ghost" size="icon" className="md:hidden" onClick={() => setIsMobileOpen(true)} aria-label="Open navigation">
                  <Menu className="size-5" />
                </Button>
                {isCustomPageHeader ? (
                  <div ref={setPageHeadingRef} className="min-w-0 flex-1" />
                ) : (
                  <>
                    <div className="hidden min-w-28 items-center text-xs font-medium text-text-strong md:flex">
                      {pageTitle}
                    </div>
                    <div className="relative mx-auto hidden w-full max-w-md md:block">
                      <Search className="pointer-events-none absolute left-3 top-1/2 size-4 -translate-y-1/2 text-text-soft" />
                      <Input className="h-9 rounded-md border-border-default bg-bg-surface pl-9" placeholder="Search workspace..." />
                    </div>
                  </>
                )}
                {headerActions}
              </>
            )}
          </header>

          <main className="relative z-10 min-w-0 flex-1 overflow-y-auto">
            <Outlet />
          </main>
        </PageHeaderContext.Provider>
      </div>
    </div>
  )
}
