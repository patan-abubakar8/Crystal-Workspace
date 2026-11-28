import { Outlet, createRootRoute } from '@tanstack/react-router'
import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { Toaster } from 'sonner'
import { ThemeProvider } from '@/core/context/ThemeContext'
import { NotificationProvider } from '@/core/context/NotificationContext'
import { AuthProvider } from '@/modules/auth/context/AuthContext'
import { PermissionProvider } from '@/core/context/PermissionContext'
import { queryClient } from '@/core/api/queryClient'

export const Route = createRootRoute({
  component: () => {
    return (
      <ThemeProvider>
        <NotificationProvider>
          <AuthProvider>
            <PermissionProvider>
              <QueryClientProvider client={queryClient}>
                <div className="min-h-screen bg-background text-foreground">
                  <Outlet />
                  <Toaster position="top-right" theme="dark" />
                </div>
              </QueryClientProvider>
            </PermissionProvider>
          </AuthProvider>
        </NotificationProvider>
      </ThemeProvider>
    )
  },
})